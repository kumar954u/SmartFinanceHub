using System;
using System.Collections.Generic;
using System.Text;

namespace SmartFinanceHub.Core.DTOs
{
    public class EmiRequest
    {
        public decimal Amount { get; set; }
        public decimal Rate { get; set; }
        public int Months { get; set; }
    }
}
