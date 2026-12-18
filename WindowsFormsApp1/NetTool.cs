using System;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace knockSharp
{
    public class NetTool
    {
        public static void Knocking(string ip, string[] ports, bool udp)
        {
            foreach (var item in ports)
                Knock(ip, item, udp);
        }

        public static void Knocking(string ip, string port, bool udp)
        {
            Knock(ip, port, udp);
        }

        private static void Knock(string ip, string port, bool udp)// простукивание протов
        {
            if (udp) // Если поле UDP True
                KnockUDP(ip, port);
            else
                KnockTCP(ip, port);
        }

        private static void KnockUDP(string ip, string port) // Отправка покетов по UDP
        {
            using (var client = new UdpClient())
            {
                byte[] data = new byte[] { 1 }; // Любой 1 байт полезной нагрузки
                client.Send(data, data.Length, ip, int.Parse(port));
            }

        }
        private static void KnockTCP(string ip, string port) // Отправка покетов по TCP
        {
            using (var client = new TcpClient())
            {
                client.ConnectAsync(ip, Int32.Parse(port)).Wait(100);
            }
        }

        public async static Task<IPStatus> Ping(string address)
        {
            var reply = await PingHostAsyc(address);
            return reply;
        }

        private static async Task<IPStatus> PingHostAsyc(string host, int timeout = 2000)
        {
            using (var ping = new Ping())
            {
                try
                {
                    PingReply reply = await ping.SendPingAsync(host, timeout);
                    return reply.Status;
                }
                catch
                {
                    return IPStatus.Unknown;
                }
            }
        }

        public static (bool IsConnect, SocketError Error) CheckPort(string host, int port, int timeout = 2000)
        {
            using (var client = new TcpClient())
            {
                try
                {
                    client.ConnectAsync(host, port).Wait(timeout);
                    if (client.Connected)
                        return (client.Connected, SocketError.Success);
                    else
                        return (false, SocketError.NotConnected);
                }
                catch (AggregateException ex)
                {
                    if (ex.InnerException is SocketException socketEx)
                        return (false, socketEx.SocketErrorCode);
                    else
                        return (false, SocketError.SocketError);

                }
            }
        }
    }
}
