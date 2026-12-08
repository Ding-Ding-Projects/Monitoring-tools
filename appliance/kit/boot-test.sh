#!/bin/bash
# Boots the appliance disk in QEMU and checks that the app and the sign-in page answer, so an image is handed over
# only after it really boots. The disk is never changed: the test boots a throwaway overlay on top of it.
#
#   boot-test.sh <disk.img|disk.qcow2|disk.vhdx> [uefi|bios]
#
# Writes /out/boot-<firmware>.log (the serial console). Exits 0 only when both GET /health answer within the time
# limit (BOOT_TIMEOUT seconds, 900 by default; QEMU without KVM is slow, with KVM it takes about a minute).
set -euo pipefail
DISK=${1:?the disk image}
FIRMWARE=${2:-uefi}
APP_PORT=${APP_PORT:-8080}
LOGIN_PORT=${LOGIN_PORT:-8099}
BOOT_TIMEOUT=${BOOT_TIMEOUT:-900}
LOG=/out/boot-$FIRMWARE.log
# the test machine's ports, reached from inside this container
T_APP=18080
T_LOGIN=18099

say() { printf '%s  %s\n' "$(date -u +%H:%M:%S)" "$*"; }

overlay=/work/test-$FIRMWARE.qcow2
rm -f "$overlay"
case "$DISK" in
  *.qcow2) BASE=qcow2 ;;
  *.vhdx) BASE=vhdx ;;
  *) BASE=raw ;;
esac
qemu-img create -q -f qcow2 -b "$DISK" -F "$BASE" "$overlay"
accel=(-accel tcg)
if [[ -w /dev/kvm ]]; then accel=(-accel kvm -cpu host); say "test    KVM is available"; else say "test    no KVM: booting in software, this is slow"; fi
fw=()
[[ $FIRMWARE == uefi ]] && fw=(-bios /usr/share/OVMF/OVMF.fd)

say "test    booting with $FIRMWARE firmware"
qemu-system-x86_64 "${accel[@]}" "${fw[@]}" -m 1536 -smp 2 -display none -serial "file:$LOG" -monitor none \
  -drive "file=$overlay,if=virtio,format=qcow2" \
  -netdev "user,id=n0,hostfwd=tcp:127.0.0.1:${T_APP}-:${APP_PORT},hostfwd=tcp:127.0.0.1:${T_LOGIN}-:${LOGIN_PORT}" \
  -device virtio-net-pci,netdev=n0 &
qemu=$!
trap 'kill $qemu 2>/dev/null || true; rm -f "$overlay"' EXIT

started=$(date +%s)
app=""; login=""
while (( $(date +%s) - started < BOOT_TIMEOUT )); do
  if ! kill -0 $qemu 2>/dev/null; then say "FAILED: QEMU stopped; see $LOG"; exit 1; fi
  [[ -z $app ]] && curl -fsS -m 4 "http://127.0.0.1:${T_APP}/health" >/dev/null 2>&1 && { app=$(( $(date +%s) - started )); say "test    the app answered GET /health after ${app} s"; }
  [[ -z $login ]] && curl -fsS -m 4 "http://127.0.0.1:${T_LOGIN}/health" >/dev/null 2>&1 && { login=$(( $(date +%s) - started )); say "test    the sign-in page answered GET /health after ${login} s"; }
  if [[ -n $app && -n $login ]]; then
    page=$(curl -fsS -m 4 "http://127.0.0.1:${T_LOGIN}/") || { say "FAILED: the sign-in page did not serve its page"; exit 1; }
    grep -q "Private network sign-in" <<< "$page" || { say "FAILED: the sign-in page served something else"; exit 1; }
    say "passed  $FIRMWARE: booted, the app and the sign-in page answered"
    exit 0
  fi
  sleep 5
done
say "FAILED: after ${BOOT_TIMEOUT} s the app $([[ -n $app ]] && echo answered || echo 'did not answer') and the sign-in page $([[ -n $login ]] && echo answered || echo 'did not answer'); see $LOG"
tail -n 40 "$LOG" || true
exit 1
