using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{

    public class Service
    {
        public string ServiceName { get; set; }
        public decimal Fee { get; set; }

        public Service(string name, decimal fee)
        {
            ServiceName = name;
            Fee = fee;
        }

        public void UpdateFee(decimal NewFee)
        {
            Fee = NewFee;
        }

        public decimal Price => Fee;
    }

}
