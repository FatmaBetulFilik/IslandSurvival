# Third Party Notices

Bu projede kullanılan üçüncü parti asset paketlerinin listesi.

**Bu paketlerin dosyaları GitHub'da YOKTUR.** Lisans nedeniyle `Assets/ThirdParty/` klasörü `.gitignore` ile repo dışında tutulur. Projeyi açmadan önce aşağıdaki listedeki paketleri kendi bilgisayarınıza indirip kurmanız gerekir.

## Kurulum

1. Projeyi klonlayın (`git lfs install` yapılmış olmalı).
2. Unity'de projeyi açın. İlk açılışta eksik paket kaynaklı hatalar normaldir.
3. Aşağıdaki tablodaki her paketi, belirtilen sürümle indirip **`Assets/ThirdParty/<Paket Adı>/`** altına import edin.
4. Mümkünse **aynı sürümü** kullanın. Aksi halde prefab ve sahne referansları kırılabilir.
5. Paketler tamamlanınca konsolda hata kalmadığını kontrol edin.

## Paket Listesi

| # | Paket adı | Sürüm | Kaynak (link) | Lisans | Zorunlu mu? | Kullanıldığı yer |
|---|-----------|-------|---------------|--------|-------------|------------------|
| 1 | Free Low Poly Nature Forest (Pure Poly) | 3.0 | [Asset Store](https://assetstore.unity.com/packages/slug/205742) | Standard Asset Store EULA | Evet | World, Building, test sahneleri |
| 2 | Stylized Player Character Free (Stylized Core By Z) | 1.0 | [Asset Store](https://assetstore.unity.com/packages/3d/characters/humanoids/stylized-player-character-free-371506) | Standard Asset Store EULA | Evet | Player |

## Yeni paket eklerken

- Paketi `Assets/ThirdParty/<Paket Adı>/` altına import edin (başka yere değil).
- Bu tabloya satır ekleyin: ad, sürüm, kaynak linki, lisans, zorunlu olup olmadığı.
- `git status` ile paketin dosyalarının listede **görünmediğini** kontrol edin.
- Bir asmdef, prefab veya sahne bu pakete referans veriyorsa "Kullanıldığı yer" sütununa yazın.
