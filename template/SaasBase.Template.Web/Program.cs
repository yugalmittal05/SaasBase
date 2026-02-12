using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SaasBase.Admin.Extensions;
using SaasBase.Email.Extensions;
using SaasBase.Identity.Entities;
using SaasBase.Identity.Extensions;
using SaasBase.Notifications.Extensions;
using SaasBase.Template.Web.Data;
using SaasBase.Tenancy.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddSaasIdentity();

builder.Services.AddScoped<DbContext>(sp =>
    sp.GetRequiredService<AppDbContext>());

builder.Services.AddSaasTenancy();
builder.Services.AddSaasEmail(o =>
{
    o.Host = "localhost";
    o.Port = 25;
    o.From = "test@test.com";
});
builder.Services.AddSaasNotifications();
builder.Services.AddSaasAdmin();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseSaasTenancy();

app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();
