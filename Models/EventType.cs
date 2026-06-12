using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CLDV7111_POE_PART_1_EventEase.Models
{
    public class EventType
    {
        public int EventTypeId { get; set; }

        [Required]
        public string Name { get; set; }

        // Navigation
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
