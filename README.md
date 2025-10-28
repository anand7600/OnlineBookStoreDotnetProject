# 📚 BookStore Web Application

## Project Description

This is a modern web-based bookstore application built using ASP.NET Core MVC. The application provides a user-friendly interface for browsing and purchasing books online, with features including:

- 📖 Book browsing with search functionality
- 🛒 Shopping cart system
- 👤 User authentication (login/signup)
- 🔍 Search functionality for books and authors
- 💳 Checkout process with order management
- 📱 Responsive design using Bootstrap

## Installation Steps

### Prerequisites

1. [.NET SDK 9.0](https://dotnet.microsoft.com/download) or later
2. Visual Studio 2022 or VS Code
3. Git (for cloning the repository)

### Setup Instructions

1. Clone the repository:
   ```bash
   git clone https://github.com/anand7600/OnlineBookStoreDotnetProject.git
   cd OnlineBookStoreDotnetProject
   ```

2. Restore the NuGet packages:
   ```bash
   dotnet restore
   ```

3. Build the project:
   ```bash
   dotnet build
   ```

## How to Run the Project

1. Navigate to the project directory:
   ```bash
   cd OnlineBookStoreDotnetProject
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. Open your web browser and visit:
   ```
   https://localhost:5001
   or
   http://localhost:5000
   ```

## Project Structure

- `Controllers/`: Contains all MVC controllers
  - `HomeController.cs`: Handles main pages and search
  - `AccountController.cs`: Manages user authentication
  - `CartController.cs`: Handles shopping cart operations
  - `BooksController.cs`: Manages book-related operations

- `Models/`: Contains data models
  - `Book.cs`: Book entity model
  - `Author.cs`: Author entity model
  - `User.cs`: User model for authentication
  - `CartItem.cs`: Shopping cart item model

- `Views/`: Contains all view templates
  - `Home/`: Main pages
  - `Account/`: Login/Signup pages
  - `Cart/`: Shopping cart views
  - `Shared/`: Layout and partial views

- `Services/`: Contains business logic
  - `BookService.cs`: Book management service
  - `UserService.cs`: User authentication service

- `wwwroot/`: Static files (CSS, JavaScript, Images)
  - `css/`: Stylesheets
  - `js/`: JavaScript files
  - `images/`: Image assets

## Features

- **Book Browsing**: Users can browse through available books with details like title, author, price, and cover image.
- **Search Functionality**: Search books by title or author name.
- **Shopping Cart**: Add/remove books, update quantities, and proceed to checkout.
- **User Authentication**: Secure login and signup system.
- **Responsive Design**: Mobile-friendly interface using Bootstrap.
- **Session Management**: Maintains shopping cart state across sessions.

## Technologies Used

- ASP.NET Core MVC (.NET 9.0)
- C# for backend logic
- Bootstrap 5.3 for frontend styling
- Bootstrap Icons for UI elements
- Session-based authentication
- JSON serialization for cart storage