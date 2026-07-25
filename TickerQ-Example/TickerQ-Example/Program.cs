using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;

var builder = WebApplication.CreateBuilder(args); 

builder.Services.AddControllers(); 

builder.Services.AddOpenApi();

builder.Services.AddTickerQ(option =>
{
    option.AddDashboard(cf =>
    {
        cf.SetBasePath("/tickerq");
    });
});

var app = builder.Build();
 
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseTickerQ();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
