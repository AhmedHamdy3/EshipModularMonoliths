var builder = WebApplication.CreateBuilder(args);

// Service Registeration
builder.Services
    .AddCatalogModule(builder.Configuration)
    .AddBasketModule(builder.Configuration)
    .AddOrderingModule(builder.Configuration);


var app = builder.Build();

// Request Pipline
//app
//    .UseCatalogModule()
//    .UseBasketModule()
//    .UseOrderingModule();

//app.UseStaticFiles();
//app.UseRouting();
//app.UseAuthentication();
//app.UseAuthorization();
//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllers();
//});
app.Run();
