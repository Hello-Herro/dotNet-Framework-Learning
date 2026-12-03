using Microsoft.EntityFrameworkCore;
using TokoSaya.Data;
using TokoSaya.Interfaces;
using TokoSaya.Services;

// ============================================================
// CREATE BUILDER
// ============================================================
// Membuat builder yang digunakan untuk menyiapkan dan mengkonfigurasi aplikasi ASP.NET Core.
// ============================================================
var builder = WebApplication.CreateBuilder(args); // var builder adalah default variabel dengan tipe data var yang dibuat secara otomatis, beserta method bawaan yaitu "WebApplication.CreateBuilder(args);"

// args adalah parameter command-line yang diterima oleh aplikasi.
// CreateBuilder() artinya membuat sebuah builder, yaitu object yang akan kita gunakan untuk menyiapkan dan mengatur aplikasi sebelum aplikasi dibuat dan dijalankan.

// ============================================================
// SERVICE REGISTRATION
// ============================================================
// Mendaftarkan ProductService ke DI Container ASP.NET Core.
//
// Artinya:
// "ASP.NET Core, ProductService adalah service yang dapat
// digunakan oleh aplikasi."
//
// ===== Depedency Injection (DI) Container =====
// berfungsi untuk Registration / Mendaftarkan Interface / Service dan jika di minta, DI akan memberikan Object nya
// Registration untuk Interface & Service Product
builder.Services.AddScoped<IProductService, ProductService>(); // Artinya Kalau ada yang meminta IProductService → berikan ProductService

// builder.Services.AddScoped<IProductService, FakeProductService>();  // Artinya Kalau ada yang meminta IProductService → berikan FakeProductService

// Registration Interface & Service Notification
/*
    Bacanya: Ketika ada bagian aplikasi meminta INotificationService, DI Container menyediakan EmailNotificationService.
    Sedangkan AddScoped menentukan lifetime service: satu instance untuk setiap scope, yang pada request HTTP ASP.NET Core biasanya berarti satu instance per request.
*/
// Registration pertama: Email
builder.Services.AddScoped<INotificationService, EmailNotificationService>();

// Registration kedua: SMS
builder.Services.AddScoped<INotificationService, SmsNotificationService>();

// Registration ketiga: Push
builder.Services.AddScoped<INotificationService, PushNotificationService>();

// Registrasi factory yang memilih implementation.
builder.Services.AddScoped<INotificationServiceFactory, NotificationServiceFactory>();

// Registration untuk Service Product
// builder.Services.AddScoped<ProductService>();
// builder.Services.AddTransient<ProductService>();
// builder.Services.AddSingleton<ProductService>();

// Registration untuk ProductCheckerService
builder.Services.AddScoped<ProductCheckerService>();

// Registration untuk MessageService
builder.Services.AddScoped<MessageService>();
/*
    Artinya: Ketika ada bagian aplikasi yang meminta MessageService, DI Container akan menyediakan object MessageService.
    Lifetime service ditentukan oleh AddScoped: satu instance untuk setiap scope, yang pada request HTTP ASP.NET Core biasanya berarti satu instance per request.
*/

// builder.Services.AddScoped<IProductService, MockProductService>();
// ============================================================
// RAZOR PAGES REGISTRATION
// ============================================================
// Mendaftarkan kebutuhan Razor Pages.
// ============================================================
builder.Services.AddRazorPages(); // AddRazorPages() digunakan untuk mendaftarkan/mengaktifkan kebutuhan Razor Pages pada aplikasi.

// Mendaftarkan TokoSayaDbContext agar bisa digunakan melalui Dependency Injection.
// UseSqlServer menentukan bahwa database yang digunakan adalah SQL Server.
builder.Services.AddDbContext<TokoSayaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

/*
appsettings.json    =>  Menyimpan connection string SQL Server

Dibaca melalui builder.Configuration

Program.cs  =>  Mendaftarkan DbContext dan konfigurasi SQL Server

Menggunakan konfigurasi koneksi

TokoSayaDbContext.cs    =>  Mengelola akses Entity melalui EF Core

SQL Server  =>  Database TokoSayaDb
*/

// ============================================================
// BUILD APPLICATION
// ============================================================
// Membentuk aplikasi berdasarkan konfigurasi
// yang sudah kita siapkan melalui builder.
// ============================================================
var app = builder.Build(); // Artinya: Setelah konfigurasi yang diperlukan disiapkan melalui builder, sekarang buat/bentuk aplikasi app berdasarkan konfigurasi tersebut.

// ============================================================
// DEVELOPMENT / PRODUCTION CONFIGURATION
// ============================================================
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // Menangani error ketika aplikasi berjalan
    // pada environment selain Development.
    app.UseExceptionHandler("/Error");

    // Mengaktifkan HTTP Strict Transport Security.
    app.UseHsts();
}

// ============================================================
// MIDDLEWARE
// ============================================================
// Bagian ini mengatur bagaimana HTTP request diproses
// oleh aplikasi.
//
// Kita akan membahas middleware secara khusus nanti.
// Untuk sekarang jangan dipelajari semuanya.
// ============================================================

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ============================================================
// RAZOR PAGES
// ============================================================
// Memberitahu aplikasi bahwa Razor Pages digunakan
// untuk menangani request halaman.
// ============================================================
app.MapRazorPages();

app.Run(); // Artinya: memerintahkan aplikasi untuk mulai berjalan dan menerima HTTP request.
