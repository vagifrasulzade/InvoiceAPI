using FluentValidation;
using FluentValidation.AspNetCore;
using Invoicer_API.Data;
using Invoicer_API.DTOs.User;
using Invoicer_API.DTOs.Validation;
using Invoicer_API.Services;
using Invoicer_API.Services.Invoice;
using Invoicer_API.Services.InvoiceRow;
using Invoicer_API.Services.User;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IInvoicesService, InvoicesService>();
builder.Services.AddScoped<IInvoiceRowService, InvoiceRowService>();

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Invoice_DBContext"));
});

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddScoped<IValidator<CreateUserDTO>, CreateUserValidator>();
builder.Services.AddScoped<IValidator<UpdateUserDTO>, UpdateUserValidator>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
