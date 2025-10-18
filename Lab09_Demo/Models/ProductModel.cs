using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab09_Demo.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public int ExpirationDate { get; set; }
    }
}