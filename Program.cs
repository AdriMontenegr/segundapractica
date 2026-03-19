using CitizenRegistryApi.Repositories;
using CitizenRegistryApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<CitizenFileRepository>();
builder.Services.AddHttpClient<ExternalObjectService>();
builder.Services.AddScoped<CitizenService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();