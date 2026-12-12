using BakeryOrderControl.Api.Middleware;
using BakeryOrderControl.Application.Interfaces;
using BakeryOrderControl.Application.Services;
using BakeryOrderControl.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Empty strings (e.g. an empty e-mail) must be accepted by the API.
builder.Services.AddControllers(o => o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Persistence layer (SQL Server) + Application layer (business services)
builder.Services.AddPersistence(builder.Configuration.GetConnectionString("BakeryDb")!);
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

// Creates the database and tables on the first run.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BakeryDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

app.Run();
