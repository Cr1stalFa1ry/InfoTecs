using Domain.Interfaces;
using Application.Services;
using Infrastructure.Context;
using InfoTecsTask.Extensions;

using System.Reflection;
using FluentValidation;
using Application.Validators;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssemblyContaining<CsvModelValidator>();

builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddContext(builder.Configuration);
builder.Services.AddScoped<ICsvImportService, CsvImportService>();
builder.Services.AddScoped<ILoadResultsService, LoadResultsService>();
builder.Services.AddScoped<IOutputResultsService, OutputResultsService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
