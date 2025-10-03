
using Icetask2CLoud.Models;
using Icetask2CLoud.Services;
using Microsoft.AspNetCore.Mvc;

namespace Icetask2CLoud.Controllers
{
    public class HomeController : Controller
    {
        private readonly TableStorageService _tableService;

        public HomeController(TableStorageService tableService)
        {
            _tableService = tableService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerEntity customer)
        {
            
            customer.PartitionKey = "Customer";
            customer.RowKey = Guid.NewGuid().ToString();

            await _tableService.AddCustomerAsync(customer);

            ViewBag.Message = "Customer saved to Azure Table Storage ✅";
            return View("Index"); 
        }
    }
}