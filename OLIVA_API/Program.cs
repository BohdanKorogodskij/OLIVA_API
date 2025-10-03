using Microsoft.AspNetCore.Authentication;
using Microsoft.VisualBasic;
using OLIVA_API.Services.Abstract;
using OLIVA_API.Services.Concrete;

namespace OLIVA_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddTransient<ITovarService, TovarService>();
            builder.Services.AddTransient<IDownloadTovar, DownloadTovar>();
            builder.Services.AddTransient<IDBUpdate, DBUpdate>();
            builder.Services.AddTransient<IAuthentication, AuthorizeService>();
            builder.Services.AddTransient<IDownloadFronMoySklad, DownloadFronMoySklad>();
            builder.Services.AddTransient<ICleanTovarTable, CleanTovarTable>();
            builder.Services.AddTransient<IRESEEDIdent, RESEEDIdent>();
            builder.Services.AddTransient<ISaveImgFromMoySklad, SaveImgFromMoySklad>();
            builder.Services.AddTransient<ISpecifyImagesForTovarIntoDB, SpecifyImagesForTovarIntoDB>();
            

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder
                        .AllowAnyMethod()
                        .AllowCredentials()
                        .SetIsOriginAllowed((host) => true)
                        .AllowAnyHeader());
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseStaticFiles();


            app.UseAuthorization();

            app.UseCors("CorsPolicy");

            app.MapControllers();

            app.Run();
        }
    }
}
