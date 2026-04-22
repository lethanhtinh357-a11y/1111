# Tài liệu dự án: Siêu Thị ZZZ – Hệ thống quản lý siêu thị

---

## 1. Tổng quan dự án

**Tên dự án:** SupermarketManagement – Siêu Thị ZZZ  
**Loại ứng dụng:** Web Application (Monolithic MVC)  
**Ngôn ngữ:** C# / .NET 8  
**Mục tiêu:** Hệ thống quản lý siêu thị tích hợp hai giao diện:
- **Admin Panel** – dành cho nhân viên/quản trị viên nội bộ
- **Customer Portal** – cửa hàng trực tuyến dành cho khách hàng

---

## 2. Công nghệ sử dụng

### Backend
| Thành phần | Chi tiết |
|---|---|
| Framework | ASP.NET Core 8 MVC |
| ORM | Entity Framework Core 8 |
| Authentication | Cookie Authentication (2 scheme riêng biệt) |
| Password Hashing | BCrypt.Net |
| Phân trang | X.PagedList.Mvc.Core |
| Upload ảnh | Cloudinary SDK |
| Thanh toán | VNPay Payment Gateway |

### Frontend
| Thành phần | Chi tiết |
|---|---|
| Admin UI | Bootstrap 4 + jQuery + Font Awesome |
| Customer UI | Bootstrap 5.3.2 + Font Awesome |
| Charts | Chart.js |
| Alerts/Confirm | SweetAlert2 (admin), native (customer) |
| Toast | Toastr.js (admin) |
| Razor Engine | ASP.NET Core Razor Views (.cshtml) |

### Cơ sở dữ liệu
| Thành phần | Chi tiết |
|---|---|
| DBMS | SQL Server Express |
| Database name | `supermarket_db` |
| Connection | `Server=.\SQLEXPRESS;Trusted_Connection=True` |
| Migration tool | EF Core Migrations |

### Dịch vụ bên ngoài
| Dịch vụ | Mục đích |
|---|---|
| Cloudinary | Lưu trữ và phục vụ ảnh sản phẩm trên cloud |
| VNPay Sandbox | Cổng thanh toán trực tuyến |

---

## 3. Kiến trúc hệ thống

```
SupermarketManagement/
├── Controllers/          # Xử lý request, business logic
├── Models/               # Entity models (EF Core)
│   └── ViewModels/       # ViewModel cho từng View
├── Views/                # Razor Views (.cshtml)
│   └── Shared/           # Layout, partial views
├── Data/
│   ├── SupermarketContext.cs   # DbContext
│   └── SeedData.cs             # Dữ liệu mẫu khởi tạo
├── Helpers/              # Utility classes
├── Migrations/           # EF Core migration files
├── wwwroot/              # Static files (CSS, JS, images)
└── appsettings.json      # Cấu hình ứng dụng
```

### Luồng xử lý request

```
Browser → Controller → Service/DbContext → Database
                    ↓
               Razor View → HTML Response
```

### Hai Authentication Scheme

```
Admin/Staff  → Cookie scheme: "Cookies" (CookieAuthenticationDefaults)
Customer     → Cookie scheme: "CustomerScheme"
```

Hai scheme hoạt động độc lập, cho phép admin và khách hàng đăng nhập đồng thời trên cùng trình duyệt mà không xung đột.

---

## 4. Cơ sở dữ liệu – Schema

### Bảng `Users` (Nhân viên/Admin)
| Cột | Kiểu | Mô tả |
|---|---|---|
| UserId | int PK | ID tự tăng |
| Username | nvarchar | Tên đăng nhập (unique) |
| PasswordHash | nvarchar | Mật khẩu đã hash BCrypt |
| FullName | nvarchar? | Họ tên |
| Email | nvarchar? | Email |
| Phone | nvarchar? | Số điện thoại |
| Role | nvarchar? | Admin / Staff / Cashier / Warehouse / Accountant |
| CreatedAt | datetime | Ngày tạo |

### Bảng `Customers` (Khách hàng)
| Cột | Kiểu | Mô tả |
|---|---|---|
| CustomerId | int PK | ID tự tăng |
| CustomerName | nvarchar? | Họ tên |
| Phone | nvarchar? | Số điện thoại |
| Email | nvarchar? | Email |
| Address | nvarchar? | Địa chỉ giao hàng |
| Username | nvarchar? | Tên đăng nhập portal |
| PasswordHash | nvarchar? | Mật khẩu đã hash BCrypt |
| CreatedAt | datetime | Ngày tạo |

