
using basics.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// DbContext kaydı
builder.Services.AddDbContext<CourseContext>(options =>//CourseContext sınıfı için DbContext kaydı yapıldı, şimdilik hata veriyor cünkü o modeli oluşturmadık dbcontext olarak.
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();



var app = builder.Build();//uygulama nesnesi oluşturuldu

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");// Varsayılan yönlendirme ayarlandı

app.Run();// Uygulama çalıştırılıyor
