using InvoiceApp.Models;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceApp.Controllers
{
	
	public class InvoiceController : Controller
	{
		private readonly IInvoiceService _invoiceService; 
		private readonly ILogger<InvoiceController> _logger;

		public InvoiceController(IInvoiceService invoiceService, ILogger<InvoiceController> logger)
		{
			_invoiceService = invoiceService;
			_logger = logger;
		}

		[HttpGet]
		public IActionResult Index()
		{
			_logger.LogInformation("Invoice entry page loaded.");
			return View(new InvoiceViewModel());
		}

		
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Submit(InvoiceViewModel model)
		{
			if (model.Items == null || model.Items.Count == 0)
			{
				ModelState.AddModelError(string.Empty, "Please add at least one item before submitting.");
				return View("Index", model);
			}

			
			var calculated = _invoiceService.Calculate(model);

			_logger.LogInformation(
				"Invoice submitted: {ItemCount} items | Grand Total: {GrandTotal}",
				calculated.Items.Count,
				calculated.GrandTotal);

			
			
			

			TempData["SuccessMessage"] = $"Invoice submitted successfully! {calculated.Items.Count} item(s) | Grand Total: ₹{calculated.GrandTotal:N2}";
			return View("Index", calculated);
		}
	}
}
