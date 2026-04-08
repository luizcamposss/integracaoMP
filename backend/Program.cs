using api_payment.Data;
using api_payment.Services;
using DotNetEnv;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;
using MercadoPago.Config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

Env.Load();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var firebaseProjectId = Environment.GetEnvironmentVariable("FIREBASE_PROJECT_ID");

var mercadoPagoAccessToken = Environment.GetEnvironmentVariable("MERCADOPAGO_ACCESS_TOKEN");

if(string.IsNullOrWhiteSpace(firebaseProjectId))
    throw new Exception("FIREBASE_PROJECT_ID não encontrado");

if(string.IsNullOrWhiteSpace(mercadoPagoAccessToken))
    throw new Exception("FIREBASE_PROJECT_ID não encontrado");

// Firestore
// Aqui o SDK do Google usa GOOGLE_APPLICATION_CREDENTIALS automaticamente
builder.Services.AddSingleton(provider =>
{
    return FirestoreDb.Create(firebaseProjectId);
});
builder.Services.AddSingleton<FirebaseContext>();

//aqui é para que outras classes possam receber em outras classes
builder.Services.AddScoped<FirebaseService>();
builder.Services.AddScoped<MercadoPagoService>();

//aqui ele usa esse token em todas as chamadas que eu fizer pro Mercado Pago
MercadoPagoConfig.AccessToken = mercadoPagoAccessToken;
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();
