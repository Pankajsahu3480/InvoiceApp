using InvoiceApp.Models;

namespace InvoiceApp.Services
{
	public interface IInvoiceService
	{
		InvoiceViewModel Calculate(InvoiceViewModel model);
	}
}
