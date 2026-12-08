namespace Service.Helpers.Constants
{
    public static class Messages
    {
        public const string Menu =
@"
========== SHOP APPLICATION ==========
 1 - Kateqoriya yarat
 2 - Kateqoriyanı yenilə
 3 - Kateqoriyanı Id ilə sil
 4 - Kateqoriyanı Id ilə göstər
 5 - Kateqoriyaları ada görə sırala
 6 - Kateqoriyaları ada görə axtar
 7 - Bütün kateqoriyaları göstər
 8 - Məhsul yarat
 9 - Məhsulu yenilə
10 - Məhsulu Id ilə sil
11 - Məhsulu Id ilə göstər
12 - Məhsulları ada görə axtar
13 - Məhsulları kateqoriya adına görə filtrlə
14 - Məhsulları qiymətə görə sırala
15 - Bütün məhsulları göstər
 0 - Çıxış
======================================";

        public const string ChooseOption = "Seçiminizi daxil edin: ";
        public const string WrongChoice = "Belə seçim yoxdur. 0-15 arası rəqəm daxil edin.";
        public const string Goodbye = "Proqram bağlandı. Sağ olun!";

        public const string EnterCategoryName = "Kateqoriya adını daxil edin: ";
        public const string EnterCategoryId = "Kateqoriya Id-sini daxil edin: ";
        public const string EnterProductName = "Məhsul adını daxil edin: ";
        public const string EnterProductId = "Məhsul Id-sini daxil edin: ";
        public const string EnterProductCount = "Məhsul sayını daxil edin: ";
        public const string EnterProductPrice = "Məhsul qiymətini daxil edin: ";
        public const string EnterSearchText = "Axtarış mətnini daxil edin (boş buraxsanız, hamısı göstəriləcək): ";

        public const string CategoryCreated = "Kateqoriya uğurla yaradıldı.";
        public const string CategoryUpdated = "Kateqoriya uğurla yeniləndi.";
        public const string CategoryDeleted = "Kateqoriya uğurla silindi.";
        public const string CategoryNotFound = "Bu Id ilə kateqoriya tapılmadı.";
        public const string CategoryHasProducts = "Bu kateqoriyada məhsul var, ona görə silinə bilməz. Əvvəlcə məhsulları silin.";
        public const string CategoryListEmpty = "Kateqoriya siyahısı boşdur.";
        public const string CategoryCreateFirst = "Məhsul yaratmaq üçün əvvəlcə kateqoriya yaradın.";
        public const string CategoryAlreadyExists = "Bu adda kateqoriya artıq mövcuddur.";

        public const string ProductCreated = "Məhsul uğurla yaradıldı.";
        public const string ProductUpdated = "Məhsul uğurla yeniləndi.";
        public const string ProductDeleted = "Məhsul uğurla silindi.";
        public const string ProductNotFound = "Bu Id ilə məhsul tapılmadı.";
        public const string ProductListEmpty = "Məhsul siyahısı boşdur.";
        public const string ProductAlreadyExists = "Bu adda məhsul artıq mövcuddur.";

        public const string EmptyName = "Ad boş ola bilməz.";
        public const string NameMustHaveLetter = "Ad ən azı 1 hərf ehtiva etməlidir.";
        public const string EmptySearchText = "Axtarış mətni boş ola bilməz.";
        public const string NegativeCount = "Məhsul sayı mənfi ola bilməz.";
        public const string NegativePrice = "Qiymət mənfi ola bilməz.";
        public const string PriceMustBePositive = "Qiymət 0-dan böyük olmalıdır.";
        public const string UpdateHint = "Dəyişmək istəmədiyiniz sahəni boş buraxın, köhnə dəyər qalacaq.";
        public const string SameName = "Yeni ad əvvəlki ilə eynidir. Başqa ad yazın və ya boş buraxın.";
        public const string SameCount = "Yeni say əvvəlki ilə eynidir. Başqa say yazın və ya boş buraxın.";
        public const string SamePrice = "Yeni qiymət əvvəlki ilə eynidir. Başqa qiymət yazın və ya boş buraxın.";
        public const string SameCategory = "Məhsul artıq bu kateqoriyadadır. Başqa Id yazın və ya boş buraxın.";
        public const string NothingChanged = "Heç bir dəyişiklik edilmədi.";
        public const string DeleteCategoryQuestion = "Kateqoriyanı silməkdən əminsiniz? (b - bəli / x - xeyr): ";
        public const string DeleteProductQuestion = "Məhsulu silməkdən əminsiniz? (b - bəli / x - xeyr): ";
        public const string DeleteWithProductsQuestion = "Kateqoriyanı bütün məhsulları ilə birlikdə silmək istəyirsiniz? (b - bəli / x - xeyr): ";
        public const string CategoryHasProductsWarning = "Diqqət! Bu kateqoriyaya aid məhsul sayı: ";
        public const string CategoryDeletedWithProducts = "Kateqoriya və onun bütün məhsulları uğurla silindi.";
        public const string OperationCancelled = "Əməliyyat ləğv edildi.";
        public const string WrongYesNo = "Yalnız b (bəli) və ya x (xeyr) daxil edin.";
        public const string PressAnyKey = "Davam etmək üçün istənilən düyməyə basın...";
        public const string SelectedItem = "Seçilmiş:";
        public const string WrongIdFormat = "Id müsbət tam ədəd olmalıdır.";
        public const string WrongCountFormat = "Say tam ədəd olmalıdır.";
        public const string WrongPriceFormat = "Qiymət rəqəm olmalıdır (məs: 12,50).";

        public const string NothingFound = "Axtarışa uyğun nəticə tapılmadı.";
        public const string UnexpectedError = "Gözlənilməz xəta baş verdi: ";
    }
}