# Orbital Frontier qo‘shimchasi

Asosiy manba: Unity-Technologies/SpaceshipDemo. Loyiha `ProjectSettings/ProjectVersion.txt` bo‘yicha Unity **2022.2.6f1**, HDRP **14.0.6**, TextMeshPro **3.0.6** ishlatadi. Asl sahnalar, materiallar va modellar o‘zgartirilmagan. `SpaceshipMissionBridge` Play paytida asl kosmik kema ichidagi uchta mavjud joyga missiyalarni ulaydi. Alohida raketa start sahnasi qo‘shilgan.

## Ishga tushirish

1. Unity Hub’da loyihani oching. Eng mos versiya 2022.2.6f1; 2022.3 LTS bilan ochish import va paket yangilanishini talab qilishi mumkin.
2. Unity Editor litsenziyasi faol bo‘lishi kerak. Asl `Assets/Scenes/Boot.unity` sahnasini ishga tushiring yoki asl demo oqimi bilan `Spaceship` sahnasiga kiring.
3. Kosmik kema ichida `Security Terminal`, `Core Room` va `Bridge Room : HoloTable` joylariga boring. Har birida **E** bilan vazifani bajaring; uchalasi tugagach `Bridge Room : HoloTable` yonida **F** bilan raketani uchiring.
4. `RocketLaunchScene` yuklanadi. Orqaga sanash, olov, tutun, kamera silkinishi va telemetriya avtomatik boshlanadi.
5. `StationScene` alohida prototip sifatida qolgan. U asl demo sahnasi o‘rniga qo‘yilmagan.

## Inspector ulanishlari

`OrbitalFrontierRuntimeBootstrap.cs` Play rejimida asl `Spaceship` sahnasiga `SpaceshipMissionBridge` va o‘zbekcha TextMeshPro HUD qo‘shadi. U asl First Person Controller’dan foydalanadi; Inspector’da qo‘lda ulash shart emas. Alohida prototip sahnalar uchun Editor menyusidagi quruvchi obyektlarni `.unity` sahnalarida doimiy saqlaydi. Qo‘lda ulash kerak bo‘lsa:

- `MissionManager.cs`: bo‘sh `Missiyalar boshqaruvi` obyektiga. `Objective Text` va `Notice Text` uchun Canvas ichidagi TextMeshProUGUI elementlarini belgilang. `Rocket Scene Name` = `RocketLaunchScene`.
- `InteractableTerminal.cs`: har terminalning colliderli asosiy obyektiga. Uch terminalda `Mission Index` mos ravishda 0, 1, 2; `Mission Manager` va `Indicator` ni ulang. Start pultida `Launch Control` ni belgilang.
- `StationPlayerController.cs`: `CharacterController` bor o‘yinchi obyektiga. Farzand kamera va `Prompt Text` ni ulang.
- `TerminalTone.cs`: terminal obyektiga; u `AudioSource` bilan qisqa original signal yaratadi.
- `RocketController.cs`: `Rigidbody` bor raketaga. `Telemetry Text`, `Countdown Text`, olov va tutun `ParticleSystem`, chase kamera hamda `AudioSource` ni ulang.

## Build Settings

`StationScene.unity` va `RocketLaunchScene.unity` **File → Build Settings → Scenes In Build** ro‘yxatining oxiriga kiritilgan. Asl `Boot.unity` birinchi o‘rinda qolgan; demo grafikasi va boshlang‘ich oqimi saqlanadi.

## Holat va chegaralar

Sahna fayllari va kod qo‘shilgan, ammo Unity Editor litsenziyasi faol bo‘lmagani uchun Play rejimi sinovdan o‘tmagan. Asl sahnadagi uchta nuqtaning interaktivligi ham real Editor’da tekshirilishi kerak. Raketa fizikasi SI birliklaridagi yoqilg‘i, massa, Yer markaziga yo‘nalgan tortishish va atmosfera qarshiligi hisoblaridan foydalanadi. Ochiq kosmos chegarasi 100 km; orbital tezlik ko‘rsatkichi dumaloq orbita tezligiga yaqinlikni tekshiradi. Bu hali barqaror orbitani kafolatlaydigan yo‘l-yo‘riq tizimi yoki paketlangan o‘yin emas. VFX va modellar Editor’da ko‘rilib sozlanishi kerak.
