using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightOperationManager.Models
{
    public class Pilot : CrewMember //bu inheritance yaptık crewmemberdaki özellikler birkaç sınıfda oratk olduğu için hepsinde aynı kodu yazmakyerine bu şekilde yaptık yeni sadece bu sınıfa ait olan özellikleride aşağıya eklşyorum
    {
        public string LicenseType { get; set; }
        public int FlightHours { get; set; }
        public Pilot() // Bu bir constructor 
        {
            Role = "Pilot";
        }
    }
}
