using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Linq;

enum Difficulty
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}


interface IDamageable
{
    void TakeDamage();
}


class Storage<T>
{
    List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public List<T> GetAll()
    {
        return items;
    }
}


abstract class GameObject
{
    public abstract char Symbol { get; }
    public abstract bool Walkable();

    public virtual void Draw()
    {
        Console.Write(Symbol);
    }
}


class Wall : GameObject
{
    public override char Symbol => '#';
    public override bool Walkable() => false;
}

class Empty : GameObject
{
    public override char Symbol => '.';
    public override bool Walkable() => true;
}

class Exit : GameObject
{
    public override char Symbol => 'E';
    public override bool Walkable() => true;
}

class Potion : GameObject
{
    public override char Symbol => '*';
    public override bool Walkable() => true;
}


class GameField
{
    GameObject[,] field;

    public int Width { get; }
    public int Height { get; }

    public GameField(string[] map)
    {
        Height = map.Length;
        Width = map[0].Length;

        field = new GameObject[Height, Width];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                char c = map[y][x];

                switch (c)
                {
                    case '#':
                        field[y, x] = new Wall();
                        break;

                    case 'E':
                        field[y, x] = new Exit();
                        break;

                    case '*':
                        field[y, x] = new Potion();
                        break;

                    default:
                        field[y, x] = new Empty();
                        break;
                }
            }
        }
    }

    
    public GameObject this[int y, int x]
    {
        get { return field[y, x]; }
        set { field[y, x] = value; }
    }
}


class Game : IDamageable
{

    public delegate void ScoreHandler(int value);

    
    public event ScoreHandler OnScoreChanged;

    GameField field;

    int px;
    int py;

    int startX;
    int startY;

    int lives = 3;
    int score = 0;

    bool speed = false;
    int speedTimer = 0;

    List<(int x, int y)> ghosts = new List<(int x, int y)>();

    Random rand = new Random();

    int ghostMoveDelay = 0;

    
    Storage<string> messages = new Storage<string>();


    Dictionary<string, int> statistics =
        new Dictionary<string, int>();

   
    public Game(Difficulty d)
    {
        messages.Add("Game started");

        statistics["Potions"] = 0;
        statistics["GhostHits"] = 0;

        string file;

        switch (d)
        {
            case Difficulty.Easy:
                file = "easy.txt";
                break;

            case Difficulty.Medium:
                file = "medium.txt";
                break;

            default:
                file = "hard.txt";
                break;
        }

        string[] map = File.ReadAllLines(file);

        field = new GameField(map);

        int ghostCount;

        switch (d)
        {
            case Difficulty.Easy:
                ghostCount = 2;
                break;

            case Difficulty.Medium:
                ghostCount = 3;
                break;

            default:
                ghostCount = 4;
                break;
        }

        
        for (int y = 0; y < field.Height; y++)
        {
            for (int x = 0; x < field.Width; x++)
            {
                if (map[y][x] == 'P')
                {
                    px = x;
                    py = y;

                    startX = x;
                    startY = y;

                    field[y, x] = new Empty();
                }
            }
        }

        
        while (ghosts.Count < ghostCount)
        {
            int x = rand.Next(1, field.Width - 1);
            int y = rand.Next(1, field.Height - 1);

            if (field[y, x].Walkable() &&
                !(x == px && y == py) &&
                !IsGhost(x, y))
            {
                ghosts.Add((x, y));
            }
        }
    }

    
    void Draw()
    {
        Console.SetCursorPosition(0, 0);

        for (int y = 0; y < field.Height; y++)
        {
            for (int x = 0; x < field.Width; x++)
            {
               
                if (px == x && py == y)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write('P');
                    continue;
                }

               
                if (IsGhost(x, y))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write('G');
                    continue;
                }

                
                if (field[y, x] is Wall)
                    Console.ForegroundColor = ConsoleColor.DarkGray;

                else if (field[y, x] is Exit)
                    Console.ForegroundColor = ConsoleColor.Green;

                else if (field[y, x] is Potion)
                    Console.ForegroundColor = ConsoleColor.Cyan;

                else
                    Console.ForegroundColor = ConsoleColor.DarkBlue;

                field[y, x].Draw();
            }

