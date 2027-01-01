
using System.Net;
using System.Threading.RateLimiting;
using Arrendaki.Data;
using Arrendaki.Services;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

var keysPath = Path.GetFullPath(
    Path.Combine(
        builder.Environment.ContentRootPath,
        "..",
        "private",
        "keys"
    )
);

Directory.CreateDirectory(keysPath);

builder.Services.AddDataProtection()
    .SetApplicationName("Arrendaki")
    .PersistKeysToFileSystem(new DirectoryInfo(keysPath));

var emDesenvolvimento = builder.Environment.IsDevelopment();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "";

if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Falta configurar ConnectionStrings:DefaultConnection.");

if (!emDesenvolvimento)
{
    var obrigatorias = new[]
    {
        "Email:Utilizador",
        "Email:Senha",
        "Pagamento:Iban",
        "AdminEmail"
    };
    var emFalta = obrigatorias
        .Where(chave => string.IsNullOrWhiteSpace(builder.Configuration[chave]))
        .ToArray();
    if (emFalta.Length > 0)
        throw new InvalidOperationException(
            $"Configuração de produção em falta: {string.Join(", ", emFalta)}.");

    var hostsPermitidos = builder.Configuration["AllowedHosts"]?
        .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        ?? [];
    if (hostsPermitidos.Length == 0 || hostsPermitidos.Contains("*", StringComparer.Ordinal))
        throw new InvalidOperationException(
            "Configure AllowedHosts com os domínios públicos da aplicação antes de iniciar em produção.");
}

var proxiesConfigurados = builder.Configuration
    .GetSection("ForwardedHeaders:KnownProxies")
    .Get<string[]>() ?? [];
var proxiesConfiaveis = new List<IPAddress>();
foreach (var proxy in proxiesConfigurados)
{
    if (!IPAddress.TryParse(proxy, out var endereco))
        throw new InvalidOperationException(
            $"O endereço '{proxy}' em ForwardedHeaders:KnownProxies não é um IP válido.");
    proxiesConfiaveis.Add(endereco);
}

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    if (proxiesConfiaveis.Count > 0)
    {
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
        foreach (var proxy in proxiesConfiaveis)
            options.KnownProxies.Add(proxy);
    }
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString));

if (emDesenvolvimento)
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Exigir confirmação do email antes de permitir o acesso
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    if (!emDesenvolvimento)
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("SuperAdmin", p => p.RequireRole("SuperAdmin"));
    o.AddPolicy("Proprietario", p => p.RequireRole("Proprietario", "SuperAdmin"));
    o.AddPolicy("Utilizador", p => p.RequireRole("Utilizador"));
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddRazorPages(o =>
{
    o.Conventions.AuthorizeFolder("/Admin", "SuperAdmin");
    o.Conventions.AuthorizeFolder("/Imoveis", "Proprietario");
    o.Conventions.AuthorizeFolder("/Visitas");
}).AddViewLocalization();

builder.Services.AddTransient<
    Microsoft.AspNetCore.Identity.UI.Services.IEmailSender,
    EmailSender>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (ctx, ct) =>
    {
        ctx.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await ctx.HttpContext.Response.WriteAsync("Demasiadas tentativas. Aguarde um minuto.", ct);
    };

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
    {
        var caminho = (http.Request.Path.Value ?? "").ToLowerInvariant();
        var protegido = HttpMethods.IsPost(http.Request.Method) &&
            (caminho.StartsWith("/identity/account") || caminho.StartsWith("/anuncios/detalhe"));

        if (!protegido || caminho.EndsWith("/logout"))
            return RateLimitPartition.GetNoLimiter("livre");

        var ip = http.Connection.RemoteIpAddress?.ToString() ?? "desconhecido";
        return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1)
        });
    });
});

var app = builder.Build();

app.UseForwardedHeaders();
app.UseStaticFiles();
var culturaPadrao = new CultureInfo("pt-PT");
var culturasSuportadas = new[]
{
    culturaPadrao,
    new CultureInfo("pt"),
    new CultureInfo("pt-BR")
};
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(culturaPadrao),
    SupportedCultures = culturasSuportadas,
    SupportedUICultures = culturasSuportadas
});

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

// Perfis e SuperAdmin
using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    foreach (var perfil in new[] { "SuperAdmin", "Proprietario", "Utilizador" })
    {
        if (!await roles.RoleExistsAsync(perfil))
            await roles.CreateAsync(new IdentityRole(perfil));
    }

    var email = app.Configuration["AdminEmail"]?.Trim();
    var admin = string.IsNullOrEmpty(email)
        ? null
        : await users.FindByEmailAsync(email);

    if (admin is not null && !await users.IsInRoleAsync(admin, "SuperAdmin"))
    {
        var resultado = await users.AddToRoleAsync(admin, "SuperAdmin");

        Console.WriteLine($"DIAGNÓSTICO: perfil atribuído={resultado.Succeeded} " +
            string.Join("; ", resultado.Errors.Select(e => e.Description)));
    }
}

app.Run();
