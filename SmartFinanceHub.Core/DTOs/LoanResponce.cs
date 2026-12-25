using System;
using System.Collections.Generic;
using System.Text;

namespace SmartFinanceHub.Core.DTOs
{
    public class LoanResponce
    {
        public bool IsEligible { get; set;  }
        public decimal MaxAllowedEmi { get; set; }
        public decimal NewEmi { get; set; }
        public decimal TotalEmi { get; set; }
    }
}
