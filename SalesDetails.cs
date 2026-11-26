using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Permissions;
using System.Text;

namespace SalesInventoryManagement
{
    public  class SalesDetails
    {
        [Key]
        public int SalesDetailsCode { get; set; }

        public int SalesId { get; set; }
        public SALES?sales {  get; set; }

        public int ProductId { get; set; }
        public PRODUCT?Product { get; set; }

        public int Quantity { get; set; }

        public double UnitPrice {  get; set; }
    }
}
