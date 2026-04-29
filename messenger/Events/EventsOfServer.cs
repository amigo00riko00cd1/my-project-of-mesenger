using System;
using System.Collections.Generic;
using System.Text;
using messenger.Models;

namespace messenger.Events
{
    public class EventsOfServer
    {
        public delegate void EventConnection(EventResources resources);
        public delegate void EventDisconnection(EventResources resources);
        public delegate void EventMessageReceived(EventResources resources);

        public event EventConnection? OnClientConnected;
        public event EventDisconnection? OnClientDisconnected;
        public event EventMessageReceived? OnMessageReceived;


        public void TriggerClientConnected(EventResources resources)
        {
            if (OnClientConnected != null)
            {
                OnClientConnected?.Invoke(resources);
                Console.WriteLine("EVENT (ClientConnected): Trigered!");
            }
        }
        public void TriggerClientDisconnected(EventResources resources)
        {
            if (OnClientDisconnected != null)
            {
                OnClientDisconnected?.Invoke(resources);
                Console.WriteLine("EVENT (ClientDisconnected): Trigered!");
            }
        }
        public void TriggerMessageReceived(EventResources resources)
        {
            if (OnMessageReceived != null)
            {
                OnMessageReceived?.Invoke(resources);
                Console.WriteLine("EVENT (MessageFromClient): Trigered!");
            }
        }
    }
}
