using Server.Application.Interfaces;
using Server.Application.Services;
using Server.Infrastructure.DBContexts;
using Server.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Server.Domain.Interfaces;

namespace CrossCutting;

public static class DependencyInjection
{
  public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<PgSQLContext>(options => options.UseNpgsql(configuration.GetConnectionString("PgSQL")));
    
    services.AddScoped<IHotelService, HotelService>();
    services.AddScoped<IHotelRepository, HotelRepository>();
    
    return services;
  }
}
