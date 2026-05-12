using InvoiceApp.Models;

namespace InvoiceApp.Services
{
	
	public class InvoiceService : IInvoiceService
	{
		
		public InvoiceViewModel Calculate(InvoiceViewModel model)
		{
			if (model?.Items == null || model.Items.Count == 0)
				return model ?? new InvoiceViewModel();

			foreach (var item in model.Items)
			{
				item.Subtotal = Math.Round(item.Qty * item.Price, 2);
				item.GstTotal = Math.Round((item.Subtotal * item.Gst) / 100, 2);
				item.Total = Math.Round(item.Subtotal + item.GstTotal, 2);
			}

			model.GrandSubtotal = model.Items.Sum(i => i.Subtotal);
			model.GrandGstTotal = model.Items.Sum(i => i.GstTotal);
			model.GrandTotal = model.Items.Sum(i => i.Total);

			return model;
		}
	}
}
