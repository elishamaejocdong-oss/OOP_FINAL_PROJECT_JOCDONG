using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
    public class SaleRecord
    {
        public DateTime Date { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }

        public SaleRecord(DateTime date, string item, int qty, decimal total)
        {
            Date = date;
            Item = item;
            Quantity = qty;
            TotalAmount = total;
        }
    }

}
