using Microsoft.EntityFrameworkCore;
using USER_CRUD_ONLY.Data;
using USER_CRUD_ONLY.Interfaces;
using USER_CRUD_ONLY.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();

//!in memory
builder.Services.AddDbContext<AppDbContext>(options=> options.UseInMemoryDatabase("UserDb"));

//!DI
builder.Services.AddScoped<IUserService,UserService>();

var app = builder.Build();

app.MapControllers();

app.Run();

