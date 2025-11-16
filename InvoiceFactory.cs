using Bogus;
using IronPdfRazorApi.Contracts;
using IronPdfRazorApi.Models;

namespace IronPdfRazorApi
{
    public sealed class InvoiceFactory : IInvoiceFactory
    {
        public Invoice Create()
        {
            var faker = new Faker("en");

            var seller = new Party
            {
                Name = faker.Company.CompanyName(),
                Address = faker.Address.StreetAddress(),
                City = faker.Address.City(),
                State = faker.Address.State(),
                Email = faker.Internet.Email()
            };

            var billTo = new Party
            {
                Name = faker.Company.CompanyName(),
                Address = faker.Address.StreetAddress(),
                City = faker.Address.City(),
                State = faker.Address.State(),
                Email = faker.Internet.Email()
            };

            //var items = new Faker<InvoiceItem>()
            //.RuleFor(i => i.Description, f => f.Commerce.ProductName())
            //.RuleFor(i => i.UnitPrice, f => Math.Round(f.Random.Decimal(100, 800), 2))
            //.RuleFor(i => i.Quantity, f => Math.Round(f.Random.Decimal(1, 10), 2))
            //.Generate(7);

            var items = Enumerable
                .Range(1, 10)
                .Select(i => new InvoiceItem
                {
                    Id = i,
                    Description = faker.Commerce.ProductName(),
                    UnitPrice = Math.Round(faker.Random.Decimal(10, 1000), 2),
                    Quantity = Math.Round(faker.Random.Decimal(1, 10), 2)
                })
                .ToList();

            return new Invoice
            {
                InvoiceNumber = faker.Random.Number(100000, 999999).ToString(),
                IssuedDate = DateTime.Now.AddDays(-faker.Random.Int(1, 10)),
                DueDate = DateTime.Now.AddDays(faker.Random.Int(5, 15)),
                Seller = seller,
                BillTo = billTo,
                Items = items
            };
        }
    }
}
