using DotnetApiLearn.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Đăng ký services (DI container) ---
// Giống app.set('store', ...) hoặc module singleton trong Express
builder.Services.AddSingleton<TodoStore>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- Middleware pipeline (thứ tự quan trọng, giống app.use() lần lượt) ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Bỏ HTTPS redirect khi học local bằng HTTP (tránh warning)
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers(); // gắn tất cả Controllers vào pipeline

app.Run();
