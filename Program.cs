// 1. Các câu lệnh using phải đưa lên ĐẦU FILE
using Microsoft.EntityFrameworkCore;
using _2526_2321050103_BaiThi.Data; // Nếu dòng này vẫn đỏ, hãy xem lưu ý phía dưới của anh

var builder = WebApplication.CreateBuilder(args);

// 2. Thêm các dịch vụ vào Container (Chỉ khai báo 1 lần)
builder.Services.AddControllersWithViews();

// 3. Cấu hình kết nối SQL Server CSDL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// 4. Cấu hình Pipeline xử lý HTTP (Bộ khung mặc định của .NET)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();