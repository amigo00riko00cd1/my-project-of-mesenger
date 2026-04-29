using System;
using System.Collections.Generic;
using System.Text;
using messenger.Models;

namespace messenger.Events
{
    public class EventResources
    {
        public ModelClient? Client { get; set; }
        public List<ModelClient> Clients { get; set; } = new();
        public ModelMessageForServer? Message { get; set; }
    }
}
