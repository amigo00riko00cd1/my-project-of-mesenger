using System;
using System.Collections.Generic;
using System.Text;

namespace messenger.DBModels
{
    internal class ChatUser
    {
        public int ChatId { get; set; }
        public Chat Chat { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
