var builder = WebApplication.CreateBuilder(args);

var MyCors = "MyCors";
// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyCors,
                    builder =>
                    {
                        builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                        //.WithOrigins("https://promotoresurbanos.cooperativalaplata.com.ar")
                        //.WithOrigins("http://192.168.1.31:5173");
                    });

});
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(MyCors);

app.UseAuthorization();

app.MapControllers();

app.Run();
