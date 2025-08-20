using Microsoft.EntityFrameworkCore;
using task.Application.Services;
using task.Domain.Interfaces;
using task.Domain.Models;
using task.Infrastructure;
using task.Infrastructure.implimentions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IUserRepositories, Username>();
builder.Services.AddScoped<ICategoriesRepositories, Category>();
builder.Services.AddScoped<IToDosRepositories, ToDo>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ToDoservice>();

builder.Services.AddDbContext<datacontext>(options =>
    options.UseSqlServer("Data Source=DESKTOP-HRBAAEH\\SQLEXPRESS;Initial Catalog=task1;Integrated Security=True;Persist Security Info=False;Pooling=False;Multiple Active Result Sets=False;Encrypt=False;Trust Server Certificate=False;Command Timeout=0"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
