/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightOperationManager.Models
{
    public class Flight //tek bir uçuşu temsil eden ana veri kalıbıdır 
    {
        public string FlightNumber {  get; set; }
        public string AircraftType { get; set; }
        public Airport Origin { get; set; }
        public string Destination { get; set; }
        public DateTime ScheduledDepartureTime { get; set; }
        public DateTime ScheduledArrivalTime { get; set; }
        public List<CrewMember> CrewMembers { get;
            set;}
        public string DelayReason { get; set; }
        public string GateNumber { get; set; }
        public int DelayDuration { get; set; }
        public string Status { get; set; }

        public double FuelAmount { get; set; }
        public Flight()
        {
            CrewMembers = new List<CrewMember>();
            DelayReason = string.Empty;
            GateNumber = string.Empty;
        }
        








    }
}*/  using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightOperationManager.Models
{
    public class Flight //tek bir uçuşu temsil eden ana veri kalıbıdır 
    {
        public string FlightNumber { get; set; }
        public string AircraftType { get; set; }
        public Airport Origin { get; set; }
        public string Destination { get; set; }
        public DateTime ScheduledDepartureTime { get; set; }
        public DateTime ScheduledArrivalTime { get; set; }
        public List<CrewMember> CrewMembers
        {
            get;
            set;
        }
        public string DelayReason { get; set; }
        public string GateNumber { get; set; }
        public int DelayDuration { get; set; }
        public string Status { get; set; }

        // 🚨 EKLEMENİZ GEREKEN ÖZELLİK:
        public int DistanceKm { get; set; }

        public double FuelAmount { get; set; }
        public Flight()
        {
            CrewMembers = new List<CrewMember>();
            DelayReason = string.Empty;
            GateNumber = string.Empty;
        }
    }
}