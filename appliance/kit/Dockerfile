# The appliance assembler: builds a bootable disk from a minimal Alpine system, the saved container images and the
# Compose file, without loop devices or mounts (ext4 and FAT are written straight from folders), then writes raw,
# VHDX and QCOW2 copies with their SHA-256 sums. The same image boots the result in QEMU for the test boot.
FROM alpine:3.21
RUN apk add --no-cache bash coreutils util-linux sfdisk e2fsprogs e2fsprogs-extra dosfstools mtools syslinux \
        grub grub-efi qemu-img qemu-system-x86_64 ovmf curl
COPY assemble.sh boot-test.sh /usr/local/bin/
RUN chmod +x /usr/local/bin/assemble.sh /usr/local/bin/boot-test.sh
WORKDIR /work
ENTRYPOINT ["/usr/local/bin/assemble.sh"]
