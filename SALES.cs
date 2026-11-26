using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalesInventoryManagement
{
    public  class SALES
    {
        [Key]
        public int SaleId { get; set; }

        public DateTime SaleDate { get; set; }

        public double TotalAmount { get; set; }

        public ICollection<SalesDetails> SalesDetails { get; set; } = new List<SalesDetails>();
    }
}