            Console.WriteLine();
        }

        Console.ResetColor();

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Score: " + score + "   Lives: " + lives);

        if (speed)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Speed boost: " + speedTimer);
        }
        else
        {
            Console.WriteLine(" ");
        }

       
        int totalStats = statistics.Values.Sum();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Total stats: " + totalStats);

       
        foreach (var s in GetStatistics())
        {
            Console.WriteLine(s);
        }

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("WASD - move   |   Q - exit");
    }

   
    IEnumerable<string> GetStatistics()
    {
        foreach (var item in statistics)
        {
            yield return item.Key + ": " + item.Value;
        }
    }

    
    bool IsGhost(int x, int y)
    {
        foreach (var g in ghosts)
        {
            if (g.x == x && g.y == y)
                return true;
        }

        return false;
    }

    
    void ResetPlayer()
    {
        px = startX;
        py = startY;
    }

    
    public void TakeDamage()
    {
        lives--;

        statistics["GhostHits"]++;

        ResetPlayer();

        if (lives <= 0)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nGAME OVER");

            Environment.Exit(0);
        }
    }

    
    void Move(int dx, int dy)
    {
        int nx = px + dx;
        int ny = py + dy;

        if (nx < 0 || ny < 0 ||
            nx >= field.Width || ny >= field.Height)
            return;

        if (!field[ny, nx].Walkable())
            return;

        px = nx;
        py = ny;

        
        if (IsGhost(px, py))
        {
            TakeDamage();
        }

        
        if (field[ny, nx] is Exit)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nYOU WIN!");

            Environment.Exit(0);
        }

        
        if (field[ny, nx] is Potion)
        {
            speed = true;
            speedTimer = 50;

            score += 20;

            statistics["Potions"]++;

            field[ny, nx] = new Empty();
        }

        score++;

        
        OnScoreChanged?.Invoke(score);
    }

    
    void MoveGhosts()
    {
        ghostMoveDelay++;

        if (ghostMoveDelay < 4)
            return;

        ghostMoveDelay = 0;

        for (int i = 0; i < ghosts.Count; i++)
        {
            var g = ghosts[i];

            int dx = 0;
            int dy = 0;

            
            if (rand.Next(100) < 60)
            {
                if (px < g.x) dx = -1;
                if (px > g.x) dx = 1;

                if (py < g.y) dy = -1;
                if (py > g.y) dy = 1;
            }
            else
            {
                int dir = rand.Next(4);

                if (dir == 0) dx = -1;
                if (dir == 1) dx = 1;
                if (dir == 2) dy = -1;
                if (dir == 3) dy = 1;
            }

            int nx = g.x + dx;
            int ny = g.y + dy;

            if (nx < 0 || ny < 0 ||
                nx >= field.Width || ny >= field.Height)
                continue;

            if (field[ny, nx].Walkable())
            {
                ghosts[i] = (nx, ny);
            }

            
            if (nx == px && ny == py)
            {
                TakeDamage();
            }
        }
    }

    
    public void Run()
    {
        Console.CursorVisible = false;

        Console.Clear();

        while (true)
        {
            Draw();

            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.W) Move(0, -1);
                if (key == ConsoleKey.S) Move(0, 1);
                if (key == ConsoleKey.A) Move(-1, 0);
                if (key == ConsoleKey.D) Move(1, 0);

                if (key == ConsoleKey.Q)
                    return;
            }

            MoveGhosts();

            if (speed)
            {
                speedTimer--;

                if (speedTimer <= 0)
                    speed = false;
            }

            Thread.Sleep(speed ? 55 : 100);
        }
    }
}


class Program
{
    
    static void ShowScore(int value)
    {
        Console.Title = "Score: " + value;
    }

    static void Main()
    {
        Console.Title = "Dungeon Game";

        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine("===== DUNGEON GAME =====");
        Console.WriteLine();
        Console.WriteLine("1 - Easy");
        Console.WriteLine("2 - Medium");
        Console.WriteLine("3 - Hard");

        Console.ResetColor();

        char key = Console.ReadKey(true).KeyChar;

        Difficulty d;

        switch (key)
        {
            case '1':
                d = Difficulty.Easy;
                break;

            case '2':
                d = Difficulty.Medium;
                break;

            default:
                d = Difficulty.Hard;
                break;
        }

        Game game = new Game(d);

        
        game.OnScoreChanged += ShowScore;

        game.Run();
    }
}