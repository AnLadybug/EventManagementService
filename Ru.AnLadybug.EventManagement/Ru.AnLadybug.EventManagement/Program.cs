using Microsoft.AspNetCore.Mvc.Formatters;
using Ru.AnLadybug.EventManagement.Extensions;
using Ru.AnLadybug.EventManagement.Interfaces;
using Ru.AnLadybug.EventManagement.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.OutputFormatters.RemoveType<StringOutputFormatter>();
});
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IEventService, EventService>();
builder.Services.AddSwaggerGen(options =>
{
    // Путь к XML-файлу с документацией
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseGlobalExceptionHandling();

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
