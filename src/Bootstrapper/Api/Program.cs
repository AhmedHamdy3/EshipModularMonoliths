var builder = WebApplication.CreateBuilder(args);

// Service Registeration
builder.Services.AddCarterWithAssemblies(typeof(CatalogModule).Assembly);
builder.Services
    .AddCatalogModule(builder.Configuration)
    .AddBasketModule(builder.Configuration)
    .AddOrderingModule(builder.Configuration);


var app = builder.Build();

// Request Pipline
app.MapCarter();
app
    .UseCatalogModule()
    .UseBasketModule()
    .UseOrderingModule();

app.Run();
