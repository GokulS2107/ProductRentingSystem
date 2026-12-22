# 🏠 RentIt — Product Renting System

A full-featured **ASP.NET Core 8 MVC** web application that connects **product owners** with **customers** who want to rent items — electronics, furniture, vehicles, sports gear, tools, and party equipment.

Built with **MongoDB**, **Bootstrap 5**, and cookie-based authentication with **role-based access control** (Customer / Owner / Admin).

---

## ✨ Features

### 👤 Customer
- 🔍 Browse, search and filter products by category & price
- 📅 Book rentals with live price calculation
- 💳 Pay via Card, UPI, PayPal, or Cash on Delivery
- ❤️ Save products to a Wishlist
- ⭐ Write reviews after completed rentals
- 🧾 View rental history & payment records
- 🔐 Register, login, and reset forgotten passwords

### 🏪 Owner
- 📦 Add, edit and delete products (with image upload)
- 📥 Receive and approve/reject rental requests
- ✅ Mark rentals as completed
- 💰 Track earnings and payment history
- 📊 Owner dashboard with real-time stats
- 🕒 Approval workflow (admin must approve new owners)

### 🛡️ Admin
- 👥 Manage customers (activate / deactivate)
- 🏪 Approve or reject new owner accounts
- 📦 Approve or delete products submitted by owners
- 📅 View all rentals and payments
- 🏷️ Manage product categories
- 📈 Reports & analytics dashboard

### 🔧 Technical
- Full **MongoDB** integration with typed collections
- **Cookie authentication** + `[Authorize]` role-based policies
- **BCrypt** password hashing
- **Bootstrap 5** + Bootstrap Icons for a modern UI
- Client-side validation (jQuery Unobtrusive + custom rules)
- Forgot / reset password flow with expiring tokens
- Clean MVC separation (Controllers → Services → MongoDB)
- Auto-seeded demo data on first run

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| **Framework** | ASP.NET Core 8 MVC |
| **Database** | MongoDB 6+ (via `MongoDB.Driver`) |
| **Authentication** | ASP.NET Core Cookie Auth |
| **Password Hashing** | BCrypt.Net-Next |
| **Frontend** | Bootstrap 5.3, Bootstrap Icons 1.11 |
| **Client Validation** | jQuery Unobtrusive Validation |
| **Logging** | Built-in ASP.NET Core logging |

