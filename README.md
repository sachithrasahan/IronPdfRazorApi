# IronPdfRazorApi

A simple .NET 8 Web API that generates PDF documents using **IronPDF** and **Razor (.cshtml) templates**.

This project demonstrates how to:
- Render a Razor view (`.cshtml`) into HTML
- Convert the rendered HTML into a PDF using IronPDF
- Return the PDF as an API response

---

## 📁 Project Structure

- `Controllers/`: Contains the API controller for PDF generation.
- `Views/`: Contains Razor templates used for generating HTML content.
- `Contracts/`: Contains interfaces and models for request/response handling.
- `Models/`: Contains data models used in the application.
- `InvoiceFactory.cs`: Factory class for creating invoice data.
- `Program.cs`: Configures the application and services.
- `IronPdfRazorApi.csproj`: Project file with dependencies.
- `README.md`: Project documentation.

---

## 🚀 Prerequisites

Make sure you have installed:

- **.NET 8 SDK**
- **IronPDF** NuGet package (already included in project)

To install manually:
```bash
dotnet add package IronPdf

```
---

# 🚀 Getting Started

1. Clone the repository:
```bash
git clone <repository-url>
cd IronPdfRazorApi
```

2. Build the project:
```bash
dotnet build
```

3. Run the API:
```bash
dotnet run
```

4. Test the API:
You can use tools like Postman or curl to test the API endpoints.