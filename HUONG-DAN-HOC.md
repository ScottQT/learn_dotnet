# Hướng dẫn học ASP.NET Core Web API

Dành cho người đã biết **Node.js / Express**. Học bằng project trong thư mục này — đọc code, chạy thử, làm bài tập.

---

## 0. Chuẩn bị & chạy project

### Yêu cầu

- .NET SDK 8 đã cài (`dotnet --version` → `8.0.x`)
- PATH đã có `~/.dotnet` (đã thêm vào `~/.zshrc`)

### Lệnh thường dùng (giống npm)

| Việc | Node.js | .NET |
|------|---------|------|
| Cài dependency | `npm install` | `dotnet restore` |
| Build | `npm run build` | `dotnet build` |
| Chạy | `npm start` | `dotnet run` |
| Chạy + URL cố định | — | `ASPNETCORE_URLS=http://localhost:5201 dotnet run` |

### Chạy local (khuyến nghị)

```bash
cd ~/Desktop/dotnet
export PATH="$HOME/.dotnet:$PATH"
ASPNETCORE_URLS="http://localhost:5201" ASPNETCORE_ENVIRONMENT=Development dotnet run
```

> **Lưu ý macOS:** cổng `5000` thường bị AirPlay chiếm → dùng **5201**.

### URL quan trọng

| Mục đích | URL |
|----------|-----|
| Swagger UI (thử API) | http://localhost:5201/swagger |
| Weather mẫu | http://localhost:5201/WeatherForecast |
| Todos API | http://localhost:5201/api/todos |

File `DotnetApiLearn.http` — mở trong VS Code/Cursor, bấm **Send Request** để gọi API (cần extension REST Client).

---

## Bản đồ Node.js → .NET

| Khái niệm | Express | ASP.NET Core (file trong repo) |
|-----------|---------|--------------------------------|
| Entry point | `app.js` / `index.js` | `Program.cs` |
| Middleware | `app.use(...)` | `app.UseSwagger()`, `app.UseAuthorization()`… |
| Router | `router.get('/todos', …)` | `Controllers/TodosController.cs` + `[HttpGet]` |
| Model / DTO | interface / class JS | `Models/Todo.cs` |
| Service / store | module riêng | `Services/TodoStore.cs` |
| DI / singleton | `require` 1 lần / app.set | `builder.Services.AddSingleton<TodoStore>()` |
| Config | `.env` + `process.env` | `appsettings.json` |
| Package | `package.json` | `DotnetApiLearn.csproj` |
| Response JSON | `res.json(data)` | `return Ok(data)` |
| 404 | `res.status(404).send()` | `return NotFound()` |
| 201 Created | `res.status(201).json()` | `return CreatedAtAction(...)` |
| 204 No Content | `res.status(204).end()` | `return NoContent()` |

---

## Cấu trúc thư mục (cần nhớ)

```
dotnet/
├── Program.cs                 # khởi động app + DI + middleware
├── DotnetApiLearn.csproj      # package + target framework
├── appsettings.json           # config chung
├── appsettings.Development.json
├── WeatherForecast.cs         # model mẫu template
├── Controllers/
│   ├── WeatherForecastController.cs   # GET mẫu
│   └── TodosController.cs             # CRUD đầy đủ
├── Models/
│   └── Todo.cs                # entity + request DTO
├── Services/
│   └── TodoStore.cs           # lưu in-memory
├── Properties/launchSettings.json
├── DotnetApiLearn.http        # gọi API từ editor
└── HUONG-DAN-HOC.md           # file này
```

---

## Bài 1 — Hiểu pipeline & controller mẫu

**Mục tiêu:** Biết request đi từ đâu đến đâu.

### Bước 1 — Đọc `Program.cs` (theo thứ tự)

1. `WebApplication.CreateBuilder(args)` — tạo host (giống tạo Express app).
2. `builder.Services.Add...` — đăng ký service vào DI container.
3. `builder.Build()` — tạo `app`.
4. `app.Use...` — middleware (thứ tự quan trọng, giống `app.use` lần lượt).
5. `app.MapControllers()` — gắn tất cả controller vào routing.
6. `app.Run()` — listen HTTP.

