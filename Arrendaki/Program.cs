
using Arrendaki.Data;
using Arrendaki.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Falta a ligação 'DefaultConnection'.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Exigir confirmação do email antes de permitir o acesso
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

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

builder.Services.AddScoped<SubscricaoService>();

builder.Services.AddTransient<
    Microsoft.AspNetCore.Identity.UI.Services.IEmailSender,
    EmailSender>();

var app = builder.Build();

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
