# copy-assets.ps1
# Kinokopya yung mga asset galing sa na-download na Drive folder papunta sa wwwroot, may malinis na filenames.
# Patakbuhin sa root ng repo:
#   powershell -ExecutionPolicy Bypass -File tools\copy-assets.ps1 -Source "C:\Users\you\Downloads\ADET - Ikaw Bahala (Assets PNG)"
# -Source = yung unzipped na Drive folder (yung may "Card Catalog of Each Places", "Category Icons", atbp.)
param([Parameter(Mandatory)][string]$Source)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$www = Join-Path $repo 'wwwroot'
$files = Get-ChildItem -LiteralPath $Source -Recurse -File

# folder | file sa Drive | destination sa wwwroot
$map = @'
FAST FOOD|Jollibee-Pureza.jpg|images/venues/ff-jollibee-pureza.jpg
FAST FOOD|KFC-PUREZA.jpg|images/venues/ff-kfc-pureza.jpg
FAST FOOD|Mcdo-Vmapa.jpg|images/venues/ff-mcdo-vmapa.jpg
FAST FOOD|MangInasal-Stop&Shop.jpg|images/venues/ff-manginasal-stop-shop.jpg
FAST FOOD|AngelsBurger-Teresa.jpg|images/venues/ff-angelsburger-teresa.jpg
FAST FOOD|Bonchon-SMSta.Mesa.jpg|images/venues/ff-bonchon-smsta-mesa.jpg
FAST FOOD|Chowking-stop&shop.jpg|images/venues/ff-chowking-stop-shop.jpg
FAST FOOD|Burger-King-Sta.Mesa.jpg|images/venues/ff-burger-king-sta-mesa.jpg
FAST FOOD|tokyo-tokyo.jpg|images/venues/ff-tokyo-tokyo.jpg
FAST FOOD|Popeyes.jpg|images/venues/ff-popeyes.jpg
FAST FOOD|PotatoCorner.jpg|images/venues/ff-potatocorner.jpg
FAST FOOD|MasterBuffalo.jpg|images/venues/ff-masterbuffalo.jpg
FAST FOOD|Famous-Belgian-Waffles.jpg|images/venues/ff-famous-belgian-waffles.jpg
FAST FOOD|Gong-Cha.jpg|images/venues/ff-gong-cha.jpg
FAST FOOD|dairy-queen.jpg|images/venues/ff-dairy-queen.jpg
FAST FOOD|pickupCoffee.jpg|images/venues/ff-pickupcoffee.jpg
FAST FOOD|Zus.jpg|images/venues/ff-zus.jpg
FAST FOOD|DunkinDonuts.jpg|images/venues/ff-dunkindonuts.jpg
FAST FOOD|coco.jpg|images/venues/ff-coco.jpg
FAST FOOD|Wendy's-SMSta.Mesa.jpg|images/venues/ff-wendy-s-smsta-mesa.jpg
FAST FOOD|pepperLunch.jpg|images/venues/ff-pepperlunch.jpg
FAST FOOD|Zark'sBurger.jpg|images/venues/ff-zark-sburger.jpg
FAST FOOD|PandaExpress.jpg|images/venues/ff-pandaexpress.jpg
FAST FOOD|KFC-OldSta.Mesa.jpg|images/venues/ff-kfc-oldsta-mesa.jpg
FAST FOOD|MaxMango-Sta.Mesa.jpg|images/venues/ff-maxmango-sta-mesa.jpg
FAST FOOD|Greenwich-Sta.Mesa.jpg|images/venues/ff-greenwich-sta-mesa.jpg
FAST FOOD|MarugameUdon-SMSta.Mesa.jpg|images/venues/ff-marugameudon-smsta-mesa.jpg
FAST FOOD|shawarma-shack.jpg|images/venues/ff-shawarma-shack.jpg
FAST FOOD|MisterBulalo.jpg|images/venues/ff-misterbulalo.jpg
FAST FOOD|Zagu.jpg|images/venues/ff-zagu.jpg
FAST FOOD|Andoks.jpg|images/venues/ff-andoks.jpg
FAST FOOD|TeaAlive.jpg|images/venues/ff-teaalive.jpg
ACTIVITIES|CitiArena.jpg|images/venues/act-citiarena.jpg
ACTIVITIES|PoolRoom-PR.jpg|images/venues/act-poolroom-pr.jpg
ACTIVITIES|TheG'sHideout.jpg|images/venues/act-theg-shideout.jpg
ACTIVITIES|BacoodPark.jpg|images/venues/act-bacoodpark.jpg
ACTIVITIES|KaraokeHub.jpg|images/venues/act-karaokehub.jpg
ACTIVITIES|FantasyWorld-SmSta.Mesa.jpg|images/venues/act-fantasyworld-smsta-mesa.jpg
ACTIVITIES|VoodooEsportsCafe-Sta.Mesa.jpg|images/venues/act-voodooesportscafe-sta-mesa.jpg
ACTIVITIES|BrandyBurg.jpg|images/venues/act-brandyburg.jpg
ACTIVITIES|IDIM-DIY-Bakery-SM-City-Sta.-Mesa.jpg|images/venues/act-idim-diy-bakery-sm-city-sta-mesa.jpg
ACTIVITIES|SMCINEMA.jpg|images/venues/act-smcinema.jpg
ACTIVITIES|WorldOfFun.jpg|images/venues/act-worldoffun.jpg
STUDYHUBS|Sikhab.jpg|images/venues/study-sikhab.jpg
STUDYHUBS|studyCorner.jpg|images/venues/study-studycorner.jpg
STUDYHUBS|Skydy.jpg|images/venues/study-skydy.jpg
STUDYHUBS|Lunan.jpg|images/venues/study-lunan.jpg
CAFE|Sikhab.jpg|images/venues/cafe-sikhab.jpg
CAFE|MyTeaCof.jpg|images/venues/cafe-myteacof.jpg
CAFE|CuppaJava.jpg|images/venues/cafe-cuppajava.jpg
CAFE|Pukawi.jpg|images/venues/cafe-pukawi.jpg
CAFE|Starbucks.jpg|images/venues/cafe-starbucks.jpg
CAFE|Brick&Brew|images/venues/cafe-brick-brew.jpg
CAFE|Cafeprince.jpg|images/venues/cafe-cafeprince.jpg
CAFE|MangchaiCafe.jpg|images/venues/cafe-mangchaicafe.jpg
CAFE|Comfy Sipper Coffee & Tea Shop.jpg|images/venues/cafe-comfy-sipper-coffee-tea-shop.jpg
CAFE|Pickup Coffee - Newton Plaza.jpg|images/venues/cafe-pickup-coffee-newton-plaza.jpg
Solo|Solo Icon.png|images/icons/solo.png
Solo|see website icon.png|images/icons/see-website.png
Solo|see location icon.png|images/icons/see-location.png
Group|Join Icon.png|images/icons/join.png
Group|Create Icon.png|images/icons/create.png
Group|Group Icon.png|images/icons/group.png
Home Icons|Home Icon.png|images/icons/home.png
Category|Fast Food Icon.png|images/icons/category-fast-food.png
Category|Cafe icon.png|images/icons/category-cafe.png
Category|Activities Icon.png|images/icons/category-activities.png
Category|StudyHubs icon.png|images/icons/category-studyhubs.png
Location|pureza icon.png|images/icons/location-pureza.png
Location|sta mesa icon.png|images/icons/location-sta-mesa.png
Location|anonas icon.png|images/icons/location-anonas.png
Location|old sta mesa.png|images/icons/location-old-sta-mesa.png
Location|teresa icon.png|images/icons/location-teresa.png
Prices|50-100 icon.png|images/icons/price-50-100.png
Prices|100-150 icon.png|images/icons/price-100-150.png
Prices|150-200 icon.png|images/icons/price-150-200.png
Prices|200-250 icon.png|images/icons/price-200-250.png
Prices|250-300 icon.png|images/icons/price-250-300.png
Logo|Ikaw Bahala Logo.png|images/logo.png
'@ -split "`r?`n" | Where-Object { $_.Trim() }

$copied = 0; $missing = @()
foreach ($line in $map) {
    $folder, $name, $dest = $line -split '\|'
    $candidates = @($name)
    if (-not [IO.Path]::GetExtension($name)) { $candidates += "$name.jpg" }   # may file sa Drive na walang extension (Brick&Brew)
    $src = $null
    foreach ($c in $candidates) {
        $src = $files | Where-Object { $_.Directory.Name -eq $folder -and $_.Name -eq $c } | Select-Object -First 1
        if ($src) { break }
    }
    if (-not $src) { $missing += "$folder\$name"; continue }
    $to = Join-Path $www $dest
    New-Item -ItemType Directory -Force -Path (Split-Path $to) | Out-Null
    Copy-Item -LiteralPath $src.FullName -Destination $to -Force
    $copied++
}
Write-Host "Copied $copied of $($map.Count) files."
if ($missing) { Write-Warning "Hindi nahanap:"; $missing | ForEach-Object { Write-Warning "  $_" } }