### Bảng `Categories` (Danh mục)
| Cột | Kiểu | Mô tả |
|---|---|---|
| CategoryId | int PK | ID tự tăng |
| CategoryName | nvarchar | Tên danh mục |
| Description | nvarchar? | Mô tả |
| CreatedAt | datetime | Ngày tạo |

### Bảng `Suppliers` (Nhà cung cấp)
| Cột | Kiểu | Mô tả |
|---|---|---|
| SupplierId | int PK | ID tự tăng |
| SupplierName | nvarchar | Tên nhà cung cấp |
| ContactName | nvarchar? | Người liên hệ |
| Phone | nvarchar? | Điện thoại |
| Email | nvarchar? | Email |
| Address | nvarchar? | Địa chỉ |
| CreatedAt | datetime | Ngày tạo |

### Bảng `Products` (Sản phẩm)
| Cột | Kiểu | Mô tả |
|---|---|---|
| ProductId | int PK | ID tự tăng |
| ProductName | nvarchar | Tên sản phẩm |
| Barcode | nvarchar? | Mã vạch |
| CategoryId | int? FK | Danh mục |
| SupplierId | int? FK | Nhà cung cấp |
| Price | decimal(10,2) | Giá bán |
| CostPrice | decimal(10,2) | Giá nhập |
| StockQuantity | int | Tồn kho hiện tại |
| ImageUrl | nvarchar? | URL ảnh (Cloudinary) |
| Description | nvarchar? | Mô tả |
| CreatedAt | datetime | Ngày tạo |

### Bảng `Orders` (Đơn hàng)
| Cột | Kiểu | Mô tả |
|---|---|---|
| OrderId | int PK | ID tự tăng |
| OrderDate | datetime | Ngày đặt hàng |
| CustomerId | int? FK | Khách hàng |
| UserId | int? FK | Nhân viên tạo (POS) |
| TotalAmount | decimal(12,2) | Tổng tiền |
| PaymentMethod | nvarchar? | Cash / Transfer / Card / VNPay |
| Status | nvarchar? | Pending / PendingPayment / Completed / Cancelled |

### Bảng `OrderDetails` (Chi tiết đơn hàng)
| Cột | Kiểu | Mô tả |
|---|---|---|
| OrderDetailId | int PK | ID tự tăng |
| OrderId | int FK | Đơn hàng |
| ProductId | int FK | Sản phẩm |
| Quantity | int | Số lượng |
| Price | decimal(10,2) | Đơn giá tại thời điểm mua |
| Total | decimal(12,2) | Thành tiền |

### Bảng `Payments` (Thanh toán)
| Cột | Kiểu | Mô tả |
|---|---|---|
| PaymentId | int PK | ID tự tăng |
| OrderId | int FK | Đơn hàng |
| PaymentDate | datetime | Ngày thanh toán |
| Amount | decimal(12,2) | Số tiền |
| PaymentMethod | nvarchar? | Phương thức |

### Bảng `InventoryLogs` (Nhật ký kho)
| Cột | Kiểu | Mô tả |
|---|---|---|
| LogId | int PK | ID tự tăng |
| ProductId | int FK | Sản phẩm |
| ChangeQuantity | int | Số lượng thay đổi |
| LogType | nvarchar? | Import / Export / Adjust / Sale / Return |
| Note | nvarchar? | Ghi chú |
| CreatedAt | datetime | Thời gian |

### Bảng `Discounts` (Khuyến mãi)
| Cột | Kiểu | Mô tả |
|---|---|---|
| DiscountId | int PK | ID tự tăng |
| DiscountName | nvarchar? | Tên chương trình |
| DiscountPercent | decimal(5,2) | Phần trăm giảm |
| StartDate | datetime | Ngày bắt đầu |
| EndDate | datetime | Ngày kết thúc |
| CreatedAt | datetime | Ngày tạo |

### Bảng `ProductDiscounts` (Sản phẩm áp dụng khuyến mãi)
| Cột | Kiểu | Mô tả |
|---|---|---|
| Id | int PK | ID tự tăng |
| ProductId | int FK | Sản phẩm |
| DiscountId | int FK | Khuyến mãi |

### Quan hệ giữa các bảng

