# Orbital Frontier — bajarilgan ish va tekshiruv

- Manba: `Unity-Technologies/SpaceshipDemo`, so‘nggi `master` holati (`07e190ced857bfddd0b8639562517b343603beb8`). Klon **shallow** (`--depth 1`); barcha joriy loyiha fayllari mavjud, tarixning oldingi commitlari yuklanmagan.
- `git lfs install` ishga tushirildi. Global `.gitconfig` yozishga ruxsat bo‘lmagani uchun ishchi papkadagi alohida Git konfiguratsiyasi ishlatildi.
- `git lfs pull` tugadi; `git lfs fsck` natijasi: **OK**. 945 ta LFS fayl ro‘yxatga olingan.
- `ProjectSettings/ProjectVersion.txt`: **Unity 2022.2.6f1**. Paketlar: HDRP 14.0.6 va TextMeshPro 3.0.6.
- Asl `Assets`, `Scenes`, `Scripts`, `ExternalPackages` va `ProjectSettings` tuzilmasi saqlandi. `Assets/OrbitalFrontier` qo‘shimcha papkasi kiritildi. `StationScene.unity` va `RocketLaunchScene.unity` Build Settings oxiriga qo‘shildi; asl `Boot.unity` birinchi o‘rinda qoldi. Asl sahna, HDRP materiallari va modellar tahrir qilinmadi.
- `SpaceshipMissionBridge.cs` asl `Spaceship` sahnasi yuklanganda uchta mavjud joyni (`Security Terminal`, `Core Room`, `Bridge Room : HoloTable`) topib, o‘zbekcha missiya HUD, `[E]` vazifalar va `[F]` start tugmasini ish vaqtida qo‘shadi. Barcha vazifalar tugaganda `RocketLaunchScene` yuklanadi.
- Mavjud FPS boshqaruvi `ExternalPackages/net.peeweek.gameplay-ingredients/Runtime/Controllers/FirstPersonController.cs`; kirish `Assets/Scripts/Input/SpaceshipFPSPlayerInput.cs` orqali o‘tadi. Yangi sahna uchun mustaqil `StationPlayerController.cs` qo‘shildi, asl boshqaruv o‘zgartirilmadi.
- Yangi C# fayllar mahalliy Unity DLL havolalari va vaqtinchalik TMP/UI tip stublari bilan tashqi kompilyatorda tekshirildi: **0 xato, 0 ogohlantirish**. Bu Unity Editor importi va sahna sinovini almashtirmaydi.
- Kompyuterda Unity 2022.3.62f3 va Unity 6000.6.11f1 bor. 2022.3 Editor batch rejimida ochilganda **“No valid Unity Editor license found”** bilan to‘xtadi. Shuning uchun yangi `.unity` sahnalar Editor orqali hali ochilmagan, Unity ichida kompilyatsiya, Play rejimi, HDRP vizuallari va start fizikasi tekshirilmagan.

## Editor litsenziyasi faollashgach

1. Loyihani Unity Hub’da oching (asl versiya 2022.2.6f1). 2022.3 bilan ochishdan oldin nusxa olish ma’qul.
2. Asl `Boot.unity` sahnasidan Play qiling. `Spaceship`ga kirgach uchta mavjud nuqtada `[E]` bilan vazifalarni bajaring; `Bridge Room : HoloTable` yonida `[F]` bilan start bering.
3. `RocketLaunchScene`ning HUD, ovoz, VFX va fizikasi Unity Editor ichida ko‘rilib sinansin. Asl `Spaceship` sahnasida uchta nuqtaning yaqinlik masofasi ham tekshirilsin.
4. `StationScene` alohida prototip. Agar uning obyektlari Editor’da ham ko‘rinishi kerak bo‘lsa, **Orbital Frontier → Yaratish: ikkita sahna** menyusini ishga tushiring.

Yangi kod va Inspector ulanishlari uchun `Assets/OrbitalFrontier/README.md` ni ko‘ring. Hozir paketlangan yoki Unity’da tekshirilgan o‘yin mavjud emas.
