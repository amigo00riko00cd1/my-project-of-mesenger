using System.Net.WebSockets;
using messenger.Data;
using messenger.Models;
using messenger.Server;

namespace messenger
{
    internal class Program
    {
        static async Task Main(string[] args)
        {   

            EFDB db = new EFDB();

            db.Database.EnsureCreated();

            WebSocketServer webSocketServer = new WebSocketServer("localhost", 8080);

            webSocketServer.Events.OnClientConnected += (_event) =>
            {
                var client = _event.Client;
                Console.WriteLine($"Client {client.EndPoint.Address}:{client.EndPoint.Port}: connected.");
            };

            webSocketServer.Events.OnClientDisconnected += (_event) =>
            {
                var client = _event.Client;
                Console.WriteLine($"Client {client.EndPoint.Address}:{client.EndPoint.Port}: disconnected.");
            };

            webSocketServer.Events.OnMessageReceived += (_event) =>
            {
                var client = _event.Client;
                var message = _event.Message;
                Console.WriteLine($"Client {client.EndPoint.Address}:{client.EndPoint.Port}:: sent message => {message}");
            };

            await webSocketServer.Start();
        }
    }
}
