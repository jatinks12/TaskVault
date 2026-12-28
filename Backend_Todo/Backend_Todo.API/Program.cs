
using Backend_Todo.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("Open", builder => builder.SetIsOriginAllowed(_ => true)
                                               .AllowAnyHeader().AllowAnyMethod().AllowCredentials());
});
builder.Services.AddMvc(options =>
{
    var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
ServiceManager.LoadConfigurationSettings(builder.Services, builder.Configuration);
ServiceManager.RegisterDocumentService(builder.Services);
ServiceManager.RegisterCustomService(builder.Services);
ServiceManager.RegisterNotificationService(builder.Services);
ServiceManager.RegisterAuthenticationService(builder.Services);
builder.WebHost.UseUrls("http://*:80");
var app = builder.Build();

// Add development-only middleware
if (app.Environment.IsDevelopment())
{
  
}
ServiceManager.RegisterCustomMidleware(app);
app.UseCors("Open");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Map controller endpoints - THIS IS REQUIRED!
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI(s =>
{
    s.SwaggerEndpoint("/swagger/v1/swagger.json", "Obayashi API v1");
    s.RoutePrefix = string.Empty; // Swagger UI at root
});

app.Run();
    