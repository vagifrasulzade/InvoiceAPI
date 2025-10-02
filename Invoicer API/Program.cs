using FluentValidation;
using FluentValidation.AspNetCore;
using Invoicer_API;
using Invoicer_API.Data;
using Invoicer_API.DTOs.CustomerDTOs;
using Invoicer_API.DTOs.InvoiceDTOs;
using Invoicer_API.DTOs.InvoiceRowDTOs;
using Invoicer_API.DTOs.UserDTOs;
using Invoicer_API.DTOs.Validation.CustomerValidations;
using Invoicer_API.DTOs.Validation.InvoiceRowValidations;
using Invoicer_API.DTOs.Validation.InvoiceValidations;
using Invoicer_API.DTOs.Validation.UserValidations;
using Invoicer_API.MapperProfiles;
using Invoicer_API.Services.Implementations;
using Invoicer_API.Services.Interfaces;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    }); // Configure JSON options for controllers

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IInvoicesService, InvoiceService>();
builder.Services.AddScoped<IInvoiceRowService, InvoiceRowService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddAutoMapper(
    opt =>
    {
        opt.AddProfile<UserMP>();
        opt.AddProfile<InvoiceMP>();
        opt.AddProfile<InvoiceRowMP>();
        opt.AddProfile<CustomerMP>();
    }, typeof(UserMP));

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Invoice_DB"));
});

builder.Services.AddFluentValidationAutoValidation();

// JWT Authentication əvəzinə
builder.Services.AddJwtAuthentication(builder.Configuration);

// və ya sadəcə Swagger üçün
builder.Services.AddSwagger();


// User
builder.Services.AddScoped<IValidator<CreateUserDTO>, CreateUserValidator>();
builder.Services.AddScoped<IValidator<UpdateUserDTO>, UpdateUserValidator>();
builder.Services.AddScoped<IValidator<LoginUserDTO>, LoginUserValidator>();


//Invoices
builder.Services.AddScoped<IValidator<CreateInvoiceDTO>, CreateInvoiceValidator>();
builder.Services.AddScoped<IValidator<UpdateInvoiceDTO>, UpdateInvoiceValidator>();

//InvoiceRows
builder.Services.AddScoped<IValidator<CreateInvoiceRowDTO>, CreateInvoiceRowValidator>();
builder.Services.AddScoped<IValidator<UpdateInvoiceRowDTO>, UpdateInvoiceRowValidator>();
//Customers
builder.Services.AddScoped<IValidator<CreateCustomerDTO>, CreateCustomerValidator>();
builder.Services.AddScoped<IValidator<UpdateCustomerDTO>, UpdateCustomerValidator>();

// These are for minimal APIs and HTTP endpoints
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();