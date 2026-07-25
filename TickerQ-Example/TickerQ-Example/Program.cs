using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ_Example;
using TickerQ_Example.Context;
using Microsoft.EntityFrameworkCore;
using TickerQ.EntityFrameworkCore.DependencyInjection;
using TickerQ.EntityFrameworkCore.Customizer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddControllers(); 
 

builder.Services.AddTickerQ(option =>
{
    option.AddOperationalStore(ef => ef.UseApplicationDbContext<ApplicationDbContext>(ConfigurationType.UseModelCustomizer));
    option.AddDashboard(cf =>
    {
        cf.SetBasePath("/tickerq");
    });
});
builder.Services.MapTicker<MyBackground>().WithCron("*/10 * * * * *");

var app = builder.Build();
 
 
app.UseTickerQ();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
