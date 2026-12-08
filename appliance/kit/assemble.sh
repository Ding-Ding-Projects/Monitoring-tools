#!/bin/bash
# Assembles the appliance disk. Reads /in/images.tar (the saved site, Tailscale and sign-in page images) and
# /in/compose.yaml, and writes /out/<OUT_NAME>.img, .vhdx and .qcow2 with SHA256SUMS.
#
# The system is a minimal Alpine with Docker and Compose. At boot it loads the images once and starts the three
# containers. No password, key or token is put in the image: root has no password and cannot sign in, there is no SSH
# server, and Tailscale is joined later from the sign-in page.
set -euo pipefail

OUT_NAME=${OUT_NAME:?OUT_NAME is required}
DEVICE=${DEVICE:?DEVICE is required}
APP_PORT=${APP_PORT:-8080}
LOGIN_PORT=${LOGIN_PORT:-8099}
SIZE_MB=${SIZE_MB:-4096}
FORMATS=${FORMATS:-img,vhdx,qcow2}
VERSION=${VERSION:-1}
ALPINE=${ALPINE:-v3.21}
MIRROR=${MIRROR:-https://dl-cdn.alpinelinux.org/alpine}
ESP_MB=128

say() { printf '%s  %s\n' "$(date -u +%H:%M:%S)" "$*"; }
fail() { say "FAILED: $*"; exit 1; }

[[ $OUT_NAME =~ ^[a-z0-9][a-z0-9.-]{0,62}$ ]] || fail "OUT_NAME must be lower-case letters, digits, dots and dashes"
[[ $DEVICE =~ ^[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?$ ]] || fail "DEVICE must be a host name: lower-case letters, digits and dashes"
[[ $APP_PORT =~ ^[0-9]+$ && $LOGIN_PORT =~ ^[0-9]+$ && $APP_PORT != "$LOGIN_PORT" ]] || fail "APP_PORT and LOGIN_PORT must be two different numbers"
[[ $SIZE_MB =~ ^[0-9]+$ && $SIZE_MB -ge 1024 ]] || fail "SIZE_MB must be at least 1024"
[[ -f /in/images.tar && -f /in/compose.yaml ]] || fail "/in/images.tar and /in/compose.yaml are required"
mkdir -p /out

ROOT=/work/root
rm -rf /work/root /work/esp.img /work/root.img /work/disk.img
mkdir -p "$ROOT/etc/apk" "$ROOT/etc/mkinitfs/features.d"

say "system  Alpine $ALPINE from $MIRROR"
cp -r /etc/apk/keys "$ROOT/etc/apk/"
printf '%s/%s/main\n%s/%s/community\n' "$MIRROR" "$ALPINE" "$MIRROR" "$ALPINE" > "$ROOT/etc/apk/repositories"
# the drivers the first stage needs on QEMU, Proxmox, Hyper-V and common hardware
cat > "$ROOT/etc/mkinitfs/features.d/hyperv.modules" <<'EOF'
kernel/drivers/hv
kernel/drivers/scsi/hv_storvsc.ko*
EOF
echo 'features="ata base ext4 keymap mmc nvme scsi usb virtio hyperv"' > "$ROOT/etc/mkinitfs/mkinitfs.conf"
apk add --root "$ROOT" --initdb --update-cache --no-cache \
    alpine-base linux-virt openrc busybox-openrc busybox-mdev-openrc docker docker-cli-compose dhcpcd chrony e2fsprogs \
    || fail "apk could not install the system"
KVER=$(ls "$ROOT/lib/modules" | head -1)
[[ -f $ROOT/boot/vmlinuz-virt && -f $ROOT/boot/initramfs-virt ]] || fail "the kernel or initramfs is missing (kernel $KVER)"
say "system  kernel $KVER"

say "config  device name $DEVICE, app port $APP_PORT, sign-in page port $LOGIN_PORT"
echo "$DEVICE" > "$ROOT/etc/hostname"
printf '127.0.0.1\tlocalhost %s\n::1\t\tlocalhost %s\n' "$DEVICE" "$DEVICE" > "$ROOT/etc/hosts"
cat > "$ROOT/etc/network/interfaces" <<'EOF'
auto lo
iface lo inet loopback

auto eth0
iface eth0 inet dhcp
EOF
cat > "$ROOT/etc/fstab" <<'EOF'
LABEL=appliance	/	ext4	defaults,noatime	0 1
EOF
printf 'tun\n' >> "$ROOT/etc/modules"
# root cannot sign in: no password, and no SSH server is installed
sed -i 's/^root:[^:]*:/root:*:/' "$ROOT/etc/shadow"
# a console on the screen and on the serial port, showing where to open the app
sed -i 's|^#ttyS0::respawn.*|ttyS0::respawn:/sbin/getty -L 115200 ttyS0 vt100|' "$ROOT/etc/inittab"
grep -q '^ttyS0' "$ROOT/etc/inittab" || echo 'ttyS0::respawn:/sbin/getty -L 115200 ttyS0 vt100' >> "$ROOT/etc/inittab"

for s in devfs dmesg mdev hwdrivers; do ln -sf "/etc/init.d/$s" "$ROOT/etc/runlevels/sysinit/$s"; done
for s in modules sysctl hostname bootmisc syslog cgroups hwclock; do ln -sf "/etc/init.d/$s" "$ROOT/etc/runlevels/boot/$s"; done
for s in networking chronyd docker local; do ln -sf "/etc/init.d/$s" "$ROOT/etc/runlevels/default/$s"; done
for s in killprocs mount-ro savecache; do ln -sf "/etc/init.d/$s" "$ROOT/etc/runlevels/shutdown/$s"; done

mkdir -p "$ROOT/opt/appliance"
cp /in/images.tar "$ROOT/opt/appliance/images.tar"
cp /in/compose.yaml "$ROOT/opt/appliance/compose.yaml"
cat > "$ROOT/usr/local/bin/appliance-issue" <<EOF
#!/bin/sh
# writes the console's welcome with where to open the app
ip=\$(ip -4 -o addr show eth0 2>/dev/null | awk '{print \$4}' | cut -d/ -f1 | head -1)
{
  echo "$DEVICE"
  echo
  if [ -n "\$ip" ]; then
    echo "  The app:                     http://\$ip:$APP_PORT"
    echo "  Join your private network:   http://\$ip:$LOGIN_PORT"
  else
    echo "  Waiting for a network address..."
  fi
  echo
} > /etc/issue
EOF
cat > "$ROOT/etc/local.d/appliance.start" <<EOF
#!/bin/sh
# Loads the images once per version, then starts the app, Tailscale and the sign-in page.
(
  /usr/local/bin/appliance-issue
  for i in \$(seq 1 120); do docker info >/dev/null 2>&1 && break; sleep 1; done
  mkdir -p /var/lib/appliance
  if [ ! -f /var/lib/appliance/loaded-$VERSION ]; then
    docker load -i /opt/appliance/images.tar && touch /var/lib/appliance/loaded-$VERSION
  fi
  docker compose -p appliance -f /opt/appliance/compose.yaml up -d
  for i in \$(seq 1 30); do /usr/local/bin/appliance-issue; grep -q http /etc/issue && break; sleep 2; done
) >> /var/log/appliance.log 2>&1 &
EOF
chmod +x "$ROOT/usr/local/bin/appliance-issue" "$ROOT/etc/local.d/appliance.start"

say "boot    UEFI (GRUB) and BIOS (SYSLINUX) on one EFI system partition"
APPEND="root=LABEL=appliance rootfstype=ext4 modules=sd-mod,usb-storage,ext4,virtio_blk,virtio_scsi,hv_storvsc console=tty0 console=ttyS0,115200"
cat > /work/grub.cfg <<EOF
insmod part_gpt
insmod part_msdos
insmod fat
insmod search_label
insmod search_fs_file
search --no-floppy --label --set=root APPLIANCE
if [ "\$root" = "memdisk" ]; then search --no-floppy --file --set=root /boot/vmlinuz; fi
set timeout=1
menuentry "$DEVICE" {
  linux /boot/vmlinuz $APPEND
  initrd /boot/initramfs
}
EOF
grub-mkstandalone -O x86_64-efi -o /work/BOOTX64.EFI "boot/grub/grub.cfg=/work/grub.cfg" || fail "grub-mkstandalone"
mkfs.vfat -C -F 32 -n APPLIANCE /work/esp.img $((ESP_MB * 1024)) >/dev/null
mmd -i /work/esp.img ::/EFI ::/EFI/BOOT ::/boot ::/syslinux
mcopy -i /work/esp.img /work/BOOTX64.EFI ::/EFI/BOOT/BOOTX64.EFI
mcopy -i /work/esp.img "$ROOT/boot/vmlinuz-virt" ::/boot/vmlinuz
mcopy -i /work/esp.img "$ROOT/boot/initramfs-virt" ::/boot/initramfs
printf 'DEFAULT appliance\nTIMEOUT 10\nLABEL appliance\n  KERNEL /boot/vmlinuz\n  INITRD /boot/initramfs\n  APPEND %s\n' "$APPEND" > /work/syslinux.cfg
mcopy -i /work/esp.img /work/syslinux.cfg ::/syslinux/syslinux.cfg
syslinux --install --directory /syslinux /work/esp.img || fail "syslinux could not install"

say "disk    ${SIZE_MB} MB, GPT: EFI system partition ${ESP_MB} MB and the system"
truncate -s "${SIZE_MB}M" /work/disk.img
sfdisk --quiet /work/disk.img <<EOF
label: gpt
start=2048, size=${ESP_MB}MiB, type=C12A7328-F81F-11D2-BA4B-00A0C93EC93B, name="EFI", attrs="LegacyBIOSBootable"
type=0FC63DAF-8483-4772-8E79-3D69D8477DE4, name="appliance"
EOF
read -r ROOT_START ROOT_SECTORS < <(sfdisk --dump /work/disk.img | awk -F'[=,]' '/disk.img2/ {gsub(/ /,""); print $2, $4}')
[[ -n ${ROOT_START:-} && -n ${ROOT_SECTORS:-} ]] || fail "could not read the partition table"
mkfs.ext4 -q -L appliance -d "$ROOT" /work/root.img $((ROOT_SECTORS / 2))k || fail "mkfs.ext4 could not write the system"
dd if=/work/esp.img of=/work/disk.img bs=512 seek=2048 conv=notrunc,sparse status=none
dd if=/work/root.img of=/work/disk.img bs=512 seek="$ROOT_START" conv=notrunc,sparse status=none
dd if=/usr/share/syslinux/gptmbr.bin of=/work/disk.img bs=440 count=1 conv=notrunc status=none

say "write   $FORMATS"
cd /out
rm -f SHA256SUMS
IFS=, read -ra fmts <<< "$FORMATS"
for f in "${fmts[@]}"; do
  case "$f" in
    img) cp --sparse=always /work/disk.img "$OUT_NAME.img" ;;
    vhdx) qemu-img convert -f raw -O vhdx -o subformat=dynamic /work/disk.img "$OUT_NAME.vhdx" ;;
    qcow2) qemu-img convert -f raw -O qcow2 -c /work/disk.img "$OUT_NAME.qcow2" ;;
    *) fail "unknown format $f" ;;
  esac
  sha256sum "$OUT_NAME.$f" >> SHA256SUMS
  say "wrote   $OUT_NAME.$f  $(du -h --apparent-size "$OUT_NAME.$f" | cut -f1)"
done
say "done"
