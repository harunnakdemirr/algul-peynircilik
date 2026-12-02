using AlgulPeynircilik.Models;

namespace AlgulPeynircilik.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context, string webRootPath)
        {
            
            context.Database.EnsureCreated();

            if (context.Categories.Any()) return;

            var peynirler = new Category { Name = "Peynirler", Description = "Kahvaltılık, yöresel ve eritme peynir çeşitleri" };
            var etGrubu = new Category { Name = "Et & Şarküteri Grubu", Description = "Salam, sosis, sucuk ve şarküteri ürünleri" };
            var tereyagMargarin = new Category { Name = "Tereyağı & Margarin", Description = "Yayık tereyağları ve kahvaltılık margarinler" };
            var yumurta = new Category { Name = "Yumurta", Description = "Gezen tavuk, organik ve çiftlik yumurtaları" };
            var balRecel = new Category { Name = "Bal & Reçel", Description = "Çiçek, kestane ve yayla balları ile ev tipi reçeller" };
            var zeytin = new Category { Name = "Zeytin", Description = "Gemlik, çizme, kırma ve sele zeytin çeşitleri" };

            context.Categories.AddRange(peynirler, etGrubu, tereyagMargarin, yumurta, balRecel, zeytin);
            context.SaveChanges();

            var kahvaltilikPeynir = new Category
            {
                Name = "Kahvaltılık Peynirler",
                Description = "Sofraların klasik ve yöresel kahvaltılık peynirleri",
                ParentCategoryId = peynirler.Id
            };
            var eritmePeynir = new Category
            {
                Name = "Eritme & Yöresel Peynir Grubu",
                Description = "Tost, kuymak ve sıcak tariflere uygun peynirler",
                ParentCategoryId = peynirler.Id
            };

            context.Categories.AddRange(kahvaltilikPeynir, eritmePeynir);
            context.SaveChanges();

            var products = new List<Product>
            {
                // ================= PEYNİRLER (12 ÜRÜN) =================
                new Product { Name = "Uğurlu Eski Kaşar Peyniri", Brand = "Uğurlu", Unit = "1 kg", Price = 420, Calories = 385, Protein = 26.5, Fat = 30.0, Carbs = 2.1, Salt = 2.4, CategoryId = kahvaltilikPeynir.Id, ImageUrl = "/images/products/eskiuğur.webp" },
                new Product { Name = "Muratbey Topi Peyniri", Brand = "Muratbey", Unit = "250 gr", Price = 135, Calories = 310, Protein = 21.0, Fat = 24.0, Carbs = 2.5, Salt = 1.9, CategoryId = kahvaltilikPeynir.Id, ImageUrl = "/images/products/topi.webp" },
                new Product { Name = "Sütaş Kaşar Peyniri", Brand = "Sütaş", Unit = "600 gr", Price = 245, Calories = 353, Protein = 25.0, Fat = 27.0, Carbs = 2.6, Salt = 1.8, CategoryId = kahvaltilikPeynir.Id, ImageUrl = "/images/products/sütaş-kaşar.jpg" },
                new Product { Name = "İçim Labne Peyniri", Brand = "İçim", Unit = "400 gr", Price = 110, Calories = 225, Protein = 6.2, Fat = 20.5, Carbs = 4.1, Salt = 0.8, CategoryId = kahvaltilikPeynir.Id, ImageUrl = "/images/products/içim-labne.webp" },
                new Product { Name = "Karper Üçgen Peynir", Brand = "Karper", Unit = "24'lü (300 gr)", Price = 95, Calories = 248, Protein = 11.5, Fat = 20.0, Carbs = 5.5, Salt = 2.1, CategoryId = kahvaltilikPeynir.Id, ImageUrl = "/images/products/karper.webp" },
                new Product { Name = "Ezine Tam Yağlı Beyaz Peynir", Brand = "Algül Özel", Unit = "500 gr", Price = 230, Calories = 264, Protein = 16.8, Fat = 21.5, Carbs = 1.4, Salt = 2.2, CategoryId = kahvaltilikPeynir.Id, ImageUrl = "/images/products/ezine.webp" },
                new Product { Name = "Muratbey Lor Peyniri", Brand = "Muratbey", Unit = "500 gr", Price = 75, Calories = 165, Protein = 16.5, Fat = 9.0, Carbs = 4.2, Salt = 0.9, CategoryId = eritmePeynir.Id, ImageUrl = "/images/products/lorpeynir.jpeg" },
                new Product { Name = "Kebir Tam Yağlı Çeçil Peyniri", Brand = "Kebir", Unit = "500 gr", Price = 195, Calories = 290, Protein = 23.0, Fat = 21.0, Carbs = 2.0, Salt = 2.5, CategoryId = eritmePeynir.Id, ImageUrl = "/images/products/çeçil.webp" },
                new Product { Name = "Özgüllü Tam Yağlı Örgü Peyniri", Brand = "Özgüllü", Unit = "500 gr", Price = 190, Calories = 295, Protein = 22.5, Fat = 22.0, Carbs = 1.8, Salt = 2.6, CategoryId = eritmePeynir.Id, ImageUrl = "/images/products/ozgullu-peynir.jpeg" },
                new Product { Name = "Hellim Peyniri", Brand = "Yöresel", Unit = "250 gr", Price = 120, Calories = 321, Protein = 24.0, Fat = 25.0, Carbs = 1.5, Salt = 2.8, CategoryId = eritmePeynir.Id, ImageUrl = "/images/products/hellim-peyniri.webp" },
                new Product { Name = "Kolot Peyniri", Brand = "Karadeniz", Unit = "500 gr", Price = 210, Calories = 340, Protein = 24.5, Fat = 26.5, Carbs = 1.2, Salt = 2.2, CategoryId = eritmePeynir.Id, ImageUrl = "/images/products/kolotpeyniri.jpg" },
                new Product { Name = "Tel Peynir", Brand = "Yöresel", Unit = "500 gr", Price = 185, Calories = 285, Protein = 22.0, Fat = 20.5, Carbs = 2.3, Salt = 2.3, CategoryId = eritmePeynir.Id, ImageUrl = "/images/products/telpeynir.webp" },

                // ================= ET & ŞARKÜTERİ GRUBU (12 ÜRÜN) =================
                new Product { Name = "Torku Dana Macar Salam", Brand = "Torku", Unit = "250 gr", Price = 145, Calories = 265, Protein = 14.5, Fat = 21.5, Carbs = 3.2, Salt = 2.1, CategoryId = etGrubu.Id, ImageUrl = "/images/products/macar-salam.webp" },
                new Product { Name = "Danet Hindi Salam", Brand = "Danet", Unit = "250 gr", Price = 85, Calories = 185, Protein = 13.8, Fat = 12.5, Carbs = 4.0, Salt = 1.9, CategoryId = etGrubu.Id, ImageUrl = "/images/products/hindi-salam.webp" },
                new Product { Name = "Namet Hindi Füme Salam", Brand = "Namet", Unit = "150 gr", Price = 75, Calories = 112, Protein = 18.2, Fat = 3.1, Carbs = 2.8, Salt = 1.8, CategoryId = etGrubu.Id, ImageUrl = "/images/products/hindi-fume.jpg" },
                new Product { Name = "Pınar Piliç Sosis", Brand = "Pınar", Unit = "430 gr", Price = 105, Calories = 235, Protein = 12.0, Fat = 19.0, Carbs = 3.8, Salt = 2.0, CategoryId = etGrubu.Id, ImageUrl = "/images/products/pilic-sosis.png" },
                new Product { Name = "Beşler Piliç Sosis", Brand = "Beşler", Unit = "430 gr", Price = 95, Calories = 228, Protein = 11.8, Fat = 18.2, Carbs = 4.1, Salt = 2.1, CategoryId = etGrubu.Id, ImageUrl = "/images/products/besler-sosis.jpg" },
                new Product { Name = "Afyon Dana Kangal Sucuk", Brand = "Algül Özel", Unit = "400 gr", Price = 310, Calories = 380, Protein = 19.5, Fat = 32.0, Carbs = 2.5, Salt = 2.7, CategoryId = etGrubu.Id, ImageUrl = "/images/products/kangal-sucuk.webp" },
                new Product { Name = "Kayseri Çemeni Sıyrılmış Pastırma", Brand = "Yöresel", Unit = "150 gr", Price = 285, Calories = 242, Protein = 28.5, Fat = 12.8, Carbs = 1.2, Salt = 3.4, CategoryId = etGrubu.Id, ImageUrl = "/images/products/pastirma.jpg" },
                new Product { Name = "Dana Füme Kaburga", Brand = "Algül Özel", Unit = "150 gr", Price = 195, Calories = 215, Protein = 22.0, Fat = 13.0, Carbs = 1.5, Salt = 2.3, CategoryId = etGrubu.Id, ImageUrl = "/images/products/fume-kaburga.webp" },
                new Product { Name = "Fıstıklı Dana Salam", Brand = "Namet", Unit = "200 gr", Price = 130, Calories = 255, Protein = 15.0, Fat = 20.0, Carbs = 3.5, Salt = 2.0, CategoryId = etGrubu.Id, ImageUrl = "/images/products/fistikli-salam.jpg" },
                new Product { Name = "Kokteyl Piliç Sosis", Brand = "Pınar", Unit = "350 gr", Price = 98, Calories = 240, Protein = 12.2, Fat = 19.5, Carbs = 3.9, Salt = 2.0, CategoryId = etGrubu.Id, ImageUrl = "/images/products/kokteyl-sosis.webp" },
                new Product { Name = "Biberli Hindi Salam", Brand = "Danet", Unit = "200 gr", Price = 78, Calories = 178, Protein = 14.2, Fat = 11.8, Carbs = 3.6, Salt = 1.9, CategoryId = etGrubu.Id, ImageUrl = "/images/products/biberli-salam.jpg" },
                new Product { Name = "Kasap Sucuk (Acılı)", Brand = "Algül Özel", Unit = "400 gr", Price = 295, Calories = 372, Protein = 19.0, Fat = 31.2, Carbs = 2.7, Salt = 2.8, CategoryId = etGrubu.Id, ImageUrl = "/images/products/kasap-sucuk.webp" },

                // ================= TEREYAĞI & MARGARİN (12 ÜRÜN) =================
                new Product { Name = "Geleneksel Yayık Tereyağı", Brand = "Algül Özel", Unit = "1 kg", Price = 390, Calories = 717, Protein = 0.9, Fat = 81.0, Carbs = 0.1, Salt = 0.5, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/yayik-tereyagi.jpg" },
                new Product { Name = "Kahvaltılık Kase Margarin", Brand = "Sana / Becel", Unit = "250 gr", Price = 48, Calories = 540, Protein = 0.2, Fat = 60.0, Carbs = 0.5, Salt = 0.6, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/kase-margarin.jpg" },
                new Product { Name = "Trabzon Vakfıkebir Tereyağı", Brand = "Karadeniz", Unit = "500 gr", Price = 225, Calories = 715, Protein = 0.8, Fat = 80.5, Carbs = 0.1, Salt = 0.4, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/vakfikebir-tereyagi.webp" },
                new Product { Name = "Kars Çayır Tereyağı", Brand = "Yöresel", Unit = "500 gr", Price = 235, Calories = 720, Protein = 0.9, Fat = 81.5, Carbs = 0.1, Salt = 0.3, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/kars-tereyagi.webp" },
                new Product { Name = "Tuzsuz Kahvaltılık Tereyağı", Brand = "Sütaş", Unit = "500 gr", Price = 215, Calories = 716, Protein = 0.8, Fat = 80.8, Carbs = 0.1, Salt = 0.1, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/tuzsuz-tereyagi.jpg" },
                new Product { Name = "Rulo Köy Tereyağı", Brand = "Algül Özel", Unit = "750 gr", Price = 310, Calories = 718, Protein = 0.9, Fat = 81.2, Carbs = 0.1, Salt = 0.5, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/rulo-tereyagi.jpg" },
                new Product { Name = "Zeytinyağlı Kase Margarin", Brand = "Becel", Unit = "250 gr", Price = 54, Calories = 535, Protein = 0.2, Fat = 59.5, Carbs = 0.6, Salt = 0.6, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/zeytinyagli-margarin.webp" },
                new Product { Name = "Börek ve Hamur İşi Margarini", Brand = "Sana", Unit = "250 gr", Price = 45, Calories = 710, Protein = 0.1, Fat = 80.0, Carbs = 0.4, Salt = 0.5, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/boreklik-margarin.png" },
                new Product { Name = "Çiftlik Süzme Tereyağı", Brand = "Kebir", Unit = "500 gr", Price = 220, Calories = 714, Protein = 0.8, Fat = 80.4, Carbs = 0.1, Salt = 0.4, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/suzme-tereyagi.jpg" },
                new Product { Name = "Tereyağlı Klasik Margarin", Brand = "Teremyağ", Unit = "250 gr", Price = 46, Calories = 712, Protein = 0.2, Fat = 80.2, Carbs = 0.3, Salt = 0.5, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/klasik-margarin.jpeg" },
                new Product { Name = "Yayık Tuzlu Köy Tereyağı", Brand = "Yöresel", Unit = "500 gr", Price = 210, Calories = 708, Protein = 0.8, Fat = 79.8, Carbs = 0.1, Salt = 1.4, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/tuzlu-tereyagi.jpg" },
                new Product { Name = "Mini Porsiyon Kahvaltı Tereyağı", Brand = "Algül Özel", Unit = "12x15 gr", Price = 95, Calories = 716, Protein = 0.8, Fat = 80.8, Carbs = 0.1, Salt = 0.5, CategoryId = tereyagMargarin.Id, ImageUrl = "/images/products/mini-tereyagi.png" },

                // ================= YUMURTA (12 ÜRÜN) =================
                new Product { Name = "Gezen Tavuk Yumurtası (10'lu)", Brand = "Çiftlik", Unit = "10'lu Paket", Price = 115, Calories = 155, Protein = 12.6, Fat = 10.6, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/gezen-yumurta.jpg" },
                new Product { Name = "Çiftlik Yumurtası (10'lu)", Brand = "Çiftlik", Unit = "10'lu Koli", Price = 195, Calories = 155, Protein = 12.6, Fat = 10.6, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/buyuk-yumurta.jpeg" },
                new Product { Name = "Organik Sertifikalı Yumurta (10'lu)", Brand = "Algül Özel", Unit = "10'lu Paket", Price = 110, Calories = 152, Protein = 12.8, Fat = 10.2, Carbs = 1.0, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/organik-yumurta.jpg" },
                new Product { Name = "Omega-3 Zenginleştirilmiş Yumurta (12'li)", Brand = "Çiftlik", Unit = "12'li Paket", Price = 95, Calories = 158, Protein = 12.5, Fat = 11.0, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/omega3-yumurta.jpg" },
                new Product { Name = "Orta Boy Günlük Yumurta (15'li)", Brand = "Çiftlik", Unit = "15'li Paket", Price = 105, Calories = 154, Protein = 12.5, Fat = 10.5, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/orta-yumurta.png" },
                new Product { Name = "Kafessiz Tavuk Yumurtası (15'li)", Brand = "Yöresel", Unit = "15'li Paket", Price = 120, Calories = 155, Protein = 12.7, Fat = 10.6, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/kafessiz-yumurta.webp" },
                new Product { Name = "XL Büyük Boy Yumurta (10'lu)", Brand = "Çiftlik", Unit = "10'lu Paket", Price = 88, Calories = 156, Protein = 12.6, Fat = 10.7, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/xl-yumurta.jpeg" },
                new Product { Name = "Köy Yumurtası (30'lu)", Brand = "Algül Özel", Unit = "30'lu Koli", Price = 165, Calories = 157, Protein = 12.9, Fat = 10.8, Carbs = 1.0, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/koy-yumurtasi.webp" },
                new Product { Name = "Bıldırcın Yumurtası (24'lü)", Brand = "Yöresel", Unit = "24'lü Paket", Price = 92, Calories = 158, Protein = 13.1, Fat = 11.1, Carbs = 0.4, Salt = 0.4, CategoryId = yumurta.Id, ImageUrl = "/images/products/bildircin-yumurtasi.webp" },
                new Product { Name = "Aile Boyu Gezen Tavuk Yumurtası (30'lu)", Brand = "Çiftlik", Unit = "30'lu Koli", Price = 225, Calories = 155, Protein = 12.6, Fat = 10.6, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/aile-yumurta.jpg" },
                new Product { Name = "Kahvaltılık S Boy Yumurta (15'li)", Brand = "Çiftlik", Unit = "15'li Paket", Price = 94, Calories = 153, Protein = 12.4, Fat = 10.4, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/sboy-yumurta.jpg" },
                new Product { Name = "Özel Yemli Çiftlik Yumurtası (10'lu)", Brand = "Yöresel", Unit = "10'lu Paket", Price = 90, Calories = 155, Protein = 12.6, Fat = 10.5, Carbs = 1.1, Salt = 0.3, CategoryId = yumurta.Id, ImageUrl = "/images/products/ozel-yemli-yumurta.webp" },

                // ================= BAL & REÇEL (12 ÜRÜN) =================
                new Product { Name = "Anzer / Yayla Çiçek Balı", Brand = "Algül Özel", Unit = "850 gr", Price = 460, Calories = 304, Protein = 0.3, Fat = 0.0, Carbs = 82.4, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/cicek-bali.webp" },
                new Product { Name = "Kestane Balı", Brand = "Karadeniz", Unit = "850 gr", Price = 520, Calories = 310, Protein = 0.4, Fat = 0.0, Carbs = 81.8, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/kestane-bali.webp" },
                new Product { Name = "Süzme Çam Balı", Brand = "Yöresel", Unit = "850 gr", Price = 340, Calories = 302, Protein = 0.3, Fat = 0.0, Carbs = 82.0, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/cam-bali.png" },
                new Product { Name = "Petekli Karakovan Balı", Brand = "Algül Özel", Unit = "750 gr", Price = 490, Calories = 315, Protein = 0.4, Fat = 0.2, Carbs = 81.5, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/karakovan-bali.webp" },
                new Product { Name = "Ev Tipi Çilek Reçeli", Brand = "Algül Özel", Unit = "650 gr", Price = 145, Calories = 252, Protein = 0.4, Fat = 0.1, Carbs = 62.5, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/cilek-receli.jpeg" },
                new Product { Name = "Geleneksel Vişne Reçeli", Brand = "Yöresel", Unit = "650 gr", Price = 150, Calories = 248, Protein = 0.4, Fat = 0.1, Carbs = 61.8, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/visne-receli.jpg" },
                new Product { Name = "Bütün Ceviz Reçeli", Brand = "Algül Özel", Unit = "500 gr", Price = 210, Calories = 295, Protein = 2.4, Fat = 8.5, Carbs = 54.0, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/ceviz-receli.webp" },
                new Product { Name = "İncir Reçeli", Brand = "Ege Özel", Unit = "650 gr", Price = 155, Calories = 258, Protein = 0.6, Fat = 0.2, Carbs = 63.2, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/incir-receli.jpg" },
                new Product { Name = "Kayısı Reçeli", Brand = "Yöresel", Unit = "650 gr", Price = 140, Calories = 245, Protein = 0.5, Fat = 0.1, Carbs = 60.8, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/kayisi-receli.jpg" },
                new Product { Name = "Gül Yaprağı Reçeli", Brand = "Isparta", Unit = "400 gr", Price = 175, Calories = 260, Protein = 0.2, Fat = 0.0, Carbs = 64.5, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/gul-receli.png" },
                new Product { Name = "Ahududu Reçeli", Brand = "Yöresel", Unit = "600 gr", Price = 165, Calories = 244, Protein = 0.5, Fat = 0.2, Carbs = 59.8, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/ahududu-receli.webp" },
                new Product { Name = "Ayva Reçeli", Brand = "Algül Özel", Unit = "650 gr", Price = 142, Calories = 250, Protein = 0.3, Fat = 0.1, Carbs = 62.0, Salt = 0.0, CategoryId = balRecel.Id, ImageUrl = "/images/products/ayva-receli.jpg" },

                // ================= ZEYTİN (12 ÜRÜN) =================
                new Product { Name = "Gemlik Siyah Zeytin (Yağlı)", Brand = "Marmara", Unit = "1 kg", Price = 240, Calories = 215, Protein = 1.6, Fat = 21.5, Carbs = 3.2, Salt = 3.4, CategoryId = zeytin.Id, ImageUrl = "/images/products/az-tuzlu-zeytin.webp" },
                new Product { Name = "Çizme Yeşil Zeytin", Brand = "Ege Özel", Unit = "1 kg", Price = 210, Calories = 145, Protein = 1.1, Fat = 14.0, Carbs = 3.8, Salt = 3.1, CategoryId = zeytin.Id, ImageUrl = "/images/products/cizme-zeytin.webp" },
                new Product { Name = "Kırma Yeşil Zeytin", Brand = "Ege Özel", Unit = "1 kg", Price = 215, Calories = 148, Protein = 1.1, Fat = 14.2, Carbs = 3.6, Salt = 3.2, CategoryId = zeytin.Id, ImageUrl = "/images/products/kirma-zeytin.webp" },
                new Product { Name = "Sele Siyah Zeytin", Brand = "Marmara", Unit = "1 kg", Price = 265, Calories = 230, Protein = 1.8, Fat = 23.0, Carbs = 2.8, Salt = 3.6, CategoryId = zeytin.Id, ImageUrl = "/images/products/sele-zeytin.jpg" },
                new Product { Name = "Biber Dolgulu Yeşil Zeytin", Brand = "Algül Özel", Unit = "500 gr", Price = 155, Calories = 165, Protein = 1.2, Fat = 15.5, Carbs = 4.5, Salt = 3.0, CategoryId = zeytin.Id, ImageUrl = "/images/products/biberli-zeytin.jpg" },
                new Product { Name = "Çekirdeksiz Siyah Zeytin", Brand = "Marmara", Unit = "800 gr", Price = 225, Calories = 210, Protein = 1.5, Fat = 21.0, Carbs = 3.0, Salt = 3.2, CategoryId = zeytin.Id, ImageUrl = "/images/products/cekirdeksiz-siyah-zeytin.webp" },
                new Product { Name = "Çekirdeksiz Yeşil Zeytin", Brand = "Ege Özel", Unit = "800 gr", Price = 205, Calories = 142, Protein = 1.0, Fat = 13.8, Carbs = 3.7, Salt = 3.0, CategoryId = zeytin.Id, ImageUrl = "/images/products/cekirdeksiz-yesil-zeytin.jpg" },
                new Product { Name = "Kekikli Zeytinyağlı Kokteyl Zeytin", Brand = "Algül Özel", Unit = "500 gr", Price = 148, Calories = 175, Protein = 1.2, Fat = 17.0, Carbs = 3.4, Salt = 2.9, CategoryId = zeytin.Id, ImageUrl = "/images/products/kokteyl-zeytin.webp" },
                new Product { Name = "Hurma Siyah Zeytin", Brand = "Yöresel", Unit = "1 kg", Price = 250, Calories = 222, Protein = 1.7, Fat = 22.0, Carbs = 3.1, Salt = 2.5, CategoryId = zeytin.Id, ImageUrl = "/images/products/hurma-zeytin.jpg" },
                new Product { Name = "Kalamata Siyah Zeytin", Brand = "Ege Özel", Unit = "500 gr", Price = 160, Calories = 205, Protein = 1.4, Fat = 20.2, Carbs = 3.5, Salt = 3.3, CategoryId = zeytin.Id, ImageUrl = "/images/products/kalamata-zeytin.jpg" },
                new Product { Name = "Az Tuzlu Gemlik Zeytin", Brand = "Marmara", Unit = "1 kg", Price = 245, Calories = 212, Protein = 1.6, Fat = 21.2, Carbs = 3.2, Salt = 1.8, CategoryId = zeytin.Id, ImageUrl = "/images/products/gemlik-zeytin.webp" },
                new Product { Name = "Sarımsaklı ve Biberli Zeytin Ezmesi", Brand = "Algül Özel", Unit = "350 gr", Price = 125, Calories = 240, Protein = 1.4, Fat = 24.0, Carbs = 4.2, Salt = 2.6, CategoryId = zeytin.Id, ImageUrl = "/images/products/zeytin-ezmesi.webp" }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}