using SkillGraph.API.Configuration;
using SkillGraph.API.Infrastructure.CognoDb;
using SkillGraph.API.Jobs;
using SkillGraph.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "http://localhost")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Add CognoDbOptions configuration
builder.Services.Configure<CognoDbOptions>(
    builder.Configuration.GetSection("CognoDB"));

// Add CognoDbDriver as a singleton service
builder.Services.AddSingleton<CognoDbDriver>();
builder.Services.AddScoped<JobService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
// }
app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors("AngularClient");

app.UseAuthorization();

app.MapControllers();

app.Run();
