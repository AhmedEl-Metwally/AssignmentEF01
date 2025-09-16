using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    public class JsonEmployee
    {
        public string EmpName { get; set; } = string.Empty;
        public EmpAddress EmpAddress { get; set; } = new EmpAddress();

        public int DepartmentId { get; set; }



    }
}
