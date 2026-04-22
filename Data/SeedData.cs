using SupermarketManagement.Helpers;
using SupermarketManagement.Models;

namespace SupermarketManagement.Data
{
    public static class SeedData
    {
        // placehold.co luôn hoạt động, không block hotlink
        // Dùng màu theo danh mục để dễ nhận biết
        private static string Img(string color, string text)
            => $"https://placehold.co/400x400/{color}/ffffff?text={Uri.EscapeDataString(text)}&font=roboto";

        public static void Initialize(SupermarketContext db)
        {
            SeedUsers(db);
            SeedSuppliers(db);
            SeedCategories(db);
            SeedProducts(db);
            SeedDiscounts(db);
            SeedCustomers(db);
        }

        private static void SeedUsers(SupermarketContext db)
        {
            if (db.Users.Any()) return;
            db.Users.AddRange(
                new User { Username = "admin",     PasswordHash = PasswordHelper.Hash("Admin@123"),  FullName = "Quản trị viên",  Role = "Admin",     Email = "admin@sieuthizzz.vn",    Phone = "0901000001" },
                new User { Username = "nhanvien1", PasswordHash = PasswordHelper.Hash("Nv@123456"),  FullName = "Nguyễn Văn An",  Role = "Staff",     Email = "an@sieuthizzz.vn",       Phone = "0901000002" },
                new User { Username = "nhanvien2", PasswordHash = PasswordHelper.Hash("Nv@123456"),  FullName = "Trần Thị Bình",  Role = "Staff",     Email = "binh@sieuthizzz.vn",     Phone = "0901000003" },
                new User { Username = "ketoan",    PasswordHash = PasswordHelper.Hash("Kt@123456"),  FullName = "Lê Minh Châu",   Role = "Accountant", Email = "chau@sieuthizzz.vn",    Phone = "0901000004" }
            );
            db.SaveChanges();
        }

        private static void SeedSuppliers(SupermarketContext db)
        {
            if (db.Suppliers.Any()) return;
            db.Suppliers.AddRange(
                new Supplier { SupplierName = "Công ty TNHH Vinamilk",       ContactName = "Nguyễn Thành Long", Phone = "02838123456", Email = "supply@vinamilk.com.vn",  Address = "10 Tân Trào, Q.7, TP.HCM" },
                new Supplier { SupplierName = "Masan Consumer Holdings",      ContactName = "Trần Quốc Việt",    Phone = "02839876543", Email = "supply@masan.com.vn",      Address = "Tầng 12, Kumho Asiana, Q.1, TP.HCM" },
                new Supplier { SupplierName = "Công ty CP Acecook Việt Nam",  ContactName = "Phạm Thị Hoa",      Phone = "02836543210", Email = "supply@acecook.com.vn",    Address = "KCN Tân Bình, TP.HCM" },
                new Supplier { SupplierName = "Unilever Việt Nam",            ContactName = "Lê Văn Đức",        Phone = "02835678901", Email = "supply@unilever.com.vn",   Address = "156 Nguyễn Lương Bằng, Q.7, TP.HCM" },
                new Supplier { SupplierName = "Công ty CP Kinh Đô",           ContactName = "Hoàng Minh Tuấn",   Phone = "02834567890", Email = "supply@kinhdo.vn",         Address = "141 Nguyễn Du, Q.1, TP.HCM" },
                new Supplier { SupplierName = "Tập đoàn TH True Milk",       ContactName = "Ngô Thị Lan",       Phone = "02833456789", Email = "supply@thmilk.vn",         Address = "Nghĩa Đàn, Nghệ An" },
                new Supplier { SupplierName = "Công ty TNHH Nestle Việt Nam", ContactName = "Đặng Văn Hùng",    Phone = "02832345678", Email = "supply@nestle.com.vn",     Address = "Đồng Nai" },
                new Supplier { SupplierName = "Rau sạch VinEco",              ContactName = "Bùi Thị Mai",       Phone = "02831234567", Email = "supply@vineco.vn",         Address = "Vinhomes Smart City, Hà Nội" }
            );
            db.SaveChanges();
        }