### Bước 2 — Đọc `Controllers/WeatherForecastController.cs`

| Attribute / đoạn code | Ý nghĩa |
|-----------------------|---------|
| `[ApiController]` | Tự bind JSON, format lỗi validation |
| `[Route("[controller]")]` | URL = `/WeatherForecast` (bỏ chữ `Controller`) |
| Constructor `(ILogger ...)` | DI — framework tự inject |
| `[HttpGet]` | `GET /WeatherForecast` |
| `return ...` | Tự serialize JSON |

### Bước 3 — Thực hành

1. Chạy app.
2. Mở Swagger → gọi `GET /WeatherForecast`.
3. Đổi số `Enumerable.Range(1, 5)` thành `1, 3` → rebuild/run → còn 3 phần tử.

### Checklist Bài 1

- [ ] Giải thích được 6 bước trong `Program.cs`
- [ ] Biết `[controller]` tạo URL thế nào
- [ ] Gọi được WeatherForecast từ Swagger hoặc browser

---

## Bài 2 — REST CRUD với Todos

**Mục tiêu:** Viết / đọc API CRUD như Express router.

### Đọc theo thứ tự

1. `Models/Todo.cs` — shape dữ liệu + request body  
2. `Services/TodoStore.cs` — logic lưu (List trong RAM)  
3. `Controllers/TodosController.cs` — HTTP layer  
4. Dòng `AddSingleton<TodoStore>()` trong `Program.cs`

### Bảng endpoint

| Method | URL | Body JSON | Status thành công |
|--------|-----|-----------|-------------------|
| GET | `/api/todos` | — | 200 + mảng |
| GET | `/api/todos/{id}` | — | 200 hoặc 404 |
| POST | `/api/todos` | `{ "title": "Học .NET" }` | 201 |
| PUT | `/api/todos/{id}` | `{ "title": "...", "isDone": true }` | 200 hoặc 404 |
| DELETE | `/api/todos/{id}` | — | 204 hoặc 404 |

### Map Express ↔ Controller

```js
// Express
app.get('/api/todos', (req, res) => res.json(store.getAll()));
app.get('/api/todos/:id', (req, res) => { ... });
app.post('/api/todos', (req, res) => { ... });
```

```csharp
// ASP.NET — xem TodosController.cs
[HttpGet]                    → GetAll()
[HttpGet("{id:int}")]        → GetById(int id)
[HttpPost]                   → Create([FromBody] CreateTodoRequest request)
[HttpPut("{id:int}")]        → Update(...)
[HttpDelete("{id:int}")]     → Delete(...)
```

### Dependency Injection (quan trọng)

```csharp
// Program.cs — đăng ký 1 lần
builder.Services.AddSingleton<TodoStore>();

// TodosController — nhận qua constructor (không new TodoStore())
public TodosController(TodoStore store) { _store = store; }
```

Giống module singleton trong Node: mọi request dùng **cùng một** `TodoStore`.  
Restart app → dữ liệu Todos **mất** (chỉ lưu RAM).

### Thực hành Bài 2 (Swagger hoặc curl)

```bash
# List
curl http://localhost:5201/api/todos

# Tạo
curl -X POST http://localhost:5201/api/todos \
  -H "Content-Type: application/json" \
  -d '{"title":"Học .NET API"}'

# Sửa
curl -X PUT http://localhost:5201/api/todos/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Học .NET API (xong)","isDone":true}'

# Xóa
curl -X DELETE http://localhost:5201/api/todos/1
```

### Bài tập bắt buộc

1. Tạo 3 todos bằng POST.  
2. PUT một cái `isDone: true`.  
3. DELETE một cái.  
4. GET list — còn đúng 2 item, trong đó 1 cái done.  
5. **Tự làm:** thêm endpoint `GET /api/todos/done` chỉ trả todos đã hoàn thành.  
   Gợi ý: thêm method trong `TodoStore` + action `[HttpGet("done")]` **đặt trước** `[HttpGet("{id:int}")]` (tránh conflict route).

