# Dự án de03 - ShoppingWeb (ASP.NET Core MVC 8.0)

## Cách chạy local (Docker)
1. Mở Docker Desktop.
2. Chạy lệnh: `docker compose up -d --build`
3. Truy cập: `http://localhost:8080/SanPham`

## Cách deploy (CI/CD)
- Push code hoặc merge Pull Request vào nhánh `main`.
- GitHub Actions tự động build `dotnet publish` và deploy lên hosting Somee qua FTP.