        private static void SeedCategories(SupermarketContext db)
        {
            // Nếu chỉ có ít danh mục cũ → xóa và seed lại đầy đủ
            if (db.Categories.Any() && db.Categories.Count() < 10)
            {
                db.Products.RemoveRange(db.Products);
                db.Categories.RemoveRange(db.Categories);
                db.SaveChanges();
            }
            if (db.Categories.Any()) return;
            db.Categories.AddRange(
                new Category { CategoryName = "Rau củ quả tươi",         Description = "Rau xanh, củ quả, trái cây tươi mỗi ngày" },
                new Category { CategoryName = "Thịt & Hải sản",          Description = "Thịt heo, bò, gà, tôm, cá tươi sống" },
                new Category { CategoryName = "Sữa & Sản phẩm sữa",      Description = "Sữa tươi, sữa chua, phô mai, bơ" },
                new Category { CategoryName = "Bánh kẹo & Snack",         Description = "Bánh quy, kẹo, snack, chocolate" },
                new Category { CategoryName = "Mì & Thực phẩm khô",      Description = "Mì gói, bún, phở, gạo, đường, muối" },
                new Category { CategoryName = "Đồ uống & Nước giải khát", Description = "Nước ngọt, nước trái cây, trà, cà phê" },
                new Category { CategoryName = "Gia vị & Dầu ăn",         Description = "Nước mắm, tương, dầu ăn, gia vị nấu ăn" },
                new Category { CategoryName = "Chăm sóc cá nhân",        Description = "Dầu gội, sữa tắm, kem đánh răng, mỹ phẩm" },
                new Category { CategoryName = "Hóa phẩm gia dụng",       Description = "Nước rửa chén, bột giặt, nước lau sàn" },
                new Category { CategoryName = "Đồ dùng nhà bếp",         Description = "Hộp đựng thực phẩm, màng bọc, giấy bạc" },
                new Category { CategoryName = "Đông lạnh & Chế biến",    Description = "Xúc xích, chả giò, thực phẩm đông lạnh" },
                new Category { CategoryName = "Bia & Rượu",               Description = "Bia lon, bia chai, rượu vang, rượu mạnh" }
            );
            db.SaveChanges();
        }

