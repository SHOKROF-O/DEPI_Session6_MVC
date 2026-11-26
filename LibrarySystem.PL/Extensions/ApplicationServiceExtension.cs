using LibrarySystem.BLL.Implementations;
using LibrarySystem.BLL.Services;
using System.Reflection;

namespace LibrarySystem.PL.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllersWithViews();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IBookService, BookService>();

            // takes all the Profile classes in this project
            services.AddAutoMapper(config =>
                config.AddMaps(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}
