using SV22T1020696.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020696.Models.Sales
{
    public class OrderDetailPageViewModel
    {
        public OrderViewInfo? Order { get; set; }
        public List<OrderDetailViewInfo> Details { get; set; } = new List<OrderDetailViewInfo>();
    }
}