        private static void SeedProducts(SupermarketContext db)
        {
            // Nếu đã có sản phẩm nhưng không có ảnh → xóa và seed lại
            if (db.Products.Any() && db.Products.All(p => p.ImageUrl == null))
            {
                db.ProductDiscounts.RemoveRange(db.ProductDiscounts);
                db.Products.RemoveRange(db.Products);
                db.SaveChanges();
            }
            if (db.Products.Any()) return;

            int catRau=1, catThit=2, catSua=3, catBanh=4, catMi=5, catNuoc=6,
                catGiaVi=7, catChamSoc=8, catHoaPham=9, catBepNuoc=10, catDongLanh=11, catBia=12;
            int supVinamilk=1, supMasan=2, supAcecook=3, supUnilever=4,
                supKinhDo=5, supTH=6, supNestle=7, supVinEco=8;

            // Màu theo danh mục: xanh lá=rau, đỏ=thịt, xanh dương=sữa, cam=bánh, nâu=mì, tím=uống, vàng=gia vị, hồng=chăm sóc, xanh cyan=hóa phẩm, xám=bếp, tím đậm=đông lạnh, vàng đậm=bia
            var p = new List<Product>
            {
                // ── RAU CỦ QUẢ (xanh lá) ──
                new Product { ProductName="Cà chua bi đỏ (500g)",          CategoryId=catRau,  SupplierId=supVinEco,   Price=18000,  CostPrice=12000, StockQuantity=150, Barcode="8934673000001", Description="Cà chua bi tươi, ngọt, giàu vitamin C",          ImageUrl=Img("4caf50","Cà+chua+bi") },
                new Product { ProductName="Rau muống bó (300g)",            CategoryId=catRau,  SupplierId=supVinEco,   Price=8000,   CostPrice=5000,  StockQuantity=200, Barcode="8934673000002", Description="Rau muống tươi xanh, sạch, an toàn",             ImageUrl=Img("388e3c","Rau+muống") },
                new Product { ProductName="Cải thảo (1kg)",                 CategoryId=catRau,  SupplierId=supVinEco,   Price=15000,  CostPrice=10000, StockQuantity=120, Barcode="8934673000003", Description="Cải thảo tươi, giòn, phù hợp nấu lẩu",           ImageUrl=Img("66bb6a","Cải+thảo") },
                new Product { ProductName="Cà rốt Đà Lạt (500g)",           CategoryId=catRau,  SupplierId=supVinEco,   Price=12000,  CostPrice=8000,  StockQuantity=180, Barcode="8934673000004", Description="Cà rốt Đà Lạt ngọt, giàu beta-carotene",         ImageUrl=Img("ff7043","Cà+rốt") },
                new Product { ProductName="Khoai tây Đà Lạt (1kg)",         CategoryId=catRau,  SupplierId=supVinEco,   Price=22000,  CostPrice=15000, StockQuantity=160, Barcode="8934673000005", Description="Khoai tây Đà Lạt bở, thơm ngon",                 ImageUrl=Img("a5d6a7","Khoai+tây") },
                new Product { ProductName="Bắp cải xanh (~800g)",           CategoryId=catRau,  SupplierId=supVinEco,   Price=14000,  CostPrice=9000,  StockQuantity=100, Barcode="8934673000006", Description="Bắp cải xanh tươi, giòn ngọt",                   ImageUrl=Img("2e7d32","Bắp+cải") },
                new Product { ProductName="Dưa hấu không hạt (~3kg)",       CategoryId=catRau,  SupplierId=supVinEco,   Price=45000,  CostPrice=30000, StockQuantity=80,  Barcode="8934673000007", Description="Dưa hấu không hạt, đỏ tươi, ngọt mát",           ImageUrl=Img("e53935","Dưa+hấu") },
                new Product { ProductName="Xoài cát Hòa Lộc (1kg)",         CategoryId=catRau,  SupplierId=supVinEco,   Price=55000,  CostPrice=38000, StockQuantity=90,  Barcode="8934673000008", Description="Xoài cát Hòa Lộc thơm ngon, ngọt đậm",           ImageUrl=Img("ffd54f","Xoài+cát") },
                new Product { ProductName="Chuối già Nam Mỹ (nải ~1.2kg)",  CategoryId=catRau,  SupplierId=supVinEco,   Price=28000,  CostPrice=18000, StockQuantity=120, Barcode="8934673000009", Description="Chuối già Nam Mỹ chín vàng, ngọt thơm",           ImageUrl=Img("ffcc02","Chuối") },
                new Product { ProductName="Ổi lê Đài Loan (500g)",          CategoryId=catRau,  SupplierId=supVinEco,   Price=32000,  CostPrice=22000, StockQuantity=100, Barcode="8934673000010", Description="Ổi lê Đài Loan giòn ngọt, ít hạt",               ImageUrl=Img("81c784","Ổi+lê") },

                // ── THỊT & HẢI SẢN (đỏ) ──
                new Product { ProductName="Thịt ba chỉ heo (500g)",         CategoryId=catThit, SupplierId=supMasan,    Price=65000,  CostPrice=50000, StockQuantity=80,  Barcode="8934673000011", Description="Thịt ba chỉ tươi, tỷ lệ nạc mỡ cân đối",        ImageUrl=Img("c62828","Ba+chỉ+heo") },
                new Product { ProductName="Ức gà không xương (500g)",        CategoryId=catThit, SupplierId=supMasan,    Price=55000,  CostPrice=42000, StockQuantity=100, Barcode="8934673000012", Description="Ức gà tươi, ít béo, giàu protein",               ImageUrl=Img("ef5350","Ức+gà") },
                new Product { ProductName="Tôm sú tươi (500g)",              CategoryId=catThit, SupplierId=supMasan,    Price=120000, CostPrice=90000, StockQuantity=60,  Barcode="8934673000013", Description="Tôm sú tươi sống, thịt chắc ngọt",               ImageUrl=Img("e57373","Tôm+sú") },
                new Product { ProductName="Cá hồi phi lê (300g)",            CategoryId=catThit, SupplierId=supMasan,    Price=145000, CostPrice=110000,StockQuantity=50,  Barcode="8934673000014", Description="Cá hồi Na Uy phi lê tươi, giàu omega-3",         ImageUrl=Img("ff8a65","Cá+hồi") },
                new Product { ProductName="Thịt bò thăn nội (300g)",         CategoryId=catThit, SupplierId=supMasan,    Price=135000, CostPrice=105000,StockQuantity=70,  Barcode="8934673000015", Description="Thịt bò thăn nội mềm, thích hợp nướng/xào",     ImageUrl=Img("b71c1c","Thịt+bò") },
                new Product { ProductName="Cá basa phi lê đông lạnh (500g)",CategoryId=catThit, SupplierId=supMasan,    Price=58000,  CostPrice=44000, StockQuantity=90,  Barcode="8934673000016", Description="Cá basa phi lê đông lạnh, thịt trắng mềm",       ImageUrl=Img("ef9a9a","Cá+basa") },

                // ── SỮA & SẢN PHẨM SỮA (xanh dương) ──
                new Product { ProductName="Sữa tươi Vinamilk 100% (1L)",     CategoryId=catSua,  SupplierId=supVinamilk, Price=32000,  CostPrice=24000, StockQuantity=300, Barcode="8934673000021", Description="Sữa tươi tiệt trùng nguyên chất 100%",           ImageUrl=Img("1565c0","Sữa+Vinamilk") },
                new Product { ProductName="Sữa chua Vinamilk KĐ (4 hũ)",     CategoryId=catSua,  SupplierId=supVinamilk, Price=28000,  CostPrice=20000, StockQuantity=250, Barcode="8934673000022", Description="Sữa chua lên men tự nhiên, không đường",          ImageUrl=Img("1976d2","Sữa+chua") },
                new Product { ProductName="Sữa tươi TH True Milk (1L)",      CategoryId=catSua,  SupplierId=supTH,       Price=34000,  CostPrice=26000, StockQuantity=280, Barcode="8934673000023", Description="Sữa tươi sạch từ trang trại TH",                 ImageUrl=Img("42a5f5","TH+True+Milk") },
                new Product { ProductName="Phô mai con bò cười (8 miếng)",   CategoryId=catSua,  SupplierId=supNestle,   Price=42000,  CostPrice=32000, StockQuantity=180, Barcode="8934673000024", Description="Phô mai kem mềm, thơm ngon cho cả gia đình",     ImageUrl=Img("64b5f6","Phô+mai") },
                new Product { ProductName="Bơ lạt Anchor (200g)",            CategoryId=catSua,  SupplierId=supNestle,   Price=68000,  CostPrice=52000, StockQuantity=120, Barcode="8934673000025", Description="Bơ lạt Anchor New Zealand, thơm béo",             ImageUrl=Img("90caf9","Bơ+Anchor") },
                new Product { ProductName="Sữa đặc Ông Thọ (380g)",          CategoryId=catSua,  SupplierId=supVinamilk, Price=22000,  CostPrice=16000, StockQuantity=200, Barcode="8934673000026", Description="Sữa đặc có đường Ông Thọ truyền thống",          ImageUrl=Img("0d47a1","Sữa+đặc") },
                new Product { ProductName="Sữa bột Ensure Gold (400g)",      CategoryId=catSua,  SupplierId=supNestle,   Price=285000, CostPrice=220000,StockQuantity=80,  Barcode="8934673000027", Description="Sữa bột Ensure Gold dinh dưỡng cho người lớn",   ImageUrl=Img("1e88e5","Ensure+Gold") },

                // ── BÁNH KẸO & SNACK (cam) ──
                new Product { ProductName="Bánh quy Oreo (137g)",            CategoryId=catBanh, SupplierId=supNestle,   Price=22000,  CostPrice=16000, StockQuantity=350, Barcode="8934673000031", Description="Bánh quy Oreo nhân kem vani kinh điển",          ImageUrl=Img("e65100","Oreo") },
                new Product { ProductName="Snack Pringles Original (165g)",  CategoryId=catBanh, SupplierId=supNestle,   Price=65000,  CostPrice=50000, StockQuantity=200, Barcode="8934673000032", Description="Snack khoai tây Pringles vị nguyên bản",          ImageUrl=Img("f4511e","Pringles") },
                new Product { ProductName="Chocolate KitKat (41.5g)",        CategoryId=catBanh, SupplierId=supNestle,   Price=18000,  CostPrice=13000, StockQuantity=400, Barcode="8934673000033", Description="Chocolate KitKat giòn tan, thơm ngon",            ImageUrl=Img("bf360c","KitKat") },
                new Product { ProductName="Kẹo dẻo Haribo (250g)",           CategoryId=catBanh, SupplierId=supNestle,   Price=55000,  CostPrice=42000, StockQuantity=180, Barcode="8934673000034", Description="Kẹo dẻo Haribo nhiều hình dạng, màu sắc",        ImageUrl=Img("ff7043","Haribo") },
                new Product { ProductName="Bánh mì sandwich (300g)",         CategoryId=catBanh, SupplierId=supKinhDo,   Price=25000,  CostPrice=18000, StockQuantity=150, Barcode="8934673000035", Description="Bánh mì sandwich mềm, tiện lợi cho bữa sáng",    ImageUrl=Img("ff8a65","Sandwich") },
                new Product { ProductName="Bánh Kinh Đô hộp (4 cái)",        CategoryId=catBanh, SupplierId=supKinhDo,   Price=185000, CostPrice=140000,StockQuantity=100, Barcode="8934673000036", Description="Bánh Kinh Đô thập cẩm truyền thống",             ImageUrl=Img("d84315","Kinh+Đô") },
                new Product { ProductName="Snack Oishi tôm (40g)",           CategoryId=catBanh, SupplierId=supKinhDo,   Price=8000,   CostPrice=5500,  StockQuantity=500, Barcode="8934673000037", Description="Snack Oishi vị tôm giòn tan, thơm ngon",         ImageUrl=Img("ffab40","Oishi") },

                // ── MÌ & THỰC PHẨM KHÔ (nâu) ──
                new Product { ProductName="Mì Hảo Hảo tôm chua cay (75g)",  CategoryId=catMi,   SupplierId=supAcecook,  Price=5000,   CostPrice=3500,  StockQuantity=1000,Barcode="8934673000041", Description="Mì ăn liền Hảo Hảo vị tôm chua cay đặc trưng", ImageUrl=Img("795548","Hảo+Hảo") },
                new Product { ProductName="Mì Hảo Hảo thùng 30 gói",        CategoryId=catMi,   SupplierId=supAcecook,  Price=135000, CostPrice=100000,StockQuantity=200, Barcode="8934673000042", Description="Thùng 30 gói mì Hảo Hảo tôm chua cay",          ImageUrl=Img("6d4c41","Thùng+mì") },
                new Product { ProductName="Gạo ST25 túi 5kg",                CategoryId=catMi,   SupplierId=supMasan,    Price=145000, CostPrice=115000,StockQuantity=150, Barcode="8934673000043", Description="Gạo ST25 ngon nhất thế giới, hạt dài thơm",      ImageUrl=Img("a1887f","Gạo+ST25") },
                new Product { ProductName="Bún khô Bình Tây (500g)",         CategoryId=catMi,   SupplierId=supMasan,    Price=18000,  CostPrice=13000, StockQuantity=300, Barcode="8934673000044", Description="Bún khô sợi nhỏ, dai ngon, dễ chế biến",         ImageUrl=Img("8d6e63","Bún+khô") },
                new Product { ProductName="Đường Biên Hòa (1kg)",            CategoryId=catMi,   SupplierId=supMasan,    Price=22000,  CostPrice=16000, StockQuantity=400, Barcode="8934673000045", Description="Đường tinh luyện trắng sáng, độ ngọt cao",       ImageUrl=Img("bcaaa4","Đường") },
                new Product { ProductName="Phở khô Vifon (500g)",            CategoryId=catMi,   SupplierId=supAcecook,  Price=28000,  CostPrice=20000, StockQuantity=250, Barcode="8934673000046", Description="Phở khô Vifon sợi mềm, thơm ngon",               ImageUrl=Img("4e342e","Phở+khô") },
                new Product { ProductName="Miến dong Bắc Kạn (500g)",        CategoryId=catMi,   SupplierId=supMasan,    Price=35000,  CostPrice=26000, StockQuantity=200, Barcode="8934673000047", Description="Miến dong Bắc Kạn trong, dai, không nát",         ImageUrl=Img("5d4037","Miến+dong") },

                // ── ĐỒ UỐNG (tím) ──
                new Product { ProductName="Coca-Cola lon (330ml)",           CategoryId=catNuoc, SupplierId=supMasan,    Price=12000,  CostPrice=8500,  StockQuantity=500, Barcode="8934673000051", Description="Nước ngọt có gas Coca-Cola lon 330ml",           ImageUrl=Img("c62828","Coca-Cola") },
                new Product { ProductName="Nước suối Aquafina (500ml)",      CategoryId=catNuoc, SupplierId=supMasan,    Price=7000,   CostPrice=4500,  StockQuantity=600, Barcode="8934673000052", Description="Nước tinh khiết Aquafina đóng chai 500ml",       ImageUrl=Img("4fc3f7","Aquafina") },
                new Product { ProductName="Trà xanh 0 độ (500ml)",           CategoryId=catNuoc, SupplierId=supMasan,    Price=10000,  CostPrice=7000,  StockQuantity=450, Barcode="8934673000053", Description="Trà xanh 0 độ không đường, thanh mát",           ImageUrl=Img("26c6da","Trà+0+độ") },
                new Product { ProductName="Nước cam Tropicana (1L)",         CategoryId=catNuoc, SupplierId=supNestle,   Price=45000,  CostPrice=34000, StockQuantity=200, Barcode="8934673000054", Description="Nước cam ép nguyên chất Tropicana 1 lít",        ImageUrl=Img("ff6f00","Tropicana") },
                new Product { ProductName="Cà phê G7 3in1 (21 gói)",        CategoryId=catNuoc, SupplierId=supMasan,    Price=68000,  CostPrice=52000, StockQuantity=300, Barcode="8934673000055", Description="Cà phê hòa tan G7 3in1 đậm đà hương vị Việt",   ImageUrl=Img("4e342e","G7+3in1") },
                new Product { ProductName="Red Bull tăng lực (250ml)",       CategoryId=catNuoc, SupplierId=supNestle,   Price=12000,  CostPrice=8500,  StockQuantity=350, Barcode="8934673000056", Description="Nước tăng lực Red Bull tăng cường năng lượng",   ImageUrl=Img("f9a825","Red+Bull") },
                new Product { ProductName="Sữa đậu nành Fami (200ml x6)",   CategoryId=catNuoc, SupplierId=supVinamilk, Price=28000,  CostPrice=20000, StockQuantity=280, Barcode="8934673000057", Description="Sữa đậu nành Fami nguyên chất, lốc 6 hộp",      ImageUrl=Img("0288d1","Fami") },
                new Product { ProductName="Pepsi lon (330ml)",               CategoryId=catNuoc, SupplierId=supMasan,    Price=11000,  CostPrice=7500,  StockQuantity=480, Barcode="8934673000058", Description="Nước ngọt có gas Pepsi lon 330ml",               ImageUrl=Img("1a237e","Pepsi") },
                new Product { ProductName="Nước ép bưởi Vfresh (1L)",       CategoryId=catNuoc, SupplierId=supVinamilk, Price=38000,  CostPrice=28000, StockQuantity=180, Barcode="8934673000059", Description="Nước ép bưởi Vfresh nguyên chất, không đường",   ImageUrl=Img("f57f17","Vfresh+bưởi") },

                // ── GIA VỊ & DẦU ĂN (vàng) ──
                new Product { ProductName="Nước mắm Chin-su Phú Quốc (500ml)",CategoryId=catGiaVi,SupplierId=supMasan,  Price=38000,  CostPrice=28000, StockQuantity=300, Barcode="8934673000061", Description="Nước mắm Phú Quốc Chin-su độ đạm 40N",          ImageUrl=Img("f57f17","Chin-su") },
                new Product { ProductName="Dầu ăn Neptune (1L)",             CategoryId=catGiaVi,SupplierId=supMasan,    Price=48000,  CostPrice=36000, StockQuantity=250, Barcode="8934673000062", Description="Dầu ăn Neptune tinh luyện, tốt cho tim mạch",   ImageUrl=Img("fbc02d","Neptune") },
                new Product { ProductName="Tương ớt Chin-su (250g)",         CategoryId=catGiaVi,SupplierId=supMasan,    Price=18000,  CostPrice=13000, StockQuantity=400, Barcode="8934673000063", Description="Tương ớt Chin-su cay thơm đặc trưng",            ImageUrl=Img("e65100","Tương+ớt") },
                new Product { ProductName="Hạt nêm Knorr gà (400g)",         CategoryId=catGiaVi,SupplierId=supUnilever, Price=42000,  CostPrice=32000, StockQuantity=350, Barcode="8934673000064", Description="Hạt nêm Knorr từ thịt gà, tăng vị ngọt tự nhiên",ImageUrl=Img("f9a825","Knorr") },
                new Product { ProductName="Muối i-ốt Cánh Buồm (500g)",      CategoryId=catGiaVi,SupplierId=supMasan,    Price=8000,   CostPrice=5000,  StockQuantity=500, Barcode="8934673000065", Description="Muối i-ốt tinh sạch, bổ sung i-ốt cho cơ thể",  ImageUrl=Img("fff9c4","Muối+i-ốt") },
                new Product { ProductName="Nước tương Maggi (700ml)",         CategoryId=catGiaVi,SupplierId=supNestle,   Price=32000,  CostPrice=24000, StockQuantity=280, Barcode="8934673000066", Description="Nước tương Maggi đậm đà, thơm ngon",             ImageUrl=Img("e65100","Maggi") },

                // ── CHĂM SÓC CÁ NHÂN (hồng) ──
                new Product { ProductName="Dầu gội Clear Men (380ml)",       CategoryId=catChamSoc,SupplierId=supUnilever,Price=78000,  CostPrice=58000, StockQuantity=200, Barcode="8934673000071", Description="Dầu gội Clear Men sạch gàu, mát lạnh",           ImageUrl=Img("ad1457","Clear+Men") },
                new Product { ProductName="Sữa tắm Dove dưỡng ẩm (530ml)",  CategoryId=catChamSoc,SupplierId=supUnilever,Price=88000,  CostPrice=66000, StockQuantity=180, Barcode="8934673000072", Description="Sữa tắm Dove dưỡng ẩm 24h, hương thơm nhẹ nhàng",ImageUrl=Img("e91e63","Dove") },
                new Product { ProductName="Kem đánh răng Colgate (230g)",    CategoryId=catChamSoc,SupplierId=supUnilever,Price=38000,  CostPrice=28000, StockQuantity=300, Barcode="8934673000073", Description="Kem đánh răng Colgate bảo vệ toàn diện",         ImageUrl=Img("f06292","Colgate") },
                new Product { ProductName="Lăn khử mùi Rexona (50ml)",       CategoryId=catChamSoc,SupplierId=supUnilever,Price=42000,  CostPrice=32000, StockQuantity=220, Barcode="8934673000074", Description="Lăn khử mùi Rexona 48h bảo vệ hiệu quả",        ImageUrl=Img("f48fb1","Rexona") },
                new Product { ProductName="Dầu gội Sunsilk (650ml)",         CategoryId=catChamSoc,SupplierId=supUnilever,Price=68000,  CostPrice=52000, StockQuantity=160, Barcode="8934673000075", Description="Dầu gội Sunsilk mềm mượt, bóng khỏe",            ImageUrl=Img("c2185b","Sunsilk") },

                // ── HÓA PHẨM GIA DỤNG (xanh cyan) ──
                new Product { ProductName="Nước rửa chén Sunlight (750ml)",  CategoryId=catHoaPham,SupplierId=supUnilever,Price=28000,  CostPrice=20000, StockQuantity=350, Barcode="8934673000081", Description="Nước rửa chén Sunlight chanh tươi, sạch bóng",  ImageUrl=Img("00838f","Sunlight") },
                new Product { ProductName="Bột giặt Omo Matic (3kg)",        CategoryId=catHoaPham,SupplierId=supUnilever,Price=145000, CostPrice=110000,StockQuantity=150, Barcode="8934673000082", Description="Bột giặt Omo Matic cho máy giặt cửa trước/trên",ImageUrl=Img("006064","Omo+Matic") },
                new Product { ProductName="Nước lau sàn Sunlight (1L)",      CategoryId=catHoaPham,SupplierId=supUnilever,Price=32000,  CostPrice=24000, StockQuantity=200, Barcode="8934673000083", Description="Nước lau sàn Sunlight hương chanh, diệt khuẩn",  ImageUrl=Img("00acc1","Lau+sàn") },
                new Product { ProductName="Nước xả vải Comfort (1.6L)",      CategoryId=catHoaPham,SupplierId=supUnilever,Price=68000,  CostPrice=52000, StockQuantity=180, Barcode="8934673000084", Description="Nước xả vải Comfort hương hoa, mềm mại",         ImageUrl=Img("4dd0e1","Comfort") },
                new Product { ProductName="Nước tẩy Javel Vim (1L)",         CategoryId=catHoaPham,SupplierId=supUnilever,Price=22000,  CostPrice=16000, StockQuantity=250, Barcode="8934673000085", Description="Nước tẩy Javel Vim diệt khuẩn 99.9%",            ImageUrl=Img("00bcd4","Javel+Vim") },

                // ── ĐỒ DÙNG NHÀ BẾP (xám) ──
                new Product { ProductName="Màng bọc thực phẩm Glad (30m)",   CategoryId=catBepNuoc,SupplierId=supNestle,  Price=35000,  CostPrice=26000, StockQuantity=200, Barcode="8934673000091", Description="Màng bọc thực phẩm Glad bám dính tốt",          ImageUrl=Img("546e7a","Màng+bọc") },
                new Product { ProductName="Giấy bạc nướng (10m)",            CategoryId=catBepNuoc,SupplierId=supNestle,  Price=28000,  CostPrice=20000, StockQuantity=180, Barcode="8934673000092", Description="Giấy bạc nhôm dùng nướng, hấp thực phẩm",       ImageUrl=Img("78909c","Giấy+bạc") },
                new Product { ProductName="Hộp Lock&Lock 1L",                CategoryId=catBepNuoc,SupplierId=supNestle,  Price=85000,  CostPrice=65000, StockQuantity=120, Barcode="8934673000093", Description="Hộp nhựa Lock&Lock kín khí, an toàn thực phẩm", ImageUrl=Img("90a4ae","Lock+Lock") },
                new Product { ProductName="Túi zip đựng thực phẩm (50 cái)",CategoryId=catBepNuoc,SupplierId=supNestle,  Price=18000,  CostPrice=12000, StockQuantity=300, Barcode="8934673000094", Description="Túi zip trong suốt, đựng thực phẩm tiện lợi",    ImageUrl=Img("b0bec5","Túi+zip") },

                // ── ĐÔNG LẠNH & CHẾ BIẾN (tím đậm) ──
                new Product { ProductName="Xúc xích Đức Việt (500g)",        CategoryId=catDongLanh,SupplierId=supMasan,  Price=68000,  CostPrice=52000, StockQuantity=150, Barcode="8934673000101", Description="Xúc xích Đức Việt thơm ngon, tiện lợi",          ImageUrl=Img("6a1b9a","Xúc+xích") },
                new Product { ProductName="Chả giò rế Vissan (500g)",        CategoryId=catDongLanh,SupplierId=supMasan,  Price=75000,  CostPrice=58000, StockQuantity=120, Barcode="8934673000102", Description="Chả giò rế Vissan giòn rụm, nhân thịt đậm đà",  ImageUrl=Img("7b1fa2","Chả+giò") },
                new Product { ProductName="Há cảo đông lạnh (300g)",         CategoryId=catDongLanh,SupplierId=supMasan,  Price=55000,  CostPrice=42000, StockQuantity=100, Barcode="8934673000103", Description="Há cảo nhân tôm thịt đông lạnh, tiện lợi",       ImageUrl=Img("8e24aa","Há+cảo") },
                new Product { ProductName="Cá viên chiên Vissan (300g)",     CategoryId=catDongLanh,SupplierId=supMasan,  Price=42000,  CostPrice=32000, StockQuantity=130, Barcode="8934673000104", Description="Cá viên chiên Vissan giòn ngon, ăn liền",         ImageUrl=Img("ab47ba","Cá+viên") },

                // ── BIA & RƯỢU (vàng đậm) ──
                new Product { ProductName="Bia Tiger lon (330ml)",           CategoryId=catBia,  SupplierId=supMasan,    Price=15000,  CostPrice=11000, StockQuantity=500, Barcode="8934673000111", Description="Bia Tiger lon 330ml, vị đắng nhẹ đặc trưng",    ImageUrl=Img("f57f17","Tiger") },
                new Product { ProductName="Bia Heineken chai (330ml)",       CategoryId=catBia,  SupplierId=supNestle,   Price=18000,  CostPrice=13500, StockQuantity=400, Barcode="8934673000112", Description="Bia Heineken chai 330ml, hương vị Hà Lan",       ImageUrl=Img("2e7d32","Heineken") },
                new Product { ProductName="Bia 333 lon (330ml)",             CategoryId=catBia,  SupplierId=supMasan,    Price=12000,  CostPrice=8500,  StockQuantity=600, Barcode="8934673000113", Description="Bia 333 lon 330ml, thương hiệu Việt Nam",        ImageUrl=Img("e65100","Bia+333") },
                new Product { ProductName="Rượu vang Đà Lạt đỏ (750ml)",    CategoryId=catBia,  SupplierId=supMasan,    Price=95000,  CostPrice=72000, StockQuantity=80,  Barcode="8934673000114", Description="Rượu vang đỏ Đà Lạt, vị chua ngọt nhẹ",         ImageUrl=Img("880e4f","Vang+Đà+Lạt") },
                new Product { ProductName="Bia Sài Gòn Đỏ lon (330ml)",     CategoryId=catBia,  SupplierId=supMasan,    Price=13000,  CostPrice=9000,  StockQuantity=550, Barcode="8934673000115", Description="Bia Sài Gòn Đỏ lon 330ml, vị nhẹ dễ uống",      ImageUrl=Img("b71c1c","SG+Đỏ") },
            };

            db.Products.AddRange(p);
            db.SaveChanges();
        }

