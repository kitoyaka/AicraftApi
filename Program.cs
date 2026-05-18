using Microsoft.EntityFrameworkCore;
using AircraftApi.Data;
using AircraftApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddSingleton<YoloInterfaceService>(new YoloInterfaceService("model.onnx"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


var app = builder.Build();
app.UseCors();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Aircraft API V1");
        c.RoutePrefix = "swagger";
    });
    app.MapOpenApi();
}


app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();


app.MapControllers();
app.Run();

