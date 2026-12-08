# 🛒 Shop Application

Kateqoriya və məhsulları idarə edən **C# konsol tətbiqi**. Proqram 15 əməliyyatı menyudan icra edir, bütün məlumatları yaddaşda saxlayır və heç bir yanlış girişdə çökmür.

---

## 📑 Mündəricat

- [Texnologiyalar](#-texnologiyalar)
- [Layihəni işə salmaq](#-layihəni-işə-salmaq)
- [Layihənin strukturu](#-layihənin-strukturu)
- [Menyu və əməliyyatlar](#-menyu-və-əməliyyatlar)
- [İstifadə qaydası](#-istifadə-qaydası)
- [Daxiletmə qaydaları](#-daxiletmə-qaydaları)
- [Xətaların idarə olunması](#-xətaların-idarə-olunması)
- [Rənglər](#-rənglər)

---

## 🧰 Texnologiyalar

| | |
|---|---|
| Dil | C# |
| Platforma | .NET 10 |
| Tətbiq tipi | Console Application |
| Verilənlər | Yaddaşda (in-memory), `AppDbContext` |
| IDE | Visual Studio |

---

## ▶️ Layihəni işə salmaq

### Visual Studio ilə

1. `MiniProject/MiniProject.slnx` faylını Visual Studio-da açın.
2. **Solution Explorer**-də `MiniProject` (konsol) layihəsinin üstündə sağ klik → **Set as Startup Project**.
3. `F5` (və ya `Ctrl + F5`) düyməsinə basın.

### Terminal ilə

```bash
cd MiniProject
dotnet build
dotnet run --project MiniProject_CS
```

> ℹ️ Məlumatlar yalnız proqram işlədiyi müddətdə saxlanılır. Proqram bağlananda bütün kateqoriya və məhsullar silinir.

---

## 🗂 Layihənin strukturu

Layihə 4 qatdan (layer) ibarətdir. Asılılıq bir istiqamətdə gedir:

```
MiniProject_CS  →  Service  →  Repository  →  Domain
```

```
MiniProject/
├── Domain/                        Modellər
│   └── Models/
│       ├── BaseEntity.cs          Id, CreatedDate
│       ├── Category.cs
│       └── Product.cs
│
├── Repository/                    Verilənlərlə iş
│   ├── Data/
│   │   └── AppDbContext.cs        Yaddaşdakı siyahılar
│   └── Repositories/
│       ├── IRepositories/
│       │   ├── IBaseRepository.cs
│       │   ├── ICategoryRepository.cs
│       │   └── IProductRepository.cs
│       ├── BaseRepository.cs      Generic CRUD
│       ├── CategoryRepository.cs
│       └── ProductRepository.cs
│
├── Service/                       Biznes məntiqi
│   ├── Helpers/
│   │   ├── Constants/             Bütün mesajlar (Messages.cs)
│   │   ├── Enum/                  Menyu seçimləri (MenuOption.cs)
│   │   ├── Exceptions/            Xüsusi xəta sinifləri
│   │   └── Extensions/            String və model extension metodları
│   └── Services/
│       ├── IServices/
│       │   ├── ICategoryService.cs
│       │   └── IProductService.cs
│       ├── CategoryService.cs
│       └── ProductService.cs
│
└── MiniProject_CS/                Konsol interfeysi
    ├── Controllers/
    │   ├── CategoryController.cs
    │   └── ProductController.cs
    ├── Helpers/
    │   ├── ConsoleInput.cs        Təhlükəsiz giriş oxuma
    │   └── ConsolePrinter.cs      Rəngli çıxış
    └── Program.cs                 Menyu və try-catch
```

| Qat | Vəzifəsi |
|---|---|
| **Domain** | Yalnız modelləri saxlayır, heç nədən asılı deyil |
| **Repository** | Əlavə etmək, silmək, tapmaq; Id və yaradılma tarixini avtomatik verir |
| **Service** | Bütün yoxlamalar və qaydalar; problem olduqda exception atır |
| **MiniProject_CS** | İstifadəçidən məlumat alır, Service-i çağırır, nəticəni göstərir |

---

## 📋 Menyu və əməliyyatlar

### Kateqoriyalar

| № | Əməliyyat | Təsviri |
|---|---|---|
| 1 | Kateqoriya yarat | Yeni kateqoriya əlavə edir |
| 2 | Kateqoriyanı yenilə | Seçilmiş kateqoriyanın adını dəyişir |
| 3 | Kateqoriyanı Id ilə sil | Təsdiqdən sonra kateqoriyanı silir |
| 4 | Kateqoriyanı Id ilə göstər | Bir kateqoriyanın məlumatlarını göstərir |
| 5 | Kateqoriyaları ada görə sırala | A–Z ardıcıllığı ilə göstərir |
| 6 | Kateqoriyaları ada görə axtar | Adında yazılan mətn olanları tapır |
| 7 | Bütün kateqoriyaları göstər | Bütün siyahını göstərir |

### Məhsullar

| № | Əməliyyat | Təsviri |
|---|---|---|
| 8 | Məhsul yarat | Ad, say, qiymət və kateqoriya ilə məhsul əlavə edir |
| 9 | Məhsulu yenilə | İstənilən sahəni dəyişir |
| 10 | Məhsulu Id ilə sil | Təsdiqdən sonra məhsulu silir |
| 11 | Məhsulu Id ilə göstər | Ad, say, qiymət, kateqoriya və tarixi göstərir |
| 12 | Məhsulları ada görə axtar | Adında yazılan mətn olanları tapır |
| 13 | Kateqoriya adına görə filtrlə | Kateqoriya adı **tam uyğun** olan məhsulları göstərir |
| 14 | Qiymətə görə sırala | Ucuzdan bahaya göstərir |
| 15 | Bütün məhsulları göstər | Kateqoriya adı ilə birlikdə göstərir |
| 0 | Çıxış | Proqramı bağlayır |

---

## 📖 İstifadə qaydası

### Tövsiyə olunan ardıcıllıq

1. Əvvəlcə **kateqoriya yaradın** (`1`). Kateqoriya olmadan məhsul yaratmaq olmur.
2. Sonra **məhsul yaradın** (`8`). Kateqoriya Id-si soruşulanda mövcud kateqoriyalar ekranda göstərilir.
3. Siyahılara baxmaq üçün `7` və `15` seçimlərindən istifadə edin.

### Nümunə: məhsul yaratmaq

```
Seçiminizi daxil edin: 8

Məhsul adını daxil edin: iPhone 15
Məhsul sayını daxil edin: 10
Məhsul qiymətini daxil edin: 2499,90
Id: 1 | Ad: Telefon | Yaradılma tarixi: 08.12.2026 14:40
Kateqoriya Id-sini daxil edin: 1
Məhsul uğurla yaradıldı.
```

### Yeniləmə (2 və 9)

- Seçim edilən kimi **bütün siyahı** göstərilir, sonra Id soruşulur.
- Dəyişmək istəmədiyiniz sahəni **boş buraxıb Enter** basın: köhnə dəyər qalacaq.
- Yeni dəyər köhnə ilə eynidirsə, xəbərdarlıq çıxır və həmin sahə yenidən soruşulur.
- Heç bir sahə dəyişdirilməyibsə, "Heç bir dəyişiklik edilmədi." mesajı çıxır.
- Yaradılma tarixi yeniləmə zamanı **dəyişmir**.

```
Dəyişmək istəmədiyiniz sahəni boş buraxın, köhnə dəyər qalacaq.
Məhsul adını daxil edin:
Məhsul sayını daxil edin: 12
Məhsul qiymətini daxil edin:
Kateqoriya Id-sini daxil edin:
Məhsul uğurla yeniləndi.
```

### Silmə (3 və 10)

- Seçim edilən kimi **bütün siyahı** göstərilir, sonra Id soruşulur.
- Seçilmiş element göstərilir və təsdiq istənilir: `b` (bəli) və ya `x` (xeyr).
- Kateqoriyanın məhsulları varsa, onların sayı göstərilir və kateqoriyanı **məhsulları ilə birlikdə** silmək təklif olunur. `x` seçilsə, heç nə silinmir.

```
Diqqət! Bu kateqoriyaya aid məhsul sayı: 2
Kateqoriyanı bütün məhsulları ilə birlikdə silmək istəyirsiniz? (b - bəli / x - xeyr): x
Əməliyyat ləğv edildi.
```

### Axtarış və filtr (6, 12, 13)

| Əməliyyat | Necə işləyir | Nümunə |
|---|---|---|
| Axtarış (6, 12) | Adın **içində** mətn varsa tapır | `tel` → `Telefon`, `MOBİL TELEFON` |
| Axtarış, boş mətn | **Bütün** siyahını göstərir | Enter → hamısı |
| Filtr (13) | Kateqoriya adı **tam** uyğun olmalıdır | `telefon` → `Telefon` ✅, `tel` → ❌ |

Hər üçündə böyük və kiçik hərf fərqləndirilmir.

---

## ✍️ Daxiletmə qaydaları

Hər sahə **yazılan anda** yoxlanır. Səhv olduqda mesaj göstərilir və yalnız həmin sahə yenidən soruşulur.

| Sahə | Qayda | Qəbul olunur | Qəbul olunmur |
|---|---|---|---|
| **Ad** | Boş ola bilməz | `Telefon` | ` ` (boşluq) |
| | Ən azı 1 hərf olmalıdır | `iPhone 15`, `A4` | `123`, `!!!` |
| | Təkrarlana bilməz (hərf böyüklüyü nəzərə alınmır) | `Salam` | `SALAM` (əgər `Salam` varsa) |
| **Say** | Tam ədəd, mənfi deyil | `0`, `10` | `-5`, `-0`, `+5`, `abc`, `2.5` |
| **Qiymət** | Rəqəm, 0-dan böyük | `12,50`, `12.50`, `100` | `0`, `-0`, `-3`, `+12`, `abc` |
| **Id** | Müsbət tam ədəd | `1`, `25` | `0`, `-1`, `+1`, `abc` |
| **Menyu** | 0–15 arası rəqəm | `3` | `25`, `+3`, `abc` |
| **Təsdiq** | `b` / `bəli` və ya `x` / `xeyr` | `b`, `X` | `hə`, `1` |

> 💡 Qiymətdə həm vergül (`12,50`), həm də nöqtə (`12.50`) işləyir.

---

## 🛡 Xətaların idarə olunması

Proqram heç bir halda çökmür. Qoruma 3 səviyyədə qurulub:

1. **Format yoxlaması** (`ConsoleInput`): hərf, boş giriş və işarələr `TryParse` ilə tutulur və dəyər yenidən soruşulur.
2. **Biznes qaydaları** (`Service`): qayda pozulanda xüsusi exception atılır.
3. **Ümumi `try-catch`** (`Program.cs`): bütün exception-lar tutulur, mesaj göstərilir və menyuya qayıdılır.

| Exception | Nə vaxt atılır |
|---|---|
| `NotFoundException` | Id ilə kateqoriya və ya məhsul tapılmadıqda |
| `EmptyNameException` | Ad boş olduqda |
| `InvalidNameException` | Adda heç bir hərf olmadıqda |
| `AlreadyExistsException` | Eyni adda kateqoriya və ya məhsul artıq mövcud olduqda |
| `NegativeValueException` | Say mənfi, qiymət mənfi və ya 0 olduqda |
| `CategoryHasProductsException` | Məhsulu olan kateqoriya təsdiqsiz silinmək istənildikdə |
| `Exception` | Gözlənilməz hər hansı xəta (son müdafiə) |

Boş siyahı və nəticəsiz axtarış **xəta sayılmır**: bu hallarda sadəcə məlumat mesajı göstərilir.

---

## 🎨 Rənglər

| Rəng | Mənası |
|---|---|
| 🔵 Mavi | Menyu |
| 🟢 Yaşıl | Uğurlu əməliyyat |
| 🔴 Qırmızı | Xəta və yanlış giriş |
| 🟡 Sarı | Xəbərdarlıq, boş siyahı, ləğv edilmiş əməliyyat |
| ⚪ Ağ | Siyahılar və məlumat |
| ⚫ Boz | "Davam etmək üçün istənilən düyməyə basın..." |

Əvvəlki əməliyyatların nəticələri ekranda qalır, yuxarı sürüşdürərək onlara baxmaq olar.
