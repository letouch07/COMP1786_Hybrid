using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace COMP1786_Hybrid.Models
{
    public class Hike
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; } // Changed to DateTime for easier mapping
        public string ParkingAvailable { get; set; } = string.Empty; // Fixes 'ParkingAvailable' error
        public double Length { get; set; }
        public string Difficulty { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CustomField1 { get; set; } = string.Empty;
        public string CustomField2 { get; set; } = string.Empty;
    }
}

