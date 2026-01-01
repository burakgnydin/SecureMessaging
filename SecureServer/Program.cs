using System;
using System.Net;
using SecureServer.Services;
using System.Threading.Tasks;

namespace SecureServer
{
    class Program
    {
        static void Main(string[] args)

        {
           
       
            
            Console.Title = "Secure Messaging Server (Linux/Windows)";
            Console.WriteLine("--- Secure Messaging Sunucusu Başlatılıyor ---");

            try
            {
                ServerManager manager = new ServerManager(IPAddress.Any, 9999);
                manager.StartListening();

                Console.WriteLine("Komutlar:");
                Console.WriteLine(" 'list' -> Aktif kullanıcıları göster");
                Console.WriteLine(" 'exit' -> Sunucuyu kapat");

                while (true)
                {
                    string command = Console.ReadLine();

                    if (command == "list")
                    {
                        manager.ShowActiveUsers();
                    }
                    else if (command == "exit")
                    {
                        manager.StopListening();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Kritik Hata: {ex.Message}");
            }
        }
    }
}