using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

var serverIP = IPAddress.Parse("127.0.0.1");
var serverPort = 45678;
var serverEP = new IPEndPoint(serverIP, serverPort);

var client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
client.Bind(new IPEndPoint(IPAddress.Any, 0));

Console.WriteLine("Mesaj yaz və Enter bas.");

new Thread(() =>
{
    var recvBuffer = new byte[1024];
    EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

    while (true)
    {
        try
        {
            int recvLen = client.ReceiveFrom(recvBuffer, ref remoteEP);
            string receivedMsg = Encoding.UTF8.GetString(recvBuffer, 0, recvLen);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n{receivedMsg}");
            Console.ResetColor();
            Console.Write("> ");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Xəta: {ex.Message}");
        }
    }
})
{ IsBackground = true }.Start();

while (true)
{
    Console.Write("> ");
    var msg = Console.ReadLine() ?? "";
    var data = Encoding.UTF8.GetBytes(msg);
    client.SendTo(data, serverEP);
}
