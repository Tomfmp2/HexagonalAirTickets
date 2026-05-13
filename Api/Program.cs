using AirlineTicketSystem.Api.Extensions;
using AirlineTicketSystem.Application;
using AirlineTicketSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
    c.OrderActionsBy(apiDesc => {
        var methodOrder = apiDesc.HttpMethod switch
        {
            "POST" => 1,
            "GET" => 2,
            "PUT" => 3,
            "PATCH" => 4,
            "DELETE" => 5,
            _ => 6
        };
        return $"{apiDesc.ActionDescriptor.RouteValues["controller"]}_{methodOrder}";
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApiServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger"))
        .ExcludeFromDescription();
}

app.UseCustomExceptionHandling();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
