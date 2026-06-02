using library_api.api;
using library_api.interfaces;
using library_api.services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBookService, BookService>();
builder.Services.AddSingleton<IMemberService, MemberService>();

var app = builder.Build();

app.MapBooksEndpoints();
app.MapMembersEndpoints();
app.MapHealthEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "Library API работает."
}));

app.Run();
