using IronPdfRazorApi.Models;

namespace IronPdfRazorApi.Contracts
{
    public interface IInvoiceFactory
    {
        Invoice Create();
    }
}
