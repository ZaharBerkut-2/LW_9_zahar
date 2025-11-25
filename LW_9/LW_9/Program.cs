using YourProject.Data;
using YourProject.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var data = new AppData();

app.MapTodoEndpoints(data);
app.MapUserEndpoints(data);
app.MapCategoryEndpoints(data);

app.Run();

