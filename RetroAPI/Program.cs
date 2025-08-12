using Autofac;
using Autofac.Extensions.DependencyInjection;
using Business.Abstract;
using Business.Concrete;
using Business.DependencyResolvers.Autofac;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFrameWork;

namespace RetroAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Servisleri ekleyin
            builder.Services.AddControllers();

            // Swagger/OpenAPI'yi yapýlandýrýn
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Autofac servis saðlayýcý fabrikasýný kullanýn ve AutofacContainer yapýlandýrmasýný ekleyin
            builder.Host.UseServiceProviderFactory(services => new AutofacServiceProviderFactory())
                        .ConfigureContainer<ContainerBuilder>(containerBuilder =>
                        {
                            containerBuilder.RegisterModule(new AutofacBusinessModule());
                        });

            // CORS politikasýný yapýlandýrýn
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowLocalhost", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")  // Geliþtirme ortamýndaki Angular/Frontend URL
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // CORS politikasýný kullanýn
            app.UseCors("AllowLocalhost");

            // HTTP istek iþleme boru hattýný yapýlandýrýn
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