---

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [MongoDB Community Server](https://www.mongodb.com/try/download/community) 6.0+
- (Optional) [MongoDB Compass](https://www.mongodb.com/products/compass) for GUI management
- (Optional) [Visual Studio 2022](https://visualstudio.microsoft.com/) 17.8+

---

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/YOUR_USERNAME/ProductRentingSystem.git
cd ProductRentingSystem
```

### 2. Start MongoDB

```bash
# Windows
net start MongoDB

# macOS
brew services start mongodb-community

# Linux
sudo systemctl start mongod

# Docker (any OS)
docker run -d --name rentit-mongo -p 27017:27017 mongo:7
```

### 3. Configure the database

The connection string is in **`appsettings.json`**:

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "ProductRentingDB"
  }
}
```

### 4. Restore & build

```bash
dotnet restore
dotnet build
```

### 5. Run the application

```bash
dotnet run
```

Or with a fixed port:

```bash
dotnet run --urls "https://localhost:5001;http://localhost:5000"
```

Then open **https://localhost:5001** in your browser.

> 🧪 **First run** automatically seeds 3 demo users, 6 categories, and 6 sample products.

---

## 🔑 Demo Accounts

| Role | Email | Password |
|------|-------|----------|
| 🛡️ **Admin** | `admin@rentit.com` | `Admin@123` |
| 🏪 **Owner** | `owner@rentit.com` | `Owner@123` |
| 👤 **Customer** | `customer@rentit.com` | `Customer@123` |

---

## 📁 Project Structure

```
ProductRentingSystem/
├── ProductRentingSystem.sln
├── README.md
├── .gitignore
├── LICENSE
└── ProductRentingSystem/
    ├── Controllers/
    │   ├── AccountController.cs
    │   ├── AdminController.cs
    │   ├── CustomerController.cs
    │   ├── HomeController.cs
    │   ├── OwnerController.cs
    │   ├── PaymentController.cs
    │   ├── ProductController.cs
    │   ├── RentalController.cs
    │   └── ReviewController.cs
    ├── Models/
    │   ├── ApplicationUser.cs
    │   ├── Product.cs
    │   ├── Category.cs
    │   ├── Rental.cs
    │   ├── Payment.cs
    │   ├── Review.cs
    │   ├── Wishlist.cs
    │   ├── Notification.cs
    │   ├── Address.cs
    │   └── PasswordResetToken.cs
    ├── ViewModels/
    │   ├── LoginViewModel.cs
    │   ├── RegisterViewModel.cs
    │   ├── ProductViewModel.cs
    │   ├── RentalViewModel.cs
    │   ├── CheckoutViewModel.cs
    │   ├── DashboardViewModel.cs
    │   └── ForgotPasswordViewModel.cs
    ├── Data/
    │   ├── ApplicationDbContext.cs
    │   └── DbInitializer.cs
    ├── Services/
    │   ├── IProductService.cs / ProductService.cs
    │   ├── IRentalService.cs / RentalService.cs
    │   ├── IPaymentService.cs / PaymentService.cs
    │   ├── NotificationService.cs
    │   └── UserService.cs
    ├── Views/
    │   ├── Account/
    │   ├── Admin/
    │   ├── Customer/
    │   ├── Home/
    │   ├── Owner/
    │   ├── Product/
    │   ├── Rental/
    │   └── Shared/
    ├── wwwroot/
    │   ├── css/ (style.css, customer.css, owner.css, admin.css)
    │   ├── js/  (main.js, booking.js, validation.js)
    │   ├── images/
    │   └── uploads/products/
    ├── appsettings.json
    ├── Program.cs
    └── ProductRentingSystem.csproj
```

---

## 🔄 Rental Workflow

```
Customer books a product
         │
         ▼
   Rental: Pending
         │
         ▼
Customer pays (Card / UPI / PayPal / Cash)
         │
         ▼
Owner approves request  ───►  Rejected
         │
         ▼
   Rental: Approved
         │
         ▼
Owner marks Completed
         │
         ▼
   Rental: Completed
         │
         ▼
Customer leaves a review ⭐
```

---

## 🗄️ MongoDB Collections

| Collection | Purpose |
|------------|---------|
| `Users` | Customers, Owners, Admins (bcrypt password hashes) |
| `Products` | Rental items with pricing, stock, images |
| `Categories` | Product categories |
| `Rentals` | Booking records with status lifecycle |
| `Payments` | Payment transactions linked to rentals |
| `Reviews` | Product reviews with star ratings |
| `Wishlists` | Customer's saved products |
| `Notifications` | In-app notifications |
| `PasswordResetTokens` | Single-use expiring reset tokens |

---

## 🔒 Security Highlights

| Concern | Implementation |
|---------|----------------|
| **Password storage** | BCrypt with automatic salting |
| **Auth** | Cookie auth + role claims |
| **CSRF** | `[ValidateAntiForgeryToken]` on POST actions |
| **Password reset** | 64-char random token, 1-hour expiry, single-use |
| **Email enumeration** | Forgot-password always returns the same message |
| **Authorization** | `[Authorize(Roles = "...")]` on controllers |
| **Input validation** | Data annotations + client-side jQuery validation |

---

## 🧪 Testing the App

### As a Customer
1. Login as `customer@rentit.com` / `Customer@123`
2. **Browse Products** → pick a product → **Rent Now**
3. Pick dates → **Continue to Payment** → pay with `4242 4242 4242 4242`
4. See **Payment Success**

### As an Owner
1. Login as `owner@rentit.com` / `Owner@123`
2. **Rental Requests** → **Approve** the rental
3. **My Products** → add a new product
4. **Earnings** → see payment history

### As an Admin
1. Login as `admin@rentit.com` / `Admin@123`
2. **Manage Products** → approve pending products
3. **Manage Owners** → approve pending owner accounts
4. **Manage Categories** → add new categories
5. **Reports** → view analytics

### Forgot Password Flow
1. Go to `/Account/ForgotPassword`
2. Enter `customer@rentit.com`
3. **Check the terminal** — the reset link is printed there (demo mode)
4. Copy → paste in browser → set new password → login

---

## 📦 Build & Publish

```bash
# Build
dotnet build -c Release

# Publish to a folder
dotnet publish -c Release -o ./publish

# Run published version
dotnet ./publish/ProductRentingSystem.dll
```

### Deploying to Production

1. Use a **MongoDB Atlas** cluster (free tier is fine)
2. Update `appsettings.json`:

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb+srv://user:pass@cluster.mongodb.net/?retryWrites=true&w=majority",
    "DatabaseName": "ProductRentingDB"
  }
}
```

3. Deploy the `./publish` folder to **Azure App Service**, **IIS**, or any .NET-capable host.

---

## 🐛 Troubleshooting

| Problem | Fix |
|---------|-----|
| `Unable to connect to MongoDB` | Ensure MongoDB is running: `mongosh --eval "db.runCommand({ping:1})"` |
| `You must install or update .NET` | Install the .NET 8 SDK from https://dotnet.microsoft.com |
| `Port 5001 already in use` | Run with `--urls "https://localhost:5500;http://localhost:5501"` |
| `The layout view '_CustomerLayout' could not be located` | Confirm `Views/Shared/_CustomerLayout.cshtml` exists |
| `The name 'media' does not exist` in Razor view | Escape `@media` as `@@media` inside `.cshtml` files |
| Login fails after seeding | Drop the DB in Compass and restart the app |
| `CS0101: namespace already contains a definition` | Delete duplicate interface files — interfaces live inside the implementation files |

---

## 🤝 Contributing

1. Fork the repo
2. Create a branch: `git checkout -b feature/amazing-feature`
3. Commit: `git commit -m "Add amazing feature"`
4. Push: `git push origin feature/amazing-feature`
5. Open a Pull Request

---

## 🙏 Acknowledgments

- [ASP.NET Core](https://learn.microsoft.com/aspnet/core/)
- [MongoDB .NET Driver](https://www.mongodb.com/docs/drivers/csharp/)
- [Bootstrap 5](https://getbootstrap.com/)
- [Bootstrap Icons](https://icons.getbootstrap.com/)
- [BCrypt.Net](https://github.com/BcryptNet/bcrypt.net)

---

<p align="center">
  <strong>⭐ If you found this project helpful, give it a star!</strong>
</p>
```

---

That's it — **single file**, copy everything between the code fences into `README.md` and push to GitHub. It'll render beautifully with all the sections, tables, emojis, and code blocks ready to impress. 🚀
