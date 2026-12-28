using Backend_Todo.API.Middlewares;
using Backend_Todo.Application;
using Backend_Todo.Application.Extensions;
using Backend_Todo.Application.Helpers;
using Backend_Todo.Application.Interfaces;
using Backend_Todo.Application.Services;
using Backend_Todo.Domain;
using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Backend_Todo.API.Helpers
{
    public class ServiceManager
    {
        /// <summary>
        /// Load application configuration from json file.(appsetting info is added to services by a intermediate class) 
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void LoadConfigurationSettings(IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions();
            services.Configure<ApplicationSetting>(configuration.GetSection("ApplicationSettings"));
            services.Configure<ConnectionSetting>(configuration.GetSection("ConnectionStrings"));
        }
        /// <summary>
        /// This will register service for creating API documentaion.(So Swager configuration is done here). 
        /// </summary>
        /// <param name="services"></param>
        public static void RegisterDocumentService(IServiceCollection services)
        {
            services.AddSwaggerGen(s =>
            {
                s.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Todo APP",
                    Version = "v1"
                });

                s.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                s.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
                {
                    {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id ="Bearer"
                        }
                    }, new List<string>()
                    }
                });

            });


        }

        /// <summary>
        /// This will register custom services. 
        /// </summary>
        /// <param name="services"></param>

        public static void RegisterCustomService(IServiceCollection services)
        {
            services.AddInternalServices();/// Note - this is a static function in static class with "this" in first parameter so we can call it using services. 
            services.AddTransient<IUserManagerService, UserManagerService>();
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehavior<,>));
        }

        /// <summary>
        /// This will register notification service. (MediatR added to services. Helps in communication between the controller , query and handler)
        /// </summary>
        /// <param name="services"></param>
        public static void RegisterNotificationService(IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly((typeof(InitializeApplication).Assembly)));
        }


        public static void RegisterAuthenticationService(IServiceCollection services)
        {
            //NOTE : MAKE SURE THAT ORDER IS NOT CHANGED AS ONE IS RELATED TO ANOTHER
            services.AddSingleton<IPostConfigureOptions<JwtBearerOptions>, ConfigureJwtBearerOptions>();
            services.AddAuthentication(x =>
                {
                    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer();
        }



        public static void RegisterCustomMidleware(IApplicationBuilder app)
        {
            app.UseMiddleware(typeof(ErrorHandling));
        }
    }
}
