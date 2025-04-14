using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Tronzelas.Server.Data;
using Tronzelas.Server.Repository.Catalogo;
using Tronzelas.Server.Repository.Cliente;
using Tronzelas.Server.Repository.Foto;
using Tronzelas.Server.Repository.Funcionario;
using Tronzelas.Server.Repository.Lance;
using Tronzelas.Server.Repository.Leilao;
using Tronzelas.Server.Repository.Lote;
using Tronzelas.Server.Repository.Notificacao;
using Tronzelas.Server.Service.Catalogo;
using Tronzelas.Server.Service.Cliente;
using Tronzelas.Server.Service.Foto;
using Tronzelas.Server.Service.Funcionario;
using Tronzelas.Server.Service.Lance;
using Tronzelas.Server.Service.Leilao;
using Tronzelas.Server.Service.Lote;
using Tronzelas.Server.Service.Notificacao;
using Tronzelas.Server.Service.Sms;
using Microsoft.AspNetCore.SignalR;
using Tronzelas.Server.Model.Hubs;
using Tronzelas.Server.Repository.Pagamento;
using Tronzelas.Server.Service.Pagamento;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string conexao = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(conexao));
builder.Services.AddSignalR();

builder.Services.AddTransient<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddTransient<IClienteRepository, ClienteRepository>();
builder.Services.AddTransient<INotificacaoRepository, NotificacaoRepository>();
builder.Services.AddTransient<ICatalogoRepository, CatalogoRepository>();
builder.Services.AddTransient<ILoteRepository, LoteRepository>();
builder.Services.AddTransient<IFotoRepository, FotoRepository>();
builder.Services.AddTransient<ILeilaoRepository, LeilaoRepository>();
builder.Services.AddTransient<ILanceRepository, LanceRepository>();
builder.Services.AddTransient<IClienteRepository, ClienteRepository>();
builder.Services.AddTransient<IPagamentoRepository, PagamentoRepository>();

builder.Services.AddTransient<IFuncionarioService, FuncionarioService>(); 
builder.Services.AddTransient<IClienteService, ClienteService>();
builder.Services.AddTransient<INotificacaoService, NotificacaoService>();
builder.Services.AddTransient<ICatalogoService, CatalogoService>();
builder.Services.AddTransient<ILoteService, LoteService>();
builder.Services.AddTransient<IFotoService, FotoService>();
builder.Services.AddTransient<ILeilaoService, LeilaoService>();
builder.Services.AddTransient<ILanceService, LanceService>();
builder.Services.AddTransient<IClienteService, ClienteService>();
builder.Services.AddTransient<IPagamentoService, PagamentoService>();
builder.Services.AddTransient<ISMS, SMSService>();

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
<<<<<<< HEAD
        FileProvider = new PhysicalFileProvider("C:/StorageTronzelas"),
=======
        FileProvider = new PhysicalFileProvider("C:/Users/Ruben/Images/StorageTronzelas"),
>>>>>>> 37c875b27b88db21460f33522352d14c99b17232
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
app.MapHub<LeilaoHub>("/leilaoHub");
app.MapControllers();

app.Run();
