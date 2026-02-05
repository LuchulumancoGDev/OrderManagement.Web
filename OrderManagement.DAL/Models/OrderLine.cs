using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.DAL.Models
{
    public class OrderLine
    {
        public int Id { get; set; }
        [ForeignKey(nameof(OrderId))]
        public int OrderId { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Range(1,999)]
        public int Quantity { get; set; }
        [Range(0.01, 10000.00)]
        public decimal UnitPrice { get; set; }

        public Order Order { get; set; }
    }
}
