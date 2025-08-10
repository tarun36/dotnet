using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group5ECommerceApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedCategoriesAndProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Link", "MenuTitle" },
                values: new object[] { "products", "Shop" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "MenuTitle",
                value: "Shop");

            // Insert Categories
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Mobile Phones", "Latest smartphones and mobile devices" },
                    { 2, "Computer Accessories", "Essential computer peripherals and accessories" },
                    { 3, "Audio Equipment", "High-quality audio devices and headphones" }
                });

            // Insert Products using images from wwwroot/images/products folder
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Title", "CategoryId", "Description", "FullDesc", "Price", "Discount", "ImageName", "IsFeatured", "Qty" },
                values: new object[,]
                {
                    { 1, "Google Pixel 6 Pro 5G 128GB - Sorta Sunny", 1, "Premium Google smartphone with advanced camera features", "The Google Pixel 6 Pro features a 6.7-inch LTPO OLED display, Google Tensor processor, and an exceptional camera system with 50MP main sensor. Available in the beautiful Sorta Sunny color.", 899.99m, 0.00m, "/images/products/Google Pixel 6 Pro 5G 128GB Phone - Sorta Sunny - 1.jpg", true, 25 },
                    { 2, "Google Pixel 6 Pro 5G 128GB - Stormy Grey", 1, "Premium Google smartphone in elegant grey", "The Google Pixel 6 Pro in Stormy Grey offers the same premium features with a sophisticated color option. Features include 5G connectivity, wireless charging, and Google's latest AI capabilities.", 899.99m, 0.00m, "/images/products/Google Pixel 6 Pro 5G 128GB Phone - Stormy Grey -1.jpg", true, 20 },
                    { 3, "iPhone 14 5G 128GB - Blue", 1, "Apple's latest iPhone with stunning blue finish", "The iPhone 14 features the A15 Bionic chip, advanced dual-camera system, and all-day battery life. The beautiful blue finish makes it stand out from the crowd.", 799.99m, 0.00m, "/images/products/iPhone 14 5G 128GB Mobile Phone - Blue - 1.jpg", true, 30 },
                    { 4, "iPhone 14 5G 128GB - Midnight", 1, "Classic iPhone 14 in elegant midnight black", "The iPhone 14 in Midnight offers a timeless design with the same powerful A15 Bionic chip and exceptional camera system. Perfect for those who prefer classic elegance.", 799.99m, 0.00m, "/images/products/iPhone 14 5G 128GB Mobile Phone - Midnight - 1.jpg", true, 35 },
                    { 5, "iPhone 14 5G 128GB - Purple", 1, "Unique iPhone 14 in beautiful purple", "Stand out with the iPhone 14 in this unique purple color. Features the same powerful performance and camera capabilities with a distinctive style.", 799.99m, 0.00m, "/images/products/iPhone 14 5G 128GB Mobile Phone - Purple - 1.jpg", true, 28 },
                    { 6, "Samsung Galaxy S22+ 5G 128GB - Midnight", 1, "Premium Samsung flagship in midnight black", "The Samsung Galaxy S22+ features a 6.6-inch Dynamic AMOLED display, Snapdragon 8 Gen 1 processor, and versatile camera system. The midnight black finish adds sophistication.", 999.99m, 0.00m, "/images/products/Samsung Galaxy S22+ 5G 128GB Mobile Phone - Midnight -1.jpg", true, 22 },
                    { 7, "Samsung Galaxy S22+ 5G 128GB - Pink Gold", 1, "Elegant Samsung flagship in pink gold", "The Samsung Galaxy S22+ in Pink Gold offers the same premium features with a beautiful, elegant finish. Perfect for those who want both performance and style.", 999.99m, 0.00m, "/images/products/Samsung Galaxy S22+ 5G 128GB Mobile Phone - Pink Gold -1.jpg", true, 18 },
                    { 8, "Wireless Gaming Mouse - Black", 2, "High-precision wireless gaming mouse", "Professional gaming mouse with high DPI sensor, programmable buttons, and ergonomic design. Perfect for competitive gaming and productivity.", 79.99m, 15.00m, "/images/products/mouse1.jpg", true, 50 },
                    { 9, "Ergonomic Wireless Mouse - Silver", 2, "Comfortable wireless mouse for daily use", "Ergonomic wireless mouse designed for comfort during long work sessions. Features smooth tracking and long battery life.", 49.99m, 0.00m, "/images/products/mouse2.jpg", false, 75 },
                    { 10, "Compact Travel Mouse - White", 2, "Portable mouse for travel and mobile use", "Compact and lightweight wireless mouse perfect for travel. Fits easily in laptop bags and provides reliable performance on the go.", 29.99m, 0.00m, "/images/products/mouse3.jpg", false, 100 },
                    { 11, "Gaming Mouse - RGB", 2, "RGB gaming mouse with customizable lighting", "Gaming mouse with customizable RGB lighting, high-precision sensor, and comfortable grip. Ideal for both gaming and work.", 89.99m, 20.00m, "/images/products/mouse4.jpg", true, 40 },
                    { 12, "Wireless Gaming Headset - Black", 3, "Premium wireless gaming headset", "High-quality wireless gaming headset with noise cancellation, surround sound, and long battery life. Perfect for immersive gaming experiences.", 129.99m, 0.00m, "/images/products/headset1.jpg", true, 30 },
                    { 13, "Bluetooth Headset - Silver", 3, "Comfortable Bluetooth headset for calls", "Lightweight Bluetooth headset with noise-canceling microphone and comfortable ear cushions. Great for work calls and music.", 79.99m, 10.00m, "/images/products/headset2.jpg", false, 60 },
                    { 14, "Gaming Headset - Red", 3, "Professional gaming headset with microphone", "Professional gaming headset featuring high-fidelity audio, detachable microphone, and comfortable over-ear design. Perfect for competitive gaming.", 99.99m, 25.00m, "/images/products/headset3.jpg", true, 45 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove Products
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 });

            // Remove Categories
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2, 3 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Link", "MenuTitle" },
                values: new object[] { "shop.html", "Shop(old html)" });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "MenuTitle",
                value: "Shop(To Do)");
        }
    }
}
