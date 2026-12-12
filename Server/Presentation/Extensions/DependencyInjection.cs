using Application.Interfaces;
using Application.Services;
using Infrastructure.DBContexts;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Domain.Interfaces;

namespace Presentation.Extensions;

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
