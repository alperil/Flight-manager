using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightOperationManager.Models
{
    public class CrewMember
    //aşağıdakilerdin hepsi proprety olarak bilinir bunu yaptık çümkü pilotun da kabin memurunun da sicil no ad ve soyadı vardır.
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Role { get; set; }
    }
}
