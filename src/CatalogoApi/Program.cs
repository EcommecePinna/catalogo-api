using Microsoft.AspNetCore.HttpLogging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks(); 

// 1. Registra cada requisição em uma única linha, com o corpo recebido e o devolvido.
//    Cabeçalhos e query string ficam de fora, porque podem conter dados sensíveis.
builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestMethod
        | HttpLoggingFields.RequestPath
        | HttpLoggingFields.RequestBody
        | HttpLoggingFields.ResponseStatusCode
        | HttpLoggingFields.ResponseBody
        | HttpLoggingFields.Duration;
    options.RequestBodyLogLimit = 4096;
    options.ResponseBodyLogLimit = 4096;
    options.CombineLogs = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API V1");
    });
}

// 2. Ativa o middleware de HTTP logging
app.UseHttpLogging();

// app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

// A verificação de saúde roda a cada poucos segundos e não precisa de registro
app.MapHealthChecks("/health").WithHttpLogging(HttpLoggingFields.None);

app.Run();