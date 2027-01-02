using MediCare;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Connection string: appsettings.json lub zmienna środowiskowa MEDICARE_CONNECTION_STRING
var connectionString =
    builder.Configuration["MediCare:ConnectionString"]
    ?? Environment.GetEnvironmentVariable("MEDICARE_CONNECTION_STRING")
    ?? "Host=localhost;Port=5432;Database=szpital_db;Username=change_to_your_user;Password=change_to_your_password";

// NpgsqlDataSource — fabryka połączeń dla całej aplikacji
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));

// ReferralManager korzysta z NpgsqlConnection — tworzymy go per-żądanie
builder.Services.AddScoped(sp =>
{
    var dataSource = sp.GetRequiredService<NpgsqlDataSource>();
    return new ReferralManager(dataSource.CreateConnection());
});

// HospitalManager — placówki i lekarze (endpointy publiczne)
builder.Services.AddScoped(sp =>
{
    var dataSource = sp.GetRequiredService<NpgsqlDataSource>();
    return new HospitalManager(dataSource.CreateConnection());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new { status = "OK" }));

// ===== Skierowania (ReferralManager) =====
// TODO: auth-key — docelowo pacjenta rozpoznajemy po sesji (auth-key -> patient_id);
// w szkieletie patientId przychodzi z query jako placeholder.

app.MapGet("/skierowania", (ReferralManager manager, int patientId, int page, int count) =>
{
    var ids = manager.GetReferralIds(patientId, page, count);
    return Results.Ok(new { status_code = 0, id_s = ids });
});

app.MapGet("/skierowania/{id:int}", (ReferralManager manager, int patientId, int id) =>
{
    var referral = manager.GetReferral(patientId, id);
    return referral is null
        ? Results.NotFound(new { status_code = 3 })
        : Results.Ok(new { status_code = 0, data = referral });
});

app.MapPost("/skierowania", (ReferralManager manager, int patientId, int specialtyId, string nrSkierowania) =>
{
    var referral = manager.RegisterReferral(patientId, specialtyId, nrSkierowania);
    return Results.Ok(new { status_code = 0, data = referral });
});

// ===== Placówki i lekarze (HospitalManager, publiczne) =====

app.MapGet("/placowki", (HospitalManager manager) =>
{
    var hospitals = manager.GetHospitals();
    return Results.Ok(new { status_code = 0, placowki = hospitals });
});

app.MapGet("/placowki/{id:int}", (HospitalManager manager, int id) =>
{
    var hospital = manager.GetHospital(id);
    return hospital is null
        ? Results.NotFound(new { status_code = 3 })
        : Results.Ok(new { status_code = 0, placowka = hospital });
});

app.MapGet("/lekarze/{id:int}", (HospitalManager manager, int id) =>
{
    var doctor = manager.GetDoctor(id);
    return doctor is null
        ? Results.NotFound(new { status_code = 3 })
        : Results.Ok(new { status_code = 0, lekarz = doctor });
});

app.Run();
