

using System;
using System.Collections.Generic;
using System.Net.Sockets;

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


    }
}