```
Categories  ──< Products >── Suppliers
                   │
         ┌─────────┼──────────┐
         │         │          │
    OrderDetails  InventoryLogs  ProductDiscounts
         │                          │
       Orders                   Discounts
         │
    ┌────┴────┐
 Customers  Users
         │
      Payments
```

---

## 5. Phân quyền hệ thống

### Roles (Admin Panel)
| Role | Quyền hạn |
|---|---|
| Admin | Toàn quyền: quản lý user, sản phẩm, đơn hàng, báo cáo, khuyến mãi, xóa dữ liệu |
| Staff | Xem đơn hàng, xem sản phẩm, quản lý khách hàng |
| Cashier | Truy cập POS bán hàng |
| Warehouse | Quản lý sản phẩm, kho hàng |
| Accountant | Xem báo cáo doanh thu |

### Tài khoản mặc định (Seed Data)
| Username | Password | Role |
|---|---|---|
| admin | Admin@123 | Admin |
| nhanvien1 | Nv@123456 | Staff |
| nhanvien2 | Nv@123456 | Staff |
| ketoan | Kt@123456 | Accountant |

---

## 6. Danh sách Controllers & Routes

### Admin Panel

#### AccountController – `/Account`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Account/Login` | GET | Trang đăng nhập | Public |
| `/Account/Login` | POST | Xử lý đăng nhập | Public |
| `/Account/Logout` | GET | Đăng xuất | Auth |
| `/Account/AccessDenied` | GET | Trang từ chối truy cập | Public |

#### DashboardController – `/Dashboard`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Dashboard` | GET | Trang tổng quan | Auth |

#### ProductController – `/Product`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Product` | GET | Danh sách sản phẩm (phân trang, lọc) | Auth |
| `/Product/Create` | GET | Form thêm sản phẩm | Admin/Warehouse |
| `/Product/Create` | POST | Lưu sản phẩm mới + upload ảnh Cloudinary | Admin/Warehouse |
| `/Product/Edit/{id}` | GET | Form sửa sản phẩm | Admin/Warehouse |
| `/Product/Edit/{id}` | POST | Cập nhật sản phẩm + ảnh | Admin/Warehouse |
| `/Product/Detail/{id}` | GET | Chi tiết sản phẩm + lịch sử kho | Auth |
| `/Product/Delete` | POST | Xóa sản phẩm (AJAX) | Admin |

#### CategoryController – `/Category`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Category` | GET | Danh sách danh mục | Auth |
| `/Category/Create` | GET/POST | Thêm danh mục | Auth |
| `/Category/Edit/{id}` | GET/POST | Sửa danh mục | Auth |
| `/Category/Delete` | POST | Xóa danh mục (không xóa nếu có sản phẩm) | Auth |

#### SupplierController – `/Supplier`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Supplier` | GET | Danh sách nhà cung cấp | Auth |
| `/Supplier/Create` | GET/POST | Thêm nhà cung cấp | Auth |
| `/Supplier/Edit/{id}` | GET/POST | Sửa nhà cung cấp | Auth |
| `/Supplier/Delete` | POST | Xóa (không xóa nếu có sản phẩm) | Auth |

#### CustomerController – `/Customer`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Customer` | GET | Danh sách khách hàng + tìm kiếm | Auth |
| `/Customer/Create` | GET/POST | Thêm khách hàng | Auth |
| `/Customer/Edit/{id}` | GET/POST | Sửa khách hàng | Auth |
| `/Customer/Detail/{id}` | GET | Chi tiết + lịch sử mua hàng | Auth |
| `/Customer/Delete` | POST | Xóa (không xóa nếu có đơn hàng) | Auth |

#### OrderController – `/Order`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Order` | GET | Danh sách đơn hàng (lọc trạng thái, ngày) | Auth |
| `/Order/Detail/{id}` | GET | Chi tiết đơn hàng | Auth |
| `/Order/UpdateStatus` | POST | Cập nhật trạng thái (AJAX) | Admin |
| `/Order/Cancel` | POST | Hủy đơn + hoàn trả tồn kho (AJAX) | Admin |

#### PosController – `/Pos`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Pos` | GET | Giao diện bán hàng POS | Admin/Cashier |
| `/Pos/GetProducts` | GET | Lấy danh sách sản phẩm (AJAX, lọc/tìm) | Admin/Cashier |
| `/Pos/Checkout` | POST | Tạo đơn hàng POS (JSON body) | Admin/Cashier |

