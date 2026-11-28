# Kosmodromni yaratish

1. `SpaceshipDemo` loyihasini Unity Hub orqali **Unity 2022.3.62f3** bilan oching. Paketlar va assetlar importi tugashini kuting.
2. Unity yuqori menyusida **Tools → Build Cosmodrome** ni bosing. Quruvchi `RocketLaunchScene` sahnasini ochib, undagi eski obyektlarni kosmodrom obyektlari bilan almashtiradi va sahnani saqlaydi. Sahna ichida o‘zingiz qilgan o‘zgarishlar bo‘lsa, oldin nusxa oling.
3. `Assets/OrbitalFrontier/Scenes/RocketLaunchScene.unity` ni ochib **Play** ni bosing. Sanash 5 dan boshlanadi. 3 da minora ko‘prigi buriladi, so‘ng dvigatel olovi va tutuni bilan raketa ko‘tariladi.
4. Boshqaruv: `W/S` parvoz yo‘nalishining qiyaligini, `A/D` yon yo‘nalishini o‘zgartiradi. Balandlik, tezlik va yoqilg‘i ekranda ko‘rsatiladi.

## Tarkib

Start maydonchasi, olov kanali, to‘siqlar, metall minora, buriluvchi ko‘prik, yoqilg‘i quvuri, ikki bosqichli raketa, bunker, radar, projektor, olov va tutun effektlari yaratiladi. Bular Unity primitivlari bilan qurilgan **prototip geometriya**; fotorealistik tayyor kosmodrom modeli emas. Asl `Spaceship` sahnasi va uning HDRP materiallari o‘zgartirilmagan.

## Fizika manbasi va cheklov

`outputs/RocketRef` ichidagi [Butlchr17/Unity_Rocket_Sim](https://github.com/Butlchr17/Unity_Rocket_Sim) kodi o‘rganildi. Undagi Rigidbody bilan kuch qo‘llash va `W/S`, `A/D` yo‘nalish boshqaruvi moslashtirildi. Manba loyihada yoqilg‘i sarfi yo‘q; mavjud `OrbitalFrontier/RocketController.cs` dagi ikki bosqichli yoqilg‘i, tortishish va atmosfera qarshiligi hisobi saqlandi.

Core i3 uchun tutun zarralari soni cheklangan; baribir HDRP asl demo grafikasi kompyuter quvvatiga bog‘liq. Parvoz, kosmos osmoni va ko‘rinish Unity Play rejimida tekshirilishi kerak.
