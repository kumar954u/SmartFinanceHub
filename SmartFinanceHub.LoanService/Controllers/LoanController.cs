using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using SmartFinanceHub.Core.DTOs;

namespace SmartFinanceHub.LoanService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        [HttpPost("check-elegibility")]
        public async Task<IActionResult> CheckElegibility(LoanRequest request)
        {

            var httpClient = new HttpClient();
            var emiResponse = await httpClient.PostAsJsonAsync("http://localhost:5135/api/Emi/calculate", new EmiRequest {Amount = request.Amount, Rate = request.Rate, Months = request.Months});
            var emiResult = await emiResponse.Content.ReadFromJsonAsync<EmiResponce>();
            var maxAllowedEmi = request.MonthlyIncome * 0.5m;
            var totalEmi = request.ExistingEmi + emiResult?.MonthlyEmi??0m;

            var isEligible = totalEmi <= maxAllowedEmi;

            return Ok(new LoanResponce
            {
                IsEligible = isEligible,
                MaxAllowedEmi = maxAllowedEmi,
                NewEmi = emiResult?.MonthlyEmi ?? 0m,
                TotalEmi = totalEmi
            });
        }
    }
    }
