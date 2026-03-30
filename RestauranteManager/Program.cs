using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using RestauranteManager.Data;
using RestauranteManager.Models;
using RestauranteManager.Enums;
using RestauranteManager.Repositories;
using RestauranteManager.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllers(); // Para API controllers

// Configurar DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurar JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "chave-super-secreta-para-desenvolvimento-1234567890";
var key = Encoding.ASCII.GetBytes(jwtSecret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Registrar Repositories
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IItemCardapioRepository, ItemCardapioRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IEnderecoRepository, EnderecoRepository>();

// Registrar Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<ICardapioService, CardapioService>();
builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<IEnderecoService, EnderecoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers(); // Mapear API controllers

// Seed data - chamar após configurar o app
using (var scope = app.Services.CreateScope())
{
    await SeedDataAsync(scope.ServiceProvider);
}

app.Run();

// Método para popular dados iniciais
static async Task SeedDataAsync(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // Verificar se já existem dados
        if (!await context.ItensCardapio.AnyAsync())
        {
            Console.WriteLine("Iniciando seed de dados...");

            // Criar ingredientes base
            var ingredientesBase = new List<Ingrediente>
            {
                new Ingrediente { Nome = "Arroz" },
                new Ingrediente { Nome = "Feijão" },
                new Ingrediente { Nome = "Frango" },
                new Ingrediente { Nome = "Carne" },
                new Ingrediente { Nome = "Salada" },
                new Ingrediente { Nome = "Batata" },
                new Ingrediente { Nome = "Macarrão" },
                new Ingrediente { Nome = "Queijo" },
                new Ingrediente { Nome = "Tomate" },
                new Ingrediente { Nome = "Cebola" },
                new Ingrediente { Nome = "Alho" },
                new Ingrediente { Nome = "Azeite" },
                new Ingrediente { Nome = "Temperos Verdes" },
                new Ingrediente { Nome = "Creme de Leite" },
                new Ingrediente { Nome = "Molho de Tomate" }
            };

            await context.Ingredientes.AddRangeAsync(ingredientesBase);
            await context.SaveChangesAsync();

            // Criar 20 itens de almoço
            var almocoItens = new List<ItemCardapio>();
            string[] nomesAlmoco = {
                "Frango Grelhado", "Bife à Parmegiana", "Filé de Peixe", "Strogonoff de Carne",
                "Lasanha Bolonhesa", "Arroz de Forno", "Feijoada Completa", "Frango ao Molho",
                "Carne de Panela", "Macarrão com Almôndegas", "Peixe ao Molho de Maracujá",
                "Frango à Milanesa", "Bife Acebolado", "Omelete Especial", "Salada Completa",
                "Sopa de Legumes", "Quiche de Queijo", "Escondidinho de Carne", "Galinhada",
                "Arroz com Legumes"
            };

            string[] descricoesAlmoco = {
                "Frango grelhado com acompanhamentos e salada", "Bife empanado com molho especial e queijo",
                "Filé de peixe fresco com legumes salteados", "Carne com molho cremoso e batata palha",
                "Massa com molho bolonhesa e queijo gratinado", "Arroz gratinado com queijo e presunto",
                "Feijoada completa com acompanhamentos tradicionais", "Frango ao molho madeira com arroz",
                "Carne cozida com legumes e macarrão", "Macarrão com almôndegas caseiras ao molho",
                "Peixe com molho especial de maracujá", "Frango empanado crocante com purê",
                "Bife com cebola caramelizada e fritas", "Omelete recheado com queijo e presunto",
                "Salada variada com alface, tomate, cenoura", "Sopa nutritiva com legumes selecionados",
                "Quiche com queijo derretido e orégano", "Purê com carne desfiada e queijo gratinado",
                "Galinhada mineira com pequi", "Arroz com legumes selecionados e ervilhas"
            };

            decimal[] precosAlmoco = {
                32.90m, 38.90m, 42.90m, 45.90m, 39.90m, 34.90m, 48.90m, 42.90m,
                41.90m, 37.90m, 44.90m, 36.90m, 35.90m, 31.90m, 29.90m, 28.90m,
                33.90m, 43.90m, 46.90m, 32.90m
            };

            for (int i = 0; i < 20; i++)
            {
                almocoItens.Add(new ItemCardapio
                {
                    Nome = nomesAlmoco[i],
                    Descricao = descricoesAlmoco[i],
                    PrecoBase = precosAlmoco[i],
                    Periodo = Periodo.Almoco
                });
            }

            // Criar 20 itens de jantar
            var jantarItens = new List<ItemCardapio>();
            string[] nomesJantar = {
                "Filé Mignon", "Salmão Grelhado", "Risoto de Camarão", "Picanha na Brasa",
                "Lagosta Thermidor", "Cordeiro Assado", "Polvo à Lagareiro", "Ravioli de Ricota",
                "Bacalhau à Gomes Sá", "Frango com Champignon", "Lombo ao Molho Madeira",
                "Camarão Internacional", "Ossobuco", "Fettuccine Alfredo", "Medalhão ao Molho",
                "Peixe Espada", "Carré de Cordeiro", "Torta de Frutos do Mar", "Filet au Poivre",
                "Risoto de Funghi"
            };

            string[] descricoesJantar = {
                "Filé mignon ao molho madeira com legumes", "Salmão grelhado com ervas e legumes",
                "Risoto cremoso com camarões e ervilhas", "Picanha suculenta na brasa com farofa",
                "Lagosta ao molho thermidor gratinada", "Cordeiro assado com alecrim e batatas",
                "Polvo grelhado com azeite e alho", "Ravioli recheado com ricota e molho pesto",
                "Bacalhau tradicional português", "Frango ao molho de champignon com arroz",
                "Lombo suíno ao molho madeira", "Camarão ao molho especial com purê",
                "Ossobuco ao molho com risoto", "Massa com molho cremoso e parmesão",
                "Medalhão ao molho de vinho", "Peixe espada grelhado com legumes",
                "Carré de cordeiro com gratinado", "Torta de frutos do mar gratinada",
                "Filet au poivre com fritas", "Risoto de cogumelos frescos"
            };

            decimal[] precosJantar = {
                89.90m, 79.90m, 85.90m, 95.90m, 129.90m, 99.90m, 109.90m, 69.90m,
                84.90m, 74.90m, 79.90m, 94.90m, 92.90m, 67.90m, 86.90m, 77.90m,
                104.90m, 89.90m, 91.90m, 71.90m
            };

            for (int i = 0; i < 20; i++)
            {
                jantarItens.Add(new ItemCardapio
                {
                    Nome = nomesJantar[i],
                    Descricao = descricoesJantar[i],
                    PrecoBase = precosJantar[i],
                    Periodo = Periodo.Jantar
                });
            }

            await context.ItensCardapio.AddRangeAsync(almocoItens);
            await context.ItensCardapio.AddRangeAsync(jantarItens);
            await context.SaveChangesAsync();

            // Associar ingredientes aos itens
            var ingredientes = await context.Ingredientes.ToListAsync();
            var itens = await context.ItensCardapio.ToListAsync();

            var itensIngredientes = new List<ItemIngrediente>();
            var random = new Random();

            foreach (var item in itens)
            {
                // Cada item recebe 3-6 ingredientes
                var numIngredientes = random.Next(3, 7);
                var ingredientesSelecionados = ingredientes.OrderBy(x => Guid.NewGuid()).Take(numIngredientes);

                foreach (var ing in ingredientesSelecionados)
                {
                    itensIngredientes.Add(new ItemIngrediente
                    {
                        ItemCardapioId = item.Id,
                        IngredienteId = ing.Id
                    });
                }
            }

            await context.ItensIngredientes.AddRangeAsync(itensIngredientes);

            // Criar mesas
            var mesas = new List<Mesa>();
            for (int i = 1; i <= 20; i++)
            {
                int capacidade;
                if (i <= 4) capacidade = 2;
                else if (i <= 12) capacidade = 4;
                else if (i <= 18) capacidade = 6;
                else capacidade = 8;

                mesas.Add(new Mesa
                {
                    Numero = i,
                    Capacidade = capacidade,
                    Ativa = true
                });
            }

            await context.Mesas.AddRangeAsync(mesas);
            await context.SaveChangesAsync();

            // Criar um usuário admin para testes
            if (!await context.Usuarios.AnyAsync())
            {
                var adminUser = new Usuario
                {
                    Nome = "Administrador",
                    Email = "admin@restaurante.com",
                    SenhaHash = Convert.ToBase64String(System.Security.Cryptography.SHA256.Create()
                        .ComputeHash(Encoding.UTF8.GetBytes("admin123"))),
                    DataCadastro = DateTime.Now,
                    Ativo = true
                };

                await context.Usuarios.AddAsync(adminUser);
                await context.SaveChangesAsync();
            }

            // Definir sugestão do chefe do dia
            var hoje = DateTime.Today;

            // Limpar sugestões antigas
            var sugestoesAntigas = await context.ItensCardapio
                .Where(i => i.IsSugestaoChefe && i.DataSugestao != hoje)
                .ToListAsync();

            foreach (var sugestao in sugestoesAntigas)
            {
                sugestao.IsSugestaoChefe = false;
                sugestao.DataSugestao = null;
            }

            // Definir nova sugestão do dia
            var almocoSugestao = await context.ItensCardapio
                .Where(i => i.Periodo == Periodo.Almoco)
                .OrderBy(i => Guid.NewGuid())
                .FirstOrDefaultAsync();

            var jantarSugestao = await context.ItensCardapio
                .Where(i => i.Periodo == Periodo.Jantar)
                .OrderBy(i => Guid.NewGuid())
                .FirstOrDefaultAsync();

            if (almocoSugestao != null)
            {
                almocoSugestao.IsSugestaoChefe = true;
                almocoSugestao.DataSugestao = hoje;
            }

            if (jantarSugestao != null)
            {
                jantarSugestao.IsSugestaoChefe = true;
                jantarSugestao.DataSugestao = hoje;
            }

            await context.SaveChangesAsync();

            Console.WriteLine($"Seed concluído! Itens criados: {itens.Count}, Ingredientes: {ingredientes.Count}, Mesas: {mesas.Count}");
            Console.WriteLine($"Sugestão do Chefe - Almoço: {almocoSugestao?.Nome ?? "Nenhum"}");
            Console.WriteLine($"Sugestão do Chefe - Jantar: {jantarSugestao?.Nome ?? "Nenhum"}");
        }
        else
        {
            // Se já existem dados, apenas atualizar sugestão do chefe se necessário
            var hoje = DateTime.Today;
            var sugestaoAlmoco = await context.ItensCardapio
                .FirstOrDefaultAsync(i => i.Periodo == Periodo.Almoco && i.IsSugestaoChefe && i.DataSugestao == hoje);

            if (sugestaoAlmoco == null)
            {
                Console.WriteLine("Atualizando sugestões do chefe...");

                // Limpar sugestões antigas
                var sugestoesAntigas = await context.ItensCardapio
                    .Where(i => i.IsSugestaoChefe)
                    .ToListAsync();

                foreach (var sugestao in sugestoesAntigas)
                {
                    sugestao.IsSugestaoChefe = false;
                    sugestao.DataSugestao = null;
                }

                // Definir nova sugestão
                var novaSugestaoAlmoco = await context.ItensCardapio
                    .Where(i => i.Periodo == Periodo.Almoco)
                    .OrderBy(i => Guid.NewGuid())
                    .FirstOrDefaultAsync();

                var novaSugestaoJantar = await context.ItensCardapio
                    .Where(i => i.Periodo == Periodo.Jantar)
                    .OrderBy(i => Guid.NewGuid())
                    .FirstOrDefaultAsync();

                if (novaSugestaoAlmoco != null)
                {
                    novaSugestaoAlmoco.IsSugestaoChefe = true;
                    novaSugestaoAlmoco.DataSugestao = hoje;
                }

                if (novaSugestaoJantar != null)
                {
                    novaSugestaoJantar.IsSugestaoChefe = true;
                    novaSugestaoJantar.DataSugestao = hoje;
                }

                await context.SaveChangesAsync();
                Console.WriteLine($"Sugestões atualizadas - Almoço: {novaSugestaoAlmoco?.Nome ?? "Nenhum"}, Jantar: {novaSugestaoJantar?.Nome ?? "Nenhum"}");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro no seed: {ex.Message}");
        Console.WriteLine($"StackTrace: {ex.StackTrace}");
        // Não lançar a exceção para não impedir a aplicação de iniciar
    }
}