#### InventoryController – `/Inventory`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Inventory` | GET | Nhật ký kho (phân trang, lọc) | Admin/Warehouse |
| `/Inventory/Adjust` | GET | Form điều chỉnh kho | Admin/Warehouse |
| `/Inventory/Adjust` | POST | Lưu điều chỉnh kho | Admin/Warehouse |

#### DiscountController – `/Discount`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Discount` | GET | Danh sách khuyến mãi | Admin |
| `/Discount/Create` | GET/POST | Thêm khuyến mãi | Admin |
| `/Discount/Edit/{id}` | GET/POST | Sửa khuyến mãi | Admin |
| `/Discount/GetDiscountProducts/{id}` | GET | Lấy sản phẩm gán/chưa gán (AJAX) | Admin |
| `/Discount/AssignProduct` | POST | Gán sản phẩm vào khuyến mãi (AJAX) | Admin |
| `/Discount/RemoveProduct` | POST | Bỏ gán sản phẩm (AJAX) | Admin |

#### UserController – `/User`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/User` | GET | Danh sách nhân viên | Admin |
| `/User/Create` | GET/POST | Thêm tài khoản | Admin |
| `/User/Edit/{id}` | GET/POST | Sửa tài khoản | Admin |
| `/User/Delete` | POST | Xóa tài khoản (AJAX) | Admin |
| `/User/ResetPassword` | POST | Đặt lại mật khẩu về `Pass@1234` (AJAX) | Admin |

#### ReportController – `/Report`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Report/Revenue` | GET | Báo cáo doanh thu (lọc ngày, nhóm theo ngày/tháng) | Admin |
| `/Report/Inventory` | GET | Báo cáo tồn kho (hàng sắp hết, giá trị kho) | Admin |

---

### Customer Portal

#### CustomerAuthController – `/CustomerAuth`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/CustomerAuth/Login` | GET/POST | Đăng nhập khách hàng | Public |
| `/CustomerAuth/Register` | GET/POST | Đăng ký tài khoản | Public |
| `/CustomerAuth/ForgotPassword` | GET/POST | Quên mật khẩu | Public |
| `/CustomerAuth/Logout` | GET | Đăng xuất | CustomerScheme |

#### ShopController – `/Shop`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Shop` | GET | Trang cửa hàng (lọc danh mục, tìm kiếm, sắp xếp, phân trang) | Public |
| `/Shop/Detail/{id}` | GET | Chi tiết sản phẩm + sản phẩm liên quan | Public |

#### CartController – `/Cart`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Cart` | GET | Xem giỏ hàng | Public |
| `/Cart/Count` | GET | Số lượng item trong giỏ (AJAX badge) | Public |
| `/Cart/Add` | POST | Thêm vào giỏ (hỗ trợ cả AJAX và form submit) | Public |
| `/Cart/Update` | POST | Cập nhật số lượng | Public |
| `/Cart/Remove` | POST | Xóa sản phẩm khỏi giỏ | Public |
| `/Cart/Clear` | POST | Xóa toàn bộ giỏ hàng | Public |

#### CheckoutController – `/Checkout`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Checkout` | GET | Trang thanh toán | CustomerScheme |
| `/Checkout/PlaceOrder` | POST | Đặt hàng (tạo Order + trừ kho) | CustomerScheme |
| `/Checkout/VnPayReturn` | GET | Callback từ VNPay | Public |
| `/Checkout/Success/{id}` | GET | Trang đặt hàng thành công | Public |

#### MyOrdersController – `/MyOrders`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/MyOrders` | GET | Lịch sử đơn hàng của khách | CustomerScheme |
| `/MyOrders/Detail/{id}` | GET | Chi tiết đơn hàng | CustomerScheme |
| `/MyOrders/Cancel/{id}` | POST | Hủy đơn hàng + hoàn trả kho | CustomerScheme |

#### ProfileController – `/Profile`
| Route | Method | Mô tả | Auth |
|---|---|---|---|
| `/Profile` | GET/POST | Xem/cập nhật thông tin cá nhân | CustomerScheme |
| `/Profile/ChangePassword` | GET/POST | Đổi mật khẩu | CustomerScheme |

---

## 7. Helpers

