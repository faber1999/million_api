using Million.Api.Infrastructure.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add custom services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddValidation();
builder.Services.AddSecurity();
builder.Services.AddAppSettingsConfigurations(builder.Configuration);


builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();


builder.Services.AddCors(policy => policy.AddDefaultPolicy(builder =>

    builder
    .WithOrigins("https://million-app.fabergrajales.com", "http://localhost:3000")
    .SetIsOriginAllowed(_ => true)
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors();

// Enable static files serving
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

// Map specific route for test results
app.MapGet("/test-results", () => Results.Redirect("/test-results/index.html"));

app.Run();
