using Microsoft.EntityFrameworkCore;
using ngowebsite.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMvc();

builder.Services.AddSession();

builder.Services.AddDbContext<myContext>(options => options.UseSqlServer(builder.Configuration.
    GetConnectionString("myconn")));
var app = builder.Build();

/*app.MapGet("/", () => "Hello World!");*/


app.MapControllerRoute(

    name: "default",
    pattern: "{controller=User}/{action=home}"
    );

app.UseSession();

app.UseStaticFiles();
app.Run();
