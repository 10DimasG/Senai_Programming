using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddDbContext<LojaCarroAPIContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("LojaCarroAPIContext")
    )
);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
var app = builder.Build();
app.UseCors("PermitirFrontend");


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();