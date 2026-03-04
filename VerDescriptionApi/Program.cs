using Microsoft.AspNetCore.HttpLogging;
using Text2ERL.Logic;
using Text2ERL.Logic.erl_generator;
using VerbalDescriptionValidation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<VerbalDescriptionAssessmentAgent>();
builder.Services.AddScoped<ERLGenService>();
builder.Services.AddScoped<IGptERLModelGenerator, HeuristicsERLModelGenerator>();
builder.Services.AddScoped<IPrompt, ExtractErrorsPromt>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueDev", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Vue dev server
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddHttpLogging(opt => { 
    opt.LoggingFields = HttpLoggingFields.RequestPropertiesAndHeaders
                    | HttpLoggingFields.RequestBody
                    | HttpLoggingFields.ResponsePropertiesAndHeaders
                    | HttpLoggingFields.ResponseBody;

});



// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseHttpLogging();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();

app.UseCors("AllowVueDev");


app.UseAuthorization();


app.MapControllers();

app.Run();
