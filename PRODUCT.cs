using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalesInventoryManagement
{
    public  class PRODUCT
    {
        [Key]
        public int ProductId { get; set; }

        public string ProductName { get; set; }=string .Empty;

        public string Category {  get; set; }=string .Empty;

        public double BuyingPrice { get; set; }

        public double SellingPrice { get; set; }

        public int Quantity { get; set; }

        public ICollection<SalesDetails> SalesDetails { get; set; }=new List<SalesDetails>();
    }
}
