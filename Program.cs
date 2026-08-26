using Npgsql;
using Microsoft.EntityFrameworkCore;
using crews_backend.Data;


var builder = WebApplication.CreateBuilder(args);

// DbContext with Postgres
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.EnableDynamicJson(); 
var dataSource = dataSourceBuilder.Build();


builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseNpgsql(dataSource));


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedFrontend",
        policy => policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
                        .AllowAnyMethod()
                        .AllowAnyHeader()
    );
});

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;

});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowedFrontend");

app.UseAuthorization();
app.UseResponseCompression();
app.MapControllers();

app.Run();
