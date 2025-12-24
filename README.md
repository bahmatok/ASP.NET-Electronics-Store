# Description

An electronics e-commerce web application built with ASP.NET Core 8.0, featuring a RESTful API, MVC web interface, and Keycloak authentication.

## Technology Stack

- **.NET 8.0** - Framework
- **ASP.NET Core** - Web framework
- **Entity Framework Core 9.0** - ORM
- **SQLite** - Database
- **Keycloak** - Identity and access management
- **Redis** - Caching
- **Serilog** - Logging
- **Swagger/OpenAPI** - API documentation

## Project Structure

The solution consists of four main projects:

- **WEB_353503_BAHMAT.API** - RESTful Web API with JWT authentication
- **WEB_353503_BAHMAT.UI** - ASP.NET Core MVC web application with OpenID Connect authentication
- **WEB_353503_BAHMAT.Domain** - Domain entities and models
- **WEB_353503_BAHMAT.Tests** - Unit tests

## Features

- **Product Management**: Categories and electronics products with images
- **Shopping Cart**: Session-based shopping cart functionality
- **Authentication & Authorization**: Keycloak integration for user authentication and role-based access control
- **Admin Area**: Protected admin section for managing products and categories
- **Caching**: Redis caching support for improved performance
- **Logging**: Serilog integration for application logging
- **Database**: SQLite database with Entity Framework Core migrations

## Project Architecture

- **Domain Layer**: Contains entities (Electronics, Category, Cart, CartItem) and models
- **API Layer**: RESTful endpoints with JWT authentication, caching, and database operations
- **UI Layer**: MVC application with Razor views, authentication, and session management
- **Tests Layer**: Unit tests for services and controllers

## Key Components

### API Endpoints
- Categories management
- Electronics products management
- JWT-based authentication

### UI Controllers
- HomeController - Product listing and details
- ProductController - Product management
- CartController - Shopping cart operations
- AccountController - User authentication
- AdminController - Admin area management

### Services
- CategoryService - Category business logic
- ElectronicsService - Product business logic
- CartService - Shopping cart operations
- FileService - Image upload and management

