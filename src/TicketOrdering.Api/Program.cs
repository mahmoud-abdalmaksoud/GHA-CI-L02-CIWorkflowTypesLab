using TicketOrdering.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ITicketOrderService, TicketOrderService>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
