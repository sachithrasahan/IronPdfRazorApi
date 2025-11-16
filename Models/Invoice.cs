namespace IronPdfRazorApi.Models
{
    public class Invoice
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime IssuedDate { get; set; }
        public DateTime DueDate { get; set; }
        public Party Seller { get; set; } = new();
        public Party BillTo { get; set; } = new();
        public List<InvoiceItem> Items { get; set; } = new();
        public decimal TotalAmount => Math.Round(Items.Sum(i => i.Quantity * i.UnitPrice), 2);
    }

    public class InvoiceItem
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
    }
}
