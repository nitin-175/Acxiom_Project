using System.Collections.Generic;

namespace Acxion_Nitin.Models
{
    public class CRMReportViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalEmployees { get; set; }
        public List<Customer> RecentCustomers { get; set; }
        public List<Employee> RecentEmployees { get; set; }
    }
}
