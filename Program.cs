using Microsoft.EntityFrameworkCore;
using IletisimProjesi.Data;

var builder = WebApplication.CreateBuilder(args);
// builder.Services.AddControllersWithViews() satırının üstüne ekle:
builder.Services.AddWebEncoders(options => {
    options.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All);
});
// SQLite Bağlantısı
builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlite("Data Source=iletisim.db"));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Veritabanını otomatik oluşturma (Migration ile uğraşmamak için en sağlam yol)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<UygulamaDbContext>();
    dbContext.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();