using GameStore.Dtos;
using GameStore.EndPoints;
using Microsoft.AspNetCore.Http.HttpResults;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
var app = builder.Build();

app.MapGamesEndpoint();

app.Run();
