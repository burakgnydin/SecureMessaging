using CryptoCore;
using SecureServer.Models;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace SecureServer.Services
{
    public class ServerManager
    {
        private static readonly Dictionary<string, User> RegisteredUsers = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);
        private readonly TcpListener _listener;
        private bool _isRunning = false;

        public ServerManager(IPAddress ip, int port)
        {
            _listener = new TcpListener(ip, port);
        }

        public void StartListening()
        {
            try
            {
                _listener.Start();
                _isRunning = true;
                Console.WriteLine($"[INFO] Sunucu Başlatıldı: {_listener.LocalEndpoint}");
                Task.Run(() => ListenForClients());
              
                Task.Run(() => AutoShowStatus());
            }
            catch (Exception ex) { Console.WriteLine($"[FATAL] {ex.Message}"); }
        }

        private async Task AutoShowStatus()
        {
            while (_isRunning)
            {
                ShowActiveUsers();
                await Task.Delay(30000);
            }
        }

        public void ShowActiveUsers()
        {
            Console.WriteLine("\n--- Kullanıcı Durum Paneli ---");
            lock (RegisteredUsers)
            {
                foreach (var user in RegisteredUsers.Values)
                {
                  
                    bool isOnline = (DateTime.UtcNow - user.LastSeen).TotalSeconds < 12;
                    string status = isOnline ? "\x1b[32m[ONLINE]\x1b[0m" : "\x1b[31m[OFFLINE]\x1b[0m";
                    Console.WriteLine($"{status} {user.Username.PadRight(10)} | Mesaj: {user.Mailbox.Count} | Son Görülme: {user.LastSeen.ToLocalTime()}");
                }
            }
            Console.WriteLine("------------------------------\n");
        }

        public void StopListening()
        {
            _isRunning = false;
            _listener.Stop();
            Console.WriteLine("[INFO] Sunucu durduruldu.");
        }

        private async Task ListenForClients()
        {
            while (_isRunning)
            {
                try
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClient(client));
                }
                catch { break; }
            }
        }

        private async Task HandleClient(TcpClient client)
        {
            using (client)
            using (var stream = client.GetStream())
            {
                try
                {
                    MessagePacket packet = await ReadPacketAsync(stream);
                    if (packet != null)
                    {
                        MessagePacket response = CreateResponse(packet);
                        await SendPacketAsync(stream, response);
                    }
                }
                catch (Exception ex) { Console.WriteLine($"[ERROR] {ex.Message}"); }
            }
        }

        private MessagePacket CreateResponse(MessagePacket packet)
        {
            if (!string.IsNullOrEmpty(packet.Sender))
            {
                lock (RegisteredUsers)
                {
                    if (RegisteredUsers.ContainsKey(packet.Sender))
                    {
                        RegisteredUsers[packet.Sender].LastSeen = DateTime.UtcNow;
                    }
                }
            }

            switch (packet.Type)
            {
                case MessagePacket.PacketType.Register: return HandleRegistration(packet);
                case MessagePacket.PacketType.SendMessage: return HandleMessaging(packet);
                case MessagePacket.PacketType.MailboxCheck: return HandleMailbox(packet);
                default: return ErrorPacket("Bilinmeyen işlem.");
            }
        }

        private MessagePacket HandleRegistration(MessagePacket packet)
        {
            Console.WriteLine($"\n[BİLGİ] Kayıt isteği alındı: {packet.Sender}");
            Console.WriteLine($"{packet.Sender} kullanıcısının resmi işleniyor...");

            if (string.IsNullOrEmpty(packet.Sender)) return ErrorPacket("İsim boş olamaz.");
            if (packet.ImageBytes == null) return ErrorPacket("Resim gönderilmedi (ImageBytes null).");

            lock (RegisteredUsers)
            {
                try
                {
                    string key;
                  
                    using (var ms = new MemoryStream(packet.ImageBytes))
                    {
                        using (var bmp = new Bitmap(ms))
                        {
                        
                            key = LsbSteganography.ExtractKey(bmp);
                        }
                    }

                   
                    if (!string.IsNullOrEmpty(key))
                    {
                        Console.WriteLine($"Resimden başarıyla çıkarılan anahtar: {key}");
                    }
                    else
                    {
                        Console.WriteLine("[HATA] Resim işlendi ancak içinden bir anahtar çıkarılamadı!");
                        return ErrorPacket("Resimden şifre okunamadı. Lütfen geçerli bir stego-resim seçin.");
                    }

                    if (RegisteredUsers.ContainsKey(packet.Sender))
                    {
                        RegisteredUsers[packet.Sender].SecretKey = key;
                        RegisteredUsers[packet.Sender].LastSeen = DateTime.UtcNow;
                        Console.WriteLine($"[GÜNCELLEME] {packet.Sender} kullanıcısının anahtarı güncellendi.");
                        return SuccessPacket("Tekrar hoşgeldiniz. Anahtarınız güncellendi.");
                    }

                    var user = new User
                    {
                        Username = packet.Sender,
                        SecretKey = key,
                        Mailbox = new List<byte[]>(),
                        LastSeen = DateTime.UtcNow
                    };

                    RegisteredUsers.Add(packet.Sender, user);
                    Console.WriteLine($"[KAYIT TAMAMLANDI] {packet.Sender} sisteme eklendi.");

                    return SuccessPacket("Kayıt Başarılı.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[KRİTİK HATA] Resim işlenirken hata oluştu: {ex.Message}");
                    return ErrorPacket($"Sunucu hatası: {ex.Message}");
                }
            }
        }
        private MessagePacket HandleMessaging(MessagePacket packet)
        {
            lock (RegisteredUsers)
            {
                Console.WriteLine($"\n[MESAJ TRAFİĞİ] Gönderen: {packet.Sender} -> Alıcı: {packet.Receiver}");

                if (!RegisteredUsers.ContainsKey(packet.Sender)) return ErrorPacket("Önce kayıt olun.");
                if (!RegisteredUsers.ContainsKey(packet.Receiver)) return ErrorPacket("Alıcı bulunamadı.");

                try
                {
                    var sender = RegisteredUsers[packet.Sender];
                    var receiver = RegisteredUsers[packet.Receiver];

                    string plain = DesEncryption.Decrypt(packet.Content, sender.SecretKey);
                    Console.WriteLine($"[LOG] Adım 1: Gönderenin anahtarıyla mesaj başarıyla deşifre edildi.");

                    byte[] encrypted = DesEncryption.Encrypt(plain, receiver.SecretKey);
                    Console.WriteLine($"[LOG] Adım 2: Mesaj, alıcının ({packet.Receiver}) anahtarıyla tekrar şifrelendi.");

                    receiver.Mailbox.Add(encrypted);

                    Console.WriteLine($"[BAŞARILI] Mesaj alıcının posta kutusuna güvenle bırakıldı.");
                    return SuccessPacket("Mesaj başarıyla iletildi.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[KRİTİK HATA] Mesaj işleme hatası: {ex.Message}");
                    return ErrorPacket("Şifreleme/Deşifreleme hatası oluştu.");
                }
            }
        }

        private MessagePacket HandleMailbox(MessagePacket packet)
        {
            lock (RegisteredUsers)
            {
                if (!RegisteredUsers.ContainsKey(packet.Sender)) return ErrorPacket("Kayıtlı değilsiniz.");

                var user = RegisteredUsers[packet.Sender];

                if (user.Mailbox.Count > 0)
                {
                    var msg = user.Mailbox[0];
                    user.Mailbox.RemoveAt(0);

                    Console.WriteLine($"[TESLİMAT] {packet.Sender} bekleyen bir mesajını teslim aldı.");

                    return new MessagePacket
                    {
                        Type = MessagePacket.PacketType.MailboxCheck,
                        Content = msg,
                        MetaData = "Yeni mesaj iletildi."
                    };
                }
                return SuccessPacket("Gelen kutusu boş.");
            }
        }

        private MessagePacket SuccessPacket(string msg) => new MessagePacket { Type = MessagePacket.PacketType.Acknowledge, MetaData = msg };
        private MessagePacket ErrorPacket(string msg) => new MessagePacket { Type = MessagePacket.PacketType.Error, MetaData = msg };

        private async Task SendPacketAsync(NetworkStream stream, MessagePacket packet)
        {
            var json = JsonSerializer.Serialize(packet);
            var buffer = Encoding.UTF8.GetBytes(json);
            await stream.WriteAsync(BitConverter.GetBytes(buffer.Length), 0, 4);
            await stream.WriteAsync(buffer, 0, buffer.Length);
        }

        private async Task<MessagePacket> ReadPacketAsync(NetworkStream stream)
        {
            byte[] lenBuf = new byte[4];
            int r = await stream.ReadAsync(lenBuf, 0, 4);
            if (r == 0) return null;
            int size = BitConverter.ToInt32(lenBuf, 0);
            byte[] buffer = new byte[size];
            int total = 0;
            while (total < size) { total += await stream.ReadAsync(buffer, total, size - total); }
            return JsonSerializer.Deserialize<MessagePacket>(Encoding.UTF8.GetString(buffer));
        }
    }
}