### PasswordHelper
Sử dụng thư viện `BCrypt.Net` để hash và verify mật khẩu.
```csharp
PasswordHelper.Hash("password")    // → bcrypt hash
PasswordHelper.Verify("password", hash)  // → bool
```

### VnPayHelper
Tích hợp VNPay Payment Gateway v2.1.0:
- `CreatePaymentUrl(orderId, amount, orderInfo, returnUrl, ipAddr)` – tạo URL redirect sang VNPay
- `ValidateCallback(queryCollection)` – xác thực chữ ký HMAC-SHA512 từ callback

### PaginationHelper
Wrapper cho `X.PagedList` với page size mặc định = 10.

---

## 8. Luồng nghiệp vụ chính

### Luồng bán hàng POS
```
Nhân viên → Tìm sản phẩm (barcode/tên) → Thêm vào giỏ
→ Chọn khách hàng (tùy chọn) → Chọn phương thức thanh toán
→ POST /Pos/Checkout → Tạo Order (Status=Completed)
→ Trừ StockQuantity → Ghi InventoryLog (Export)
→ Tạo Payment → In hóa đơn
```

### Luồng mua hàng online
```
Khách hàng → Duyệt Shop → Thêm vào giỏ (Session)
→ Đăng nhập (CustomerScheme) → Checkout
→ Chọn phương thức: Cash/Transfer/Card → Đặt hàng (Status=Pending)
                   hoặc VNPay → Redirect VNPay → Callback → Status=Completed
→ Trừ StockQuantity → Ghi InventoryLog (Sale)
→ Trang Success
```

### Luồng hủy đơn hàng
```
Admin/Khách hàng → Hủy đơn
→ Status = Cancelled
→ Hoàn trả StockQuantity cho từng sản phẩm
→ Ghi InventoryLog (Adjust/Return)
```

### Luồng upload ảnh sản phẩm
```
Admin → Chọn file ảnh → POST /Product/Create hoặc /Product/Edit
→ ICloudinaryService.UploadImageAsync(file)
→ Validate: jpg/jpeg/png/webp, tối đa 2MB
→ Upload lên Cloudinary → Nhận URL
→ Lưu URL vào Product.ImageUrl
```

---

## 9. Cấu hình (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=supermarket_db;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Cloudinary": {
    "CloudName": "...",
    "ApiKey": "...",
    "ApiSecret": "..."
  },
  "VnPay": {
    "TmnCode": "...",
    "HashSecret": "...",
    "PaymentUrl": "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html",
    "ReturnUrl": "https://localhost:{port}/Checkout/VnPayReturn"
  }
}
```

---

## 10. Dữ liệu mẫu (Seed Data)

Khi khởi động lần đầu, hệ thống tự động seed:
- **4 tài khoản** nhân viên (Admin, Staff x2, Accountant)
- **8 nhà cung cấp** (Vinamilk, Masan, Acecook, Unilever, Kinh Đô, TH, Nestle, VinEco)
- **12 danh mục** sản phẩm
- **~62 sản phẩm** đa dạng với ảnh placeholder từ placehold.co
- **Chương trình khuyến mãi** mẫu

---

## 11. Hướng dẫn cài đặt & chạy

### Yêu cầu
- .NET 8 SDK
- SQL Server Express
- Visual Studio 2022 hoặc VS Code

### Các bước

```bash
# 1. Clone dự án
git clone <repo-url>

# 2. Cập nhật connection string trong appsettings.json nếu cần

# 3. Chạy migration tạo database
dotnet ef database update

# 4. Chạy ứng dụng
dotnet run
```

Ứng dụng sẽ tự động seed dữ liệu mẫu khi database trống.

### Truy cập
- Admin Panel: `https://localhost:{port}/Account/Login`
- Customer Portal: `https://localhost:{port}/Shop`

---

## 12. Bảo mật

- Mật khẩu hash bằng BCrypt (cost factor mặc định)
- Anti-Forgery Token trên tất cả form POST
- AJAX delete dùng `RequestVerificationToken` header
- Phân quyền theo Role với `[Authorize(Roles = "...")]`
- Hai authentication scheme độc lập (admin vs customer)
- Không lưu mật khẩu dạng plain text ở bất kỳ đâu
- VNPay callback xác thực chữ ký HMAC-SHA512
- Validate file upload: chỉ chấp nhận jpg/jpeg/png/webp, tối đa 2MB
