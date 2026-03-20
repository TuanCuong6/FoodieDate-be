# Foodie Date Planner - Backend (.NET 8)

## Cấu trúc dự án - Clean Architecture

```
backend/
├── FoodieDatePlanner.API/              # Presentation Layer
│   ├── Controllers/                    # API Controllers
│   ├── Middleware/                     # Custom Middleware
│   └── Program.cs                      # Entry point
│
├── FoodieDatePlanner.Application/      # Application Layer
│   ├── DTOs/                          # Data Transfer Objects
│   ├── Interfaces/                    # Service & Repository Interfaces
│   ├── Services/                      # Business Logic Services
│   ├── Validators/                    # FluentValidation Validators
│   └── Mappings/                      # AutoMapper Profiles
│
├── FoodieDatePlanner.Domain/          # Domain Layer
│   ├── Entities/                      # Domain Entities
│   ├── Enums/                         # Domain Enums
│   └── Exceptions/                    # Domain Exceptions
│
└── FoodieDatePlanner.Infrastructure/  # Infrastructure Layer
    ├── Data/                          # DbContext & Configurations
    │   └── Configurations/            # EF Core Entity Configurations
    └── Repositories/                  # Repository Implementations
```

## Nguyên tắc áp dụng

### SOLID Principles
- **S**ingle Responsibility: Mỗi class chỉ có 1 nhiệm vụ duy nhất
- **O**pen/Closed: Mở cho mở rộng, đóng cho sửa đổi
- **L**iskov Substitution: Interface có thể thay thế implementation
- **I**nterface Segregation: Interface nhỏ gọn, tập trung
- **D**ependency Inversion: Phụ thuộc vào abstraction, không phụ thuộc vào concrete

### Design Patterns
- **Repository Pattern**: Tách biệt data access logic
- **Unit of Work Pattern**: Quản lý transactions
- **Dependency Injection**: Loose coupling giữa các components
- **Factory Pattern**: AutoMapper, Entity creation

## Công nghệ sử dụng

- **.NET 8**: Framework chính
- **Entity Framework Core 8**: ORM
- **MySQL**: Database
- **AutoMapper**: Object mapping
- **FluentValidation**: Validation
- **Swagger**: API Documentation

## Cài đặt và chạy

### Prerequisites
- .NET 8 SDK
- MySQL Server

### Cài đặt dependencies
```bash
cd backend
dotnet restore
```

### Cấu hình database
Cập nhật connection string trong `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=foodie_date;User=root;Password=your_password;"
}
```

### Chạy migrations (nếu có)
```bash
cd FoodieDatePlanner.API
dotnet ef database update
```

### Chạy ứng dụng
```bash
cd FoodieDatePlanner.API
dotnet run
```

API sẽ chạy tại: `http://localhost:5000`
Swagger UI: `http://localhost:5000/swagger`

## API Endpoints

### Areas
- `GET /api/areas?coupleId={id}` - Lấy danh sách khu vực
- `GET /api/areas/{id}` - Lấy chi tiết khu vực
- `POST /api/areas` - Tạo khu vực mới
- `PUT /api/areas/{id}` - Cập nhật khu vực
- `DELETE /api/areas/{id}` - Xóa khu vực

### Restaurants
- `GET /api/restaurants?coupleId={id}&areaId={id}&status={status}` - Lấy danh sách quán ăn
- `GET /api/restaurants/{id}` - Lấy chi tiết quán ăn
- `POST /api/restaurants` - Tạo quán ăn mới
- `PUT /api/restaurants/{id}` - Cập nhật quán ăn
- `DELETE /api/restaurants/{id}` - Xóa quán ăn

## Kiến trúc chi tiết

### Domain Layer
Chứa business entities và business rules, không phụ thuộc vào layer nào khác.

### Application Layer
Chứa business logic, interfaces, DTOs. Phụ thuộc vào Domain layer.

### Infrastructure Layer
Implement các interfaces từ Application layer. Chứa EF Core, Repositories.

### API Layer
Controllers, Middleware, Entry point. Phụ thuộc vào Application và Infrastructure.
