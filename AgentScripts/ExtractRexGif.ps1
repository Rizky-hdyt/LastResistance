# Memecah GIF Rex baru (Assets/rex baru) menjadi PNG per frame di Art/Characters/Rex/Pixel/.
# File GIF asli tidak diubah. Jalankan dari root proyek: powershell -File AgentScripts/ExtractRexGif.ps1
Add-Type -AssemblyName System.Drawing
$src = "Assets/rex baru"
$out = "Assets/_Project/Art/Characters/Rex/Pixel"
New-Item -ItemType Directory -Force $out | Out-Null
$map = [ordered]@{
  'Idle_east'                                   = 'Idle'
  'v3_running_east'                             = 'Run'
  'custom-jump_in_place_frame_1_ready_s_east'   = 'Jump'
  'custom-one-handed_machete_slash_attac_east'  = 'Melee'
  'custom-aiming_a_pistol_with_the_front_east'  = 'Aim'
  'custom-small_hit_reaction_frame_1_re_east'   = 'Hit'
  'falling-back-death_east'                     = 'Death'
  'custom-kneels_on_one_knee_and_wraps_a_east'  = 'Medkit'
  'custom-throws_a_small_grenade_overhan_east'  = 'Grenade'
  'custom-gets_up_from_kneeling_frame_1_east'   = 'Rise'
}
foreach ($k in $map.Keys) {
  $img = [System.Drawing.Image]::FromFile((Resolve-Path "$src/$k.gif").Path)
  $dim = New-Object System.Drawing.Imaging.FrameDimension -ArgumentList $img.FrameDimensionsList[0]
  $n = $img.GetFrameCount($dim)
  for ($i = 0; $i -lt $n; $i++) {
    $img.SelectActiveFrame($dim, $i) | Out-Null
    $bmp = New-Object System.Drawing.Bitmap -ArgumentList $img
    $bmp.Save((Join-Path (Resolve-Path $out).Path "Rex_$($map[$k])_$i.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
  }
  "{0}: {1} frame {2}x{3}" -f $map[$k], $n, $img.Width, $img.Height
  $img.Dispose()
}
