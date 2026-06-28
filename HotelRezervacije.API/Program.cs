using Microsoft.EntityFrameworkCore;
using HotelRezervacije.Infrastructure.Data;
using HotelRezervacije.Domain.Interfaces;
using HotelRezervacije.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using HotelRezervacije.Domain.Models;
using HotelRezervacije.Application.Interfaces;
using HotelRezervacije.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ISobaRepository, SobaRepository>();
builder.Services.AddScoped<IKorisnikRepository, KorisnikRepository>();
builder.Services.AddScoped<IRezervacijaRepository, RezervacijaRepository>();
builder.Services.AddScoped<IPasswordHasher<Korisnik>, PasswordHasher<Korisnik>>();
builder.Services.AddScoped<IHotelRepository, HotelRepository>();
builder.Services.AddScoped<ITipSobeRepository, TipSobeRepository>();
builder.Services.AddScoped<IUslugaRepository, UslugaRepository>();
builder.Services.AddScoped<IRecenzijaRepository, RecenzijaRepository>();

builder.Services.AddScoped<IHotelService, HotelService>();
builder.Services.AddScoped<ISobaService, SobaService>();
builder.Services.AddScoped<ITipSobeService, TipSobeService>();
builder.Services.AddScoped<IUslugaService, UslugaService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
