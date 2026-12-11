var builder = WebApplication.CreateBuilder(args);

// Register controller support
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

// Map controller routes
app.MapControllers();

app.Run();