namespace El_project.Models
{
    public class Home
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CategorySlug { get; set; }     // عشان الفلتر: vitamins, personal-care, medical
        public string CategoryDisplay { get; set; }  // الاسم اللي بيظهر في الكارت: VITAMINS
        public decimal Price { get; set; }
        public string BadgeText { get; set; }        // BESTSELLER أو NEW أو فاضي
        public string BadgeClass { get; set; }       // new-badge أو فاضي
        public string ImageBgClass { get; set; }     // vitamin-art, care-art, medical-art...
        public string ArtHtml { get; set; }          // تصميم العلبة أو الجهاز اللي جوه الكارت
        public string Stars { get; set; }            // ★★★★★
        public int ReviewsCount { get; set; }
    }
}