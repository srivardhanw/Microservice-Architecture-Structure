using eCommerce.API.Middleware;
using eCommerce.Core;
using eCommerce.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
builder.Services.AddInfrastructure();
builder.Services.AddCore();

builder.Services.AddControllers();

app.UseExceptionHandlingMiddleware();

app.UseRouting();
app.UseAuthorization();
app.MapControllers();


app.Run();
