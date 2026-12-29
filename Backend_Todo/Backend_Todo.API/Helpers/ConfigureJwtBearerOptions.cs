using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Exceptions;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain;
using Backend_Todo.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Backend_Todo.API.Helpers
{
    public class ConfigureJwtBearerOptions : IPostConfigureOptions<JwtBearerOptions>
    {
        private readonly IOptions<ApplicationSetting> _applicationSetting;

        public ConfigureJwtBearerOptions(IOptions<ApplicationSetting> applicationSetting)
        {
            _applicationSetting = applicationSetting ?? throw new System.ArgumentNullException(nameof(applicationSetting));
        }

        public void PostConfigure(String name, JwtBearerOptions options)
        {
            var applicationSetting = _applicationSetting.Value;
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(applicationSetting.AuthenticationTokenSecret)),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = ValidateTokenVersionAsync, 

                OnChallenge = context =>throw new  InternalServerException(ErrorMessages.BearerAuthenticationFailed.ToString(), ErrorMessages.BearerAuthenticationFailed.GetEnumDescription().ToString()),

           

                OnForbidden = context =>throw new InternalServerException( ErrorMessages.BearerAuthenticationFailed.ToString(), ErrorMessages.BearerAuthenticationFailed.GetEnumDescription().ToString()),
                
            };
        }

        private static async Task ValidateTokenVersionAsync(TokenValidatedContext context)
        {
            var userIdValue = context.Principal?.FindFirst("userId")?.Value;
            var versionValue = context.Principal?.FindFirst("tokenVersion")?.Value;
            if (!long.TryParse(userIdValue, out var userId) || !long.TryParse(versionValue, out var tokenVersion))
            {
                context.Fail("Invalid token.");
                return;
            }
            var userRepository = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
            long? currentVersion = await userRepository.GetTokenVersionAsync(userId);

            if (currentVersion != tokenVersion)
            {
                context.Fail("Token is no longer valid.");
            }
        }
    }
}
