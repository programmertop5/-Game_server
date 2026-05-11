using GameServer.Entities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using GameServer.Data;
using Server;



namespace GameServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPEndPoint localEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 3000);
            Socket listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                listener.Bind(localEP);
                listener.Listen(10);
                Console.WriteLine("Сервер запущено. Очікуємо підключень...");

                while (true)
                {
                    Socket handler = listener.Accept();
                    Console.WriteLine($"Client connected: {handler.RemoteEndPoint}");
                    Thread t = new Thread(() => HandleClient(handler));
                    t.Start();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка сервера: {ex.Message}");
            }
        }

        static void HandleClient(Socket handler)
        {
            byte[] buffer = new byte[65536];
            try
            {
                while (true)
                {
                    int bytesRead = handler.Receive(buffer);
                    if (bytesRead == 0) break;

                    string command = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                    Console.WriteLine($"Command: {command}");

                    string response = ProcessCommand(command);
                    handler.Send(Encoding.UTF8.GetBytes(response));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                handler.Shutdown(SocketShutdown.Both);
                handler.Close();
                Console.WriteLine("Client disconnected\n");
            }
        }

        static string ProcessCommand(string command)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var msg = JsonSerializer.Deserialize<CommandMessage>(command, options);

            switch (msg.Command)
            {
                case "get_games":
                    return GetGamesJson();
                case "add_game":
                    return add_game(msg.Data.GetRawText());
                case "delete_product":
                    return DeleteGame(msg.Data.GetInt32());
                default:
                    return JsonSerializer.Serialize(new { error = "Невідома команда" });
            }
        }

        static string add_game(string json)
        {
            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var game = JsonSerializer.Deserialize<Game>(json, options);
                if (game == null) return "error: invalid json";

                using var db = new AppDbContext();
                db.Games.Add(game);
                db.SaveChanges();
                return "ok";
            }
            catch (Exception ex)
            {
                return $"error: {ex.Message}";
            }
        }

        static string DeleteGame(int id)
        {
            try
            {
                using var db = new AppDbContext();
                var game = db.Games.Find(id);
                if (game == null) return "error: not found";

                db.Games.Remove(game);
                db.SaveChanges();
                return "ok";
            }
            catch (Exception ex)
            {
                return $"error: {ex.Message}";
            }
        }

        static string GetGamesJson()
        {
            using var db = new AppDbContext();
            var games = db.Games.ToList();
            return JsonSerializer.Serialize(games);
        }
    }
}