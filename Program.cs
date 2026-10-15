using Npgsql;
using Microsoft.EntityFrameworkCore;
using crews_backend.Data;

// --- WebApplicationBuilder Initialization -- 
var builder = WebApplication.CreateBuilder(args);

// --- PostgreSQL Data Source & Connection Pool Configuration ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.EnableDynamicJson(); 
var dataSource = dataSourceBuilder.Build();

//--- Dependency Injection/Service Registration --- 

//Registers AppDbContext using Npgsql provider
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(dataSource));

//Registers Controllers and configures System.Text.Json to serialize enums as strings
builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

//Registers OpenAPI services for API documentation
builder.Services.AddOpenApi();

//Registers CORS policy for frontend dev servers
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedFrontend",
        policy => policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
                        .AllowAnyMethod()
                        .AllowAnyHeader()
    );
});

//Registers HTTP Response Compression 
builder.Services.AddResponseCompression(options =>options.EnableForHttps = true);

// --- Build WebApplication & Initialize DI Container  ---
var app = builder.Build();

// --- HTTP Request Pipeline (Middlewares) ---

//Expose OpenAPI document in Development enivronment only
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseHttpsRedirection();
app.UseCors("AllowedFrontend");
app.UseResponseCompression();
app.UseAuthorization();
app.MapControllers();
app.Run();
