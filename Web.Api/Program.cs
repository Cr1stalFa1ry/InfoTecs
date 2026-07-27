using Application.Interfaces;
using Domain.Interfaces;
using Application.Services;
using Web.Api.Extensions;
using Web.Api.Middlewares;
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
builder.Services.AddScoped<IOutputValuesService, OutputValuesService>();
builder.Services.AddScoped<IParsingFileService, ParsingCsvFileService>();
builder.Services.AddScoped<IRewriteService, RewriteService>();

var app = builder.Build();

app.UseCustomExceptionHandler();

if (!app.Environment.IsDevelopment())
    app.UseHsts();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
