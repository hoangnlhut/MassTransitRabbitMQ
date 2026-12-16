
using MassRabit.Consumer.API.DependencyInjection.Extensions;
using Serilog;

namespace MassRabit.Consumer.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // configure serilog
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger();

            builder.Logging.ClearProviders().AddSerilog();
            builder.Host.UseSerilog();

            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //Add MediaR
            builder.Services.AddConfigureMediatR();

            //Add MassTransit RabbitMQ configuration
            builder.Services.AddConfigMasstransitRabbitMQ(builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                // Serves the interactive Swagger UI at /swagger
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            try
            {
                await app.RunAsync();
                Log.Information("Stop Cleanly");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "An unhanded exception occurred during bootstrapping");
                await app.StopAsync();
            }
            finally
            {
                Log.CloseAndFlush();
                await app.DisposeAsync();
            }
        }
    }
}