        private static void SeedDiscounts(SupermarketContext db)
        {
            if (db.Discounts.Any()) return;
            var now = DateTime.Now;
            var d1 = new Discount { DiscountName = "Khuyến mãi tháng 3 – Giảm 15%",    DiscountPercent = 15, StartDate = now.AddDays(-5),  EndDate = now.AddDays(25) };
            var d2 = new Discount { DiscountName = "Flash Sale cuối tuần – Giảm 20%",   DiscountPercent = 20, StartDate = now.AddDays(-1),  EndDate = now.AddDays(2) };
            var d3 = new Discount { DiscountName = "Ưu đãi thành viên – Giảm 10%",      DiscountPercent = 10, StartDate = now.AddDays(-10), EndDate = now.AddDays(50) };
            db.Discounts.AddRange(d1, d2, d3);
            db.SaveChanges();

            // Áp dụng cho một số sản phẩm (dùng ProductName để tránh lệch ID)
            void ApplyDiscount(string productName, int discountId)
            {
                var prod = db.Products.FirstOrDefault(p => p.ProductName.Contains(productName));
                if (prod != null && !db.ProductDiscounts.Any(pd => pd.ProductId == prod.ProductId && pd.DiscountId == discountId))
                    db.ProductDiscounts.Add(new ProductDiscount { ProductId = prod.ProductId, DiscountId = discountId });
            }

            // 15% off
            foreach (var name in new[] { "Cà chua", "Cải thảo", "Dưa hấu", "Sữa tươi Vinamilk", "Sữa tươi TH", "Oreo", "Coca-Cola" })
                ApplyDiscount(name, d1.DiscountId);
            // 20% off
            foreach (var name in new[] { "Thịt ba chỉ", "Tôm sú", "Mì Hảo Hảo tôm", "Aquafina", "Nước mắm" })
                ApplyDiscount(name, d2.DiscountId);
            // 10% off
            foreach (var name in new[] { "Sữa chua", "Phô mai", "Pringles", "Trà xanh", "Dầu gội Clear", "Nước rửa chén" })
                ApplyDiscount(name, d3.DiscountId);

            db.SaveChanges();
        }

