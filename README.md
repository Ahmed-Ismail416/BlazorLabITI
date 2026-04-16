# BlazorLabITI

A simple Blazor WebAssembly lab project for managing products and categories.

## Features

- Products list page
- Product details page
- Product edit page
- Generic service interface
- Service-layer injection
- Category selection in the edit form

## Project Structure

- `Pages/` - Blazor pages for products and categories
- `Models/` - Product and category models
- `Services/` - In-memory service layer and interfaces
- `Layout/` - Shared layout and navigation
- `wwwroot/` - Static assets

## Run

```bash
dotnet restore
dotnet build
dotnet run
```

## Notes

- The app currently uses in-memory data.
- The repository is configured for GitHub push on the `main` branch.
