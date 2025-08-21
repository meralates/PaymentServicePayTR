using PaytrPaymentClient;
using PaytrPaymentClient0.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<PaytrSettings>(builder.Configuration.GetSection("Paytr"));


builder.Services.AddHttpClient<PaymentPaytrService>();
builder.Services.AddSingleton<PaymentPaytrService>();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();