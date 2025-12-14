using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightOperationManager.Models
{
    public class Airport // Görevi sadece birbiriyle ilgili 3 özelliği birr arada tutması için havalanı kodu şehir ve tam ad 
    {
        public string Code {  get; set; }
        public string City { get; set; }
        public string Name { get; set; }
    }
}
