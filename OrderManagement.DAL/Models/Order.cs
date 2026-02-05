using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.DAL.Models
{
    public class Order
    {
        public int Id { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        public string CustomerName { get; set; }
        public ICollection<OrderLine> Lines { get; set; } = new List<OrderLine>();
        public decimal TotalAmount => Lines?.Sum(line => line.Quantity * line.UnitPrice) ?? 0;
    }
}
