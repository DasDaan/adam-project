# Adam Xiang's Hotel

![Adam Xiang's Hotel](wwwroot/images/adam.png)

A comprehensive, premium ASP.NET Core MVC application built to manage **Adam Xiang's Hotel** in Amsterdam. This project demonstrates a fully functional hotel management system with a luxurious, modern frontend design utilizing glassmorphism, responsive CSS, and engaging animations.

## 🌟 Key Features

### Premium User Interface

- **Dark Luxury Theme**: A custom design system emphasizing dark backgrounds (`#0a0a0f`), glassmorphism cards (`backdrop-filter: blur`), and gold gradient accents.
- **Responsive Layout**: Fully responsive grid system adapting perfectly from desktop screens down to mobile devices.
- **Micro-Animations**: Scroll-triggered animations, hover effects on room cards, and floating, auto-dismissing notification alerts.
- **Adam Xiang Branding**: Distinctive branding focused on the founder, featuring a dedicated _About_ page and prominent layout imagery.

### Core Functionality

- **Room Management (CRUD)**:
  - Create, read, update, and delete rooms.
  - Complete with details like name, description, room type (Standard, Deluxe, Suite, Penthouse), max guests, and dynamic price calculation.
  - **Protection**: A room cannot be deleted if there are still active bookings attached to it.
- **Booking Management (CRUD)**:
  - Complex reservation system tying a `Guest` to a specific `Room`.
  - **Validation logic**: Prevents double-booking a room on overlapping dates.
  - **Date Logic**: Ensures check-out dates must fall after check-in dates, and reservations cannot be made in the past.
  - **Capacity Checks**: Prevents booking a room if the number of guests exceeds the room's maximum capacity.
  - **Financials**: Automatically calculates the `TotalPrice` based on the duration of the stay and the room's `PricePerNight`.
- **Seeded Demo Data**: Includes 6 unique, luxurious pre-configured rooms with rich AI-generated imagery.

---

## 🛠️ Stack & Technologies

- **Framework**: ASP.NET Core MVC (.NET 9.0)
- **Database**: Microsoft SQL Server (LocalDB)
- **ORM**: Entity Framework Core 9.0
- **Frontend**:
  - HTML5 / CSS3 / JavaScript (Vanilla)
  - Custom Vanilla CSS Design System
  - Bootstrap 5 (for grid and utilities)
  - FontAwesome (Icons)
  - Google Fonts (Inter, Playfair Display)

---

## 📁 Project Structure

```text
C:\bit-academy\projecten\adam-project\
│
├── Controllers/
│   ├── HomeController.cs        # Handles landing page, about page, and privacy policy
│   ├── RoomsController.cs       # Handles Room CRUD operations & validation
│   └── BookingsController.cs    # Handles Booking CRUD operations & overlap prevention
│
├── Models/
│   ├── Room.cs                  # Room entity with data annotations
│   ├── RoomType.cs              # Enum defining room tiers
│   └── Booking.cs               # Booking entity linking guests to rooms
│
├── Data/
│   └── ApplicationDbContext.cs  # EF Core context. Contains seed data for the 6 demo rooms
│
├── Views/
│   ├── Home/                    # Landing, About, Privacy views
│   ├── Rooms/                   # Room management views (Index, Create, Edit, Delete, Details)
│   ├── Bookings/                # Booking management views (Index, Create, Edit, Delete, Details)
│   └── Shared/
│       └── _Layout.cshtml       # Global dark-themed navbar, footer, and alert overlays
│
├── wwwroot/
│   ├── css/
│   │   └── site.css             # Main stylesheet defining CSS variables, layouts, and animations
│   ├── images/
│   │   ├── adam.png             # The founder's portrait
│   │   └── rooms/               # Seeded AI-generated luxury room imagery
│   └── js/
│       └── site.js              # Scroll triggers, dismissible alerts, and smooth scrolling
│
├── Properties/
│   └── launchSettings.json      # Launch configuration (Ports: 5241 / 5003)
│
├── Program.cs                   # Application entry point, DB context registration, Routing
└── appsettings.json             # DB Connection strings
```

---

## 🚀 How to Run the Application Locally

### Prerequisites

1. [.NET 9.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0) installed.
2. [Visual Studio 2022](https://visualstudio.microsoft.com/) or a command-line environment configured for .NET.
3. [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb?view=sql-server-ver16) (installs alongside Visual Studio Database workloads).

### Steps

1. **Clone the repository** (or download the source code):

   ```bash
   git clone https://github.com/DasDaan/adam-project.git
   cd adam-project
   ```

2. **Restore NuGet Packages**:

   ```bash
   dotnet restore
   ```

3. **Apply Database Migrations**:
   This step builds the `AdamHotel` database in your LocalDB instance and applies the 6 seeded demo rooms.

   ```bash
   dotnet ef database update
   ```

   _(Note: if `dotnet ef` is not recognized, run `dotnet tool install --global dotnet-ef` first)_

4. **Run the Application**:

   ```bash
   dotnet run
   ```

   Alternatively, open the project in Visual Studio 2022 and click the green **Start Debugging** (play) button.

5. **View the website**:
   Ctrl + Click the `http://localhost:<port>` link in your terminal to view the hotel website in your browser!

---

## 📝 Assignment Requirements Fulfilled

This project was built following strict requirements. All core criteria have been successfully implemented:

- [x] ASP.NET Core MVC architecture
- [x] Entity Framework Core & SQL Server packages configured
- [x] Conventional Routing configured with lowercase URLs
- [x] `Room` Model (Id, Name) + Custom additions (Price, Capacity, Image).
- [x] Database Configuration via `appsettings.Development.json`
- [x] EF Core Migrations applied
- [x] Complete CRUD functionality for both Controllers (Rooms, Bookings)
- [x] Layout setup with navigation links
- [x] Frontend / Backend Validation (Data Annotations)
- [x] Advanced validation: Prevent double-bookings
- [x] Advanced validation: Prevent room deletion if bookings exist
- [x] Public-facing website pages (Home, About) completed
- [x] Strict adherence to English naming conventions

---

### Author

Developed by the **Developer** for the **Opdrachtgever** (Daan), featuring the visionary **Adam Xiang**.