        private static void SeedCustomers(SupermarketContext db)
        {
            if (db.Customers.Any()) return;
            db.Customers.AddRange(
                new Customer { Username = "khachhang1", PasswordHash = PasswordHelper.Hash("Kh@123456"), CustomerName = "Nguyễn Thị Hương", Phone = "0912345678", Email = "huong@gmail.com",    Address = "12 Lê Lợi, Q.1, TP.HCM" },
                new Customer { Username = "khachhang2", PasswordHash = PasswordHelper.Hash("Kh@123456"), CustomerName = "Trần Văn Minh",    Phone = "0923456789", Email = "minh@gmail.com",     Address = "45 Nguyễn Huệ, Q.1, TP.HCM" },
                new Customer { Username = "khachhang3", PasswordHash = PasswordHelper.Hash("Kh@123456"), CustomerName = "Lê Thị Lan",       Phone = "0934567890", Email = "lan@gmail.com",      Address = "78 Hai Bà Trưng, Q.3, TP.HCM" },
                new Customer { Username = "demo",       PasswordHash = PasswordHelper.Hash("Demo@123"),  CustomerName = "Khách Demo",        Phone = "0900000000", Email = "demo@sieuthizzz.vn", Address = "123 Đường ABC, Q.1, TP.HCM" }
            );
            db.SaveChanges();
        }
    }
}