### Checklist Bài 2

- [ ] Phân biệt Model / Service / Controller
- [ ] Giải thích được `AddSingleton`
- [ ] Thành thạo 5 HTTP verbs trên `/api/todos`
- [ ] (Bonus) Endpoint `/api/todos/done`

---

## Bài 3 — Validation (chưa code sẵn — làm khi sẵn sàng)

**Mục tiêu:** Validate input giống `express-validator` / Joi / Zod.

### Việc cần làm

1. Trong `Models/Todo.cs`, thêm DataAnnotations:

```csharp
using System.ComponentModel.DataAnnotations;

public class CreateTodoRequest
{
    [Required(ErrorMessage = "Title is required")]
    [MinLength(3)]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;
}
```

2. Trong `Create`, có thể bỏ check `IsNullOrWhiteSpace` thủ công — `[ApiController]` tự trả **400** nếu model invalid.  
3. Test POST body `{}` hoặc `{ "title": "ab" }` → phải 400.

### Checklist Bài 3

- [ ] POST thiếu title → 400
- [ ] Hiểu `[Required]`, `[MinLength]`, `[MaxLength]`

---

## Bài 4 — EF Core + SQLite (thay RAM)

**Mục tiêu:** Persist dữ liệu như Mongo/Prisma/TypeORM trong Node.

### Khái niệm map

| Node | .NET |
|------|------|
| Prisma / TypeORM / Mongoose | Entity Framework Core |
| `schema.prisma` / entity | class + `DbContext` |
| migration | `dotnet ef migrations add` |

### Việc sẽ làm (khi tới bài này)

1. Thêm package EF Core + SQLite.  
2. Tạo `AppDbContext`.  
3. Thay `TodoStore` bằng DbContext.  
4. Đăng ký `AddDbContext`.  
5. Migration + dữ liệu còn sau restart.

---

## Bài 5 — JWT Auth

**Mục tiêu:** Bảo vệ endpoint giống passport-jwt / jsonwebtoken.

1. Login trả JWT.  
2. `[Authorize]` trên controller/action.  
3. Gửi header `Authorization: Bearer <token>`.

---

## Bài 6 — Error handling & logging

**Mục tiêu:** Middleware bắt exception tập trung (giống error middleware Express).

1. Custom exception middleware.  
2. Log có cấu trúc với `ILogger`.  
3. Response lỗi thống nhất `{ "message": "..." }`.

---

## Cách học hiệu quả trong repo này

1. **Đọc file theo thứ tự bài** (không nhảy EF Core trước khi hiểu Controller).  
2. **Mỗi thay đổi nhỏ** → `dotnet build` → chạy lại → thử Swagger.  
3. So sánh với Express trong đầu: “đoạn này tương đương `res.status(404)`”.  
4. Khi xong checklist một bài, nhờ AI/mentor: gõ `bài 3` / `bài 4` để implement tiếp trên project.

### Lệnh debug nhanh

```bash
dotnet build          # compile, xem lỗi
dotnet run            # chạy (nhớ set ASPNETCORE_URLS nếu cần)
```

---

## Thuật ngữ C# nhanh (đủ dùng cho API)

| C# | Ý nghĩa ngắn |
|----|----------------|
| `string?` | string có thể null (nullable) |
| `ActionResult<T>` | trả data + status code |
| `IEnumerable<T>` | tập hợp có thể foreach (giống iterable) |
| `async Task<T>` | async/await như JS |
| `record` / `class` | kiểu dữ liệu |
| `nameof(GetById)` | lấy tên method an toàn lúc refactor |

---

## Tiến độ của bạn

Đánh dấu khi xong:

- [ ] Bài 1 — Pipeline & WeatherForecast  
- [ ] Bài 2 — Todos CRUD  
- [ ] Bài 2 bonus — `/api/todos/done`  
- [ ] Bài 3 — Validation  
- [ ] Bài 4 — EF Core + SQLite  
- [ ] Bài 5 — JWT  
- [ ] Bài 6 — Error handling  

---

*Project: DotnetApiLearn · .NET 8 · Controllers + Swagger*
