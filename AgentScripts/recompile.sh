#!/bin/sh
# Recompile lalu tunggu sampai selesai; cetak status akhir.
cd /c/UnityProjects/LastResistance
unity command script recompile --project-path . >/dev/null 2>&1
for i in $(seq 1 60); do
  sleep 3
  r=$(unity command script recompile_status --project-path . 2>&1)
  echo "$r" | grep -qE "status: (completed|up_to_date|failed)" && break
done
echo "$r"
