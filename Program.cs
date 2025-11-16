using IronPdfRazorApi;
using IronPdfRazorApi.Contracts;
using Razor.Templating.Core;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRazorTemplating();

builder.Services.AddSingleton<IInvoiceFactory, InvoiceFactory>();

var app = builder.Build();

app.MapGet("/generate-pdf", async (IInvoiceFactory invoiceFactory) =>
{
    var invoice = invoiceFactory.Create();

    string html = await RazorTemplateEngine.RenderAsync("Views/InvoiceTemplate.cshtml", invoice);

    var renderer = new ChromePdfRenderer();
    var pdf = renderer.RenderHtmlAsPdf(html);

    return Results.File(
        pdf.BinaryData,
        "application/pdf",
        $"Invoice_{invoice.InvoiceNumber}.pdf"
    );
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.Run();
