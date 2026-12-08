using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;
using Service;

namespace RestauranteWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<IGrupoCardapioService, GrupoCardapioService>();
            builder.Services.AddScoped<IFormaPagamentoService, FormaPagamentoService>();
            builder.Services.AddScoped<ITipoRestauranteService, TipoRestauranteService>();
            builder.Services.AddScoped<IRestauranteService, RestauranteService>();
            builder.Services.AddScoped<IFuncionarioService, FuncionarioService>();
            builder.Services.AddScoped<ITipoFuncionario, TipoFuncionarioService>();
            builder.Services.AddScoped<IItemCardapioService, ItemCardapioService>();
            builder.Services.AddScoped<IMesaService, MesaService>();
            builder.Services.AddScoped<IAtendimentoService, AtendimentoService>();
            builder.Services.AddScoped<IPagamentoService, PagamentoService>();
            builder.Services.AddScoped<IPedidoService, PedidoService>();

            builder.Services.AddDbContext<RestauranteContext>(options =>
                options.UseMySQL(builder.Configuration.GetConnectionString("RestauranteConnection") ?? throw new InvalidOperationException("Conexão com o banco de dados não foi possível. Favor entrar em contato com o Administrador.")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
