using Microsoft.EntityFrameworkCore;
using hadiSor.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. API ve Veritabanı Servisleri
builder.Services.AddControllers();
builder.Services.AddDbContext<HadiSorContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Swagger Yapılandırması (En sade haliyle, isim çakışması yapmaz)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Karmaşık ayarları sildik, hata bitti!

var app = builder.Build();

// 3. Swagger ve Orta Katman
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

app.Run();