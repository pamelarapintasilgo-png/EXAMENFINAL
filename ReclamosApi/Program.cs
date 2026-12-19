using Microsoft.EntityFrameworkCore;
using ReclamosApi.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ReclamosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
