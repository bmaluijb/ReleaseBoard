using ReleaseBoard.Web.Components;
using ReleaseBoard.Application;
using ReleaseBoard.Infrastructure;
using ReleaseBoard.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ReleaseBoard")
    ?? "Data Source=releaseboard.db";

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddReleaseBoardApplication();
builder.Services.AddReleaseBoardInfrastructure(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<ReleaseBoardDbInitializer>();
    await initializer.InitializeAsync();
}

app.Run();
