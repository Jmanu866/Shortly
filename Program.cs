using System.Runtime.Serialization;
using Serilog;
using Microsoft.EntityFrameworkCore;
using Shortly.Infrastructure.Persistence;
using Shortly.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDbContext") ??
    throw new InvalidOperationException("Connection string 'AppDbContext' not found.")
));

//configureSerilog
builder.Host.UseSerilog((hostingContext, services ,configuration) => {
    configuration.ReadFrom.Configuration(hostingContext.Configuration);
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var logFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();

    var log = logFactory.CreateLogger<Program>();

    log.LogDebug("Initializing ..");

    log.LogDebug("Initializing ok");
}

app.Run();