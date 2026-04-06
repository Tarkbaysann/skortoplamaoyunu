using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

class Program
{
    static int width = 40, height = 20;
    static int playerX = 20, playerY = 18;
    static int score = 0;
    static bool isRunning = true;
    static List<Item> items = new List<Item>();
    static Random rnd = new Random();
    static string logFile = "game_log.txt";

    struct Item { public int x, y; }

    static void Main()
    {
        Console.CursorVisible = false;
        Console.Clear();
        File.WriteAllText(logFile, $"--- OYUN BASLADI ({DateTime.Now}) ---\n");

        while (isRunning)
        {
            if (Console.KeyAvailable) Input();
            Update();
            Draw();
            
            if (score >= 10) 
            {
                Log("GAME_OVER", $"FinalScore={score}");
                isRunning = false;
            }
            Thread.Sleep(80); 
        }

        Console.SetCursorPosition(0, height + 2);
        Console.WriteLine($"Oyun Bitti! Skorunuz: {score}");
        Console.WriteLine("Loglar game_log.txt dosyasina kaydedildi.");
    }

    static void Input()
    {
        var key = Console.ReadKey(true).Key;
        int oldX = playerX;

        if (key == ConsoleKey.LeftArrow && playerX > 1) playerX--;
        if (key == ConsoleKey.RightArrow && playerX < width - 2) playerX++;

        Log("INPUT", $"key={key} playerX={playerX} playerY={playerY}");
        if(oldX != playerX) Log("UPDATE", $"PlayerMoved to x={playerX} y={playerY}");
    }

    static void Update()
    {
        if (rnd.Next(0, 100) < 20)
        {
            Item newItem = new Item { x = rnd.Next(1, width - 1), y = 0 };
            items.Add(newItem);
            Log("UPDATE", $"itemSpawned x={newItem.x} y={newItem.y}");
        }

        for (int i = items.Count - 1; i >= 0; i--)
        {
            Item it = items[i];
            it.y++;
            Log("UPDATE", $"objectMove x={it.x} newY={it.y}");

            if (it.y == playerY && it.x == playerX)
            {
                score++;
                items.RemoveAt(i);
                Log("COLLISION", $"score={score}");
                Log("SCORE_UP", $"currentScore={score}");
            }
            else if (it.y >= height)
            {
                items.RemoveAt(i);
            }
            else
            {
                items[i] = it;
            }
        }
    }

    static void Draw()
    {
        Console.SetCursorPosition(0, 0);
        Console.WriteLine($"Skor: {score} / 10 | Sol-Sag Ok Tuslarini Kullan!");
        
        for (int y = 0; y < height; y++)
        {
            char[] line = new string(' ', width).ToCharArray();
            line[0] = '|'; line[width - 1] = '|'; // Kenarlar

            if (y == playerY) line[playerX] = '@';

            foreach (var it in items)
            {
                if (it.y == y) line[it.x] = '*';
            }
            Console.WriteLine(new string(line));
        }
    }

    static void Log(string tag, string data)
    {
        File.AppendAllText(logFile, $"{tag} → {data}{Environment.NewLine}");
    }
}