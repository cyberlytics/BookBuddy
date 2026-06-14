using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IFriendRepository, FriendRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

const string FrontendCors = "frontend";
builder.Services.AddCors(options =>
{
    // TEMP: allow all origins while the frontend host/port isn't pinned.
    // NOTE: AllowAnyOrigin cannot be combined with AllowCredentials — once
    // session cookies exist, switch back to WithOrigins(...).AllowCredentials().
    options.AddPolicy(FrontendCors, policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

var connectionString = app.Configuration.GetConnectionString("Default")!;
await DatabaseInitializer.InitializeAsync(connectionString);

if (app.Configuration.GetValue<bool>("SeedData"))
    await DataSeeder.SeedAsync(connectionString);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // UI at /scalar/v1
}
else
{
    app.UseHttpsRedirection(); // skipped in dev so plain-http frontend calls work
}

app.UseCors(FrontendCors); // must run before authorization / endpoints

app.UseAuthorization();

app.MapControllers();

app.Run();
