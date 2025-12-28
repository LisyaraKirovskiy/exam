using exam.Data;
using exam.Services;

namespace exam
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<ITaskService, TaskService>();
            
            var app = builder.Build();
            app.MapControllerRoute("pattern", "{controller=Home}/{action=Index}");
            app.UseStaticFiles();

            app.Run();
        }
    }
}
