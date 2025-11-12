using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.Models
{
    public class EventItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Category { get; set; }        // e.g. "Sports", "Health", "Meetings"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; } = 0;     // higher = more featured
        public HashSet<string> Tags { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public override string ToString()
        {
            return $"{StartDate:yyyy-MM-dd} - {Title} ({Category})";
        }
    }
}
