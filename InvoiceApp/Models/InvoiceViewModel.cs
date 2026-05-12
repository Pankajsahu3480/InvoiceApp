namespace InvoiceApp.Models
{
	public class InvoiceViewModel
	{
		public List<InvoiceItem> Items { get; set; } = new();
		public decimal GrandSubtotal { get; set; }
		public decimal GrandGstTotal { get; set; }
		public decimal GrandTotal { get; set; }
	}
}
