using System.ComponentModel.DataAnnotations;

namespace InvoiceApp.Models
{
	public class InvoiceItem
	{
		[Required(ErrorMessage = "Item Code is required.")]
		[StringLength(50, ErrorMessage = "Item Code cannot exceed 50 characters.")]
		[Display(Name = "Item Code")]
		public string ItemCode { get; set; } = string.Empty;

		[Required(ErrorMessage = "Quantity is required.")]
		[Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
		[Display(Name = "Qty")]
		public decimal Qty { get; set; }

		[Required(ErrorMessage = "Price is required.")]
		[Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
		[Display(Name = "Price (₹)")]
		public decimal Price { get; set; }

		[Display(Name = "Subtotal (₹)")]
		public decimal Subtotal { get; set; }  

		[Required(ErrorMessage = "GST % is required.")]
		[Range(0, 100, ErrorMessage = "GST must be between 0 and 100.")]
		[Display(Name = "GST (%)")]
		public decimal Gst { get; set; }

		[Display(Name = "GST Amount (₹)")]
		public decimal GstTotal { get; set; }   

		[Display(Name = "Total (₹)")]
		public decimal Total { get; set; }     
	}
}
