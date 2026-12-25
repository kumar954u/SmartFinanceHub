using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartFinanceHub.Core.DTOs;

namespace SmartFinanceHub.EmiService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmiController : ControllerBase
    {
        [HttpPost("calculate")]
        public IActionResult Calculate(EmiRequest request)
        {
            var monthlyRate = request.Rate / 12 / 100;
            var emi = request.Amount * monthlyRate * (decimal)Math.Pow((double)(1 + monthlyRate), request.Months) 
                /  ((decimal)Math.Pow((double)(1 + monthlyRate), request.Months) - 1);
            var response = new EmiResponce
            {
                MonthlyEmi = Math.Round(emi, 2),
                TotalPayable = Math.Round(emi * request.Months, 2),
            };
            return Ok(response);
        }
    }
}
