using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = _ => new BadRequestResult();
});

builder.Services.AddSingleton<ITransacaoStore, TransacaoStore>();
builder.Services.AddScoped<AdicionarTransacaoUseCase>();
builder.Services.AddScoped<DeletarTransacaoUseCase>();
builder.Services.AddScoped<EstatisticaService>();

var app = builder.Build();

app.MapControllers();

app.Run();
