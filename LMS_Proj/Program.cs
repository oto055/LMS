using FluentValidation;
using LMS_Proj.Data.Context;
using LMS_Proj.DTOs.Validators;
using LMS_Proj.Entities;
using LMS_Proj.Middleware;
using LMS_Proj.Repositories.Implementations;
using LMS_Proj.Repositories.Interfaces;
using LMS_Proj.Services.Implementations;
using LMS_Proj.Services.Interfaces;
using LMS_Proj.Services.Validation;
using LMS_Proj.Services.Validation.CustomerVal;
using LMS_Proj.Services.Validation.LoanVal;
using LMS_Proj.Services.Validation.Payment;
using LMS_Proj.Services.Validation.PaymentVal;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Repo
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// Rule Pattern Validation
//   Customer
builder.Services.AddScoped<ICustomerValidationRule, PersonalNumUniqueRule>();
builder.Services.AddScoped<ICustomerValidationRule, MinAgeRule>();
builder.Services.AddScoped<CustomerValidationEngine>();
//   Loan
builder.Services.AddScoped<ILoanValidationRule, CreditScoreRule>();
builder.Services.AddScoped<ILoanValidationRule, LoanAmountRangeRule>();
builder.Services.AddScoped<ILoanValidationRule, LoanTermRangeRule>();
builder.Services.AddScoped<ILoanValidationRule, NoOverdueLoansRule>();
builder.Services.AddScoped<LoanValidationEngine>();
//   Payment
builder.Services.AddScoped<IPaymentValidationRule, ApplyPenaltyForOverdueRule>();
builder.Services.AddScoped<PaymentValidationEngine>();

// Service
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ILoanService, LoanService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddControllers();

// Fluent Validation
builder.Services.AddValidatorsFromAssemblyContaining<PaymentRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoanRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CustomerRequestValidator>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
//Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
