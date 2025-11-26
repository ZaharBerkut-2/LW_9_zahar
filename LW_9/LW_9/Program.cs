using YourProject.Data;
using YourProject.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";

//builder.WebHost.ConfigureKestrel(options =>
//{
//    options.ListenAnyIP(Int32.Parse(port));
//});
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

