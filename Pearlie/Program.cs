using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.StaticFiles;
using Pearlie.Interfaces;
using Pearlie.Services;
using Pearlie.Data;
using Pearlie.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Register provider service
builder.Services.AddScoped<IProviderService, ProviderService>();
// Register NER provider service
builder.Services.AddScoped<INerProviderService, NerProviderService>();
// Register HttpClient for local NER microservice
builder.Services.AddHttpClient("NerService", c =>
{
    c.BaseAddress = new Uri("http://localhost:8000");
});
builder.Services.AddControllers();

// Register the database
builder.Services.AddDbContext<PearlieDbContext>(options => options.UseSqlite("Data Source=providers.db"));
// Register the importer
builder.Services.AddHttpClient(); // enables HttpClient injection
builder.Services.AddScoped<IGeocodingService, NominatimGeocodingService>();
builder.Services.AddScoped<DataImporter>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PearlieDbContext>();
    db.Database.EnsureCreated();
    
    var importer = scope.ServiceProvider.GetRequiredService<DataImporter>();
    importer.ImportAsync().GetAwaiter().GetResult();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Configure MIME types
var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".glb"] = "model/gltf-binary";

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider
});

app.UseRouting();
app.MapControllers();

app.Run();