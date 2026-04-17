using ForexApi.Data;
using ForexApi.Interfaces;
using ForexApi.Services;
using Microsoft.EntityFrameworkCore;

namespace ForexApi.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Configuração do Banco de Dados
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            // Configuração do HttpClient e do Serviço de Forex
            services.AddHttpClient<ForexService>();


            services.AddScoped<IMessageQueueService, MockMessageQueueService>();

            return services;
        }
    }
}
