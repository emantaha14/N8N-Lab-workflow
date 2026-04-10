using GEN_AI_LAB5.Services;

namespace GEN_AI_LAB5
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var n8nApiSection = builder.Configuration.GetSection("N8nApi");
            var baseUrl = n8nApiSection["BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new InvalidOperationException("N8nApi:BaseUrl is missing from configuration.");
            }

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpClient("N8nApi", client =>
            {
                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            });
            builder.Services.AddScoped<IAIService, AIService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=AI}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
