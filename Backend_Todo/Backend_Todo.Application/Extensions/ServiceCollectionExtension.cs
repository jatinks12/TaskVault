using Microsoft.Extensions.DependencyInjection;
using Backend_Todo.Persistence;
using Backend_Todo.Postgress;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Extensions
{
    public static class ServiceCollectionExtension
    {
        public  static IServiceCollection AddInternalServices (this IServiceCollection services)
        {
            RegisterDBServices(services);
            RegisterAutoMapperService(services); 
            return services; 
        }

        private static void RegisterAutoMapperService(IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());
        }

        private static void RegisterDBServices(IServiceCollection services)
        {
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ITodoRepository, TodoRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
        }
    }
}
