using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Tronzelas.Server.Data;
using Tronzelas.Server.Repository.Funcionario;
using Tronzelas.Server.Repository.Lote;
using Tronzelas.Server.Service.Funcionario;
using Tronzelas.Server.Service.Lote;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string conexao = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(conexao));
builder.Services.AddTransient<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddTransient<IFuncionarioService, FuncionarioService>();
builder.Services.AddTransient<ILoteRepository, LoteRepository>();
builder.Services.AddTransient<ILoteService, LoteService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider("C:/Users/Ruben HR/Imagens/StorageTronzelasMain"),
        RequestPath = "/images",
        ServeUnknownFileTypes = false,
        DefaultContentType = "image/jpeg",
        OnPrepareResponse = ctx => 
        {
            if(!ctx.File.Name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
             !ctx.File.Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            {
                ctx.Context.Response.StatusCode = StatusCodes.Status403Forbidden;
            }
        }
    }
);


if(!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
