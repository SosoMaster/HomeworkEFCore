using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthWindDb
{
    [Table("Employees")]
    public class Employee
    {
        [Key]
        public int OrderID { get; set; }

        public string CustomerID { get; set; }
        public int EmployeeID { get; set; }
        public DateTime? OrderDate { get; set; }

        [ForeignKey(nameof(CustomerID))]
        public Customer Customer { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public Employee Employees { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }
        public string LastName { get; set; }
    }
}
