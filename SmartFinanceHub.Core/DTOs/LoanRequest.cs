using System;
using System.Collections.Generic;
using System.Text;

namespace SmartFinanceHub.Core.DTOs
{
    public class LoanRequest
    {
        public decimal MonthlyIncome { get; set; }
        public decimal ExistingEmi { get; set; }
        public decimal Amount { get; set; }
        public decimal Rate { get; set; }
        public int Months { get; set; }
    }
}
