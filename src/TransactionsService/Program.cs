using Microsoft.EntityFrameworkCore;
using Prometheus;
using TransactionsService.Data;
using TransactionsService.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));
builder.Services.AddControllers();
builder.Services.AddKafkaProducer(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseRouting();
app.UseHttpMetrics(); // Prometheus middleware
app.MapControllers();
app.MapMetrics();
app.MapHealthChecks("/health");
app.Run();
