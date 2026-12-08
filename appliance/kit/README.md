# Appliance kit

Builds the web studio's appliance image: a small bootable system that starts a site, Tailscale and the private network
sign-in page at boot. The app writes these files next to each build and runs them with Docker; the `Appliance image`
workflow runs the same files on every change.

| File | What |
| --- | --- |
| `Dockerfile` | The assembler image: Alpine with the disk tools, GRUB, SYSLINUX, `qemu-img` and QEMU for the test boot. |
| `assemble.sh` | Builds the disk from `/in/images.tar` and `/in/compose.yaml` and writes raw, VHDX and QCOW2 copies with `SHA256SUMS` to `/out`. Writes ext4 and FAT straight from folders, so it needs no loop devices, mounts or extra privileges. |
| `boot-test.sh` | Boots a throwaway overlay of the disk in QEMU (UEFI or BIOS) and passes only when the site and the sign-in page both answer `GET /health` and the sign-in page serves its page. |
| `compose.template.yaml` | The three containers started at boot. Only the images, the app's name, the two ports and the device name are filled in. |
| `tailscale-login/` | The private network sign-in page: a small Go server and its page, built on the Tailscale image. |

## What is in the image

- Alpine Linux with the `linux-virt` kernel (QEMU, Proxmox, Hyper-V and most virtual machines), Docker with Compose,
  DHCP networking and time sync. Nothing else runs.
- One GPT disk: an EFI system partition that boots with GRUB on UEFI and with SYSLINUX on BIOS, and the system
  partition with the saved images.
- At boot the images are loaded once per version and Compose starts the three containers. The console shows where to
  open the app and the sign-in page.
- No password, key or token: root has no password and cannot sign in, there is no SSH server, and Tailscale joins a
  network only when someone signs in on the sign-in page, in Tailscale's own browser page. Tailscale's state lives in
  its own volume, and public sharing (Funnel and Serve) is never used.

## Run it by hand

```sh
docker build -t appliance-kit appliance/kit
docker run --rm -v "$PWD/in:/in:ro" -v "$PWD/out:/out" -e OUT_NAME=my-site-1 -e DEVICE=my-site -e VERSION=1 appliance-kit
docker run --rm -v "$PWD/out:/out" --entrypoint boot-test.sh appliance-kit /out/my-site-1.img uefi
```

`/in` holds `images.tar` (from `docker save` of the three images) and `compose.yaml` (the template, filled in).
