using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;



public enum Difficulty
{
    Easy   = 1,
    Medium = 2,
    Hard   = 3
}

public enum CellType
{
    Empty,
    Wall,
    Exit,
    Potion
}


interface IDamageable
{
    void TakeDamage();
}



class Storage<T>
{
    List<T> items = new List<T>();

    public void Add(T item)      => items.Add(item);
    public List<T> GetAll()      => items;
}



abstract class GameObject
{
    public abstract char Symbol  { get; }
    public abstract bool Walkable();
}

class Wall   : GameObject { public override char Symbol => '#'; public override bool Walkable() => false; }
class Empty  : GameObject { public override char Symbol => '.'; public override bool Walkable() => true;  }
class Exit   : GameObject { public override char Symbol => 'E'; public override bool Walkable() => true;  }
class Potion : GameObject { public override char Symbol => '*'; public override bool Walkable() => true;  }



class GameField
{
    GameObject[,] field;

    public int Width  { get; }
    public int Height { get; }

    public GameField(string[] map)
    {
        Height = map.Length;
        Width  = map[0].Length;
        field  = new GameObject[Height, Width];

        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                char c = map[y][x];
                switch (c)
                {
                    case '#': field[y, x] = new Wall();   break;
                    case 'E': field[y, x] = new Exit();   break;
                    case '*': field[y, x] = new Potion(); break;
                    default:  field[y, x] = new Empty();  break;
                }
            }
    }

    public GameObject this[int y, int x]
    {
        get => field[y, x];
        set => field[y, x] = value;
    }
}



class Game : IDamageable
{
    public delegate void ScoreHandler(int value);
    public event ScoreHandler OnScoreChanged;

    GameField field;

    int px, py;
    int startX, startY;

    int lives = 3;
    int score = 0;

    bool speed     = false;
    int  speedTimer = 0;

    List<(int x, int y)> ghosts = new List<(int x, int y)>();
    Random rand = new Random();
    int ghostMoveDelay = 0;

    Storage<string>      messages   = new Storage<string>();
    Dictionary<string, int> statistics = new Dictionary<string, int>();

    // Публичные свойства для GameForm
    public int FieldWidth  => this.field.Width;
public int FieldHeight => this.field.Height;

    public Game(Difficulty d)
    {
        messages.Add("Game started");
        statistics["Potions"]   = 0;
        statistics["GhostHits"] = 0;

        string file;
        switch (d)
        {
            case Difficulty.Easy:   file = "easy.txt";   break;
            case Difficulty.Medium: file = "medium.txt"; break;
            default:                file = "hard.txt";   break;
        }

        string[] map = File.ReadAllLines(file);
        field = new GameField(map);

        int ghostCount;
        switch (d)
        {
            case Difficulty.Easy:   ghostCount = 2; break;
            case Difficulty.Medium: ghostCount = 3; break;
            default:                ghostCount = 4; break;
        }

        for (int y = 0; y < field.Height; y++)
            for (int x = 0; x < field.Width; x++)
                if (map[y][x] == 'P')
                {
                    px = x; py = y;
                    startX = x; startY = y;
                    field[y, x] = new Empty();
                }

      
        while (ghosts.Count < ghostCount)
        {
            int x = rand.Next(1, field.Width  - 1);
            int y = rand.Next(1, field.Height - 1);

            if (field[y, x].Walkable() && !(x == px && y == py) && !IsGhost(x, y))
                ghosts.Add((x, y));
        }
    }

    

    public bool IsPlayer(int x, int y) => px == x && py == y;

    public bool IsGhost(int x, int y)
    {
        foreach (var g in ghosts)
            if (g.x == x && g.y == y) return true;
        return false;
    }

    public CellType GetCell(int x, int y)
    {
        if (field[y, x] is Wall)   return CellType.Wall;
        if (field[y, x] is Exit)   return CellType.Exit;
        if (field[y, x] is Potion) return CellType.Potion;
        return CellType.Empty;
    }

    public string GetStatusText()
    {
        string text = $"Score: {score}   Lives: {lives}";
        if (speed) text += $"   Speed boost: {speedTimer}";

        int total = statistics.Values.Sum();
        text += $"\nPotions: {statistics["Potions"]}   Ghost hits: {statistics["GhostHits"]}   Total: {total}";
        return text;
    }

    public bool IsSpeedActive => speed;

    public void MovePlayer(int dx, int dy) => Move(dx, dy);

    public void UpdateGhosts() => MoveGhosts();

    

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
            MessageBox.Show(
                $"GAME OVER!\nScore: {score}",
                "Game Over",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            Application.Exit();
        }
    }

    void Move(int dx, int dy)
    {
        int nx = px + dx;
        int ny = py + dy;

        if (nx < 0 || ny < 0 || nx >= field.Width || ny >= field.Height) return;
        if (!field[ny, nx].Walkable()) return;

        px = nx;
        py = ny;

        if (IsGhost(px, py))
            TakeDamage();

        if (field[ny, nx] is Exit)
        {
            MessageBox.Show(
                $"YOU WIN!\nScore: {score}",
                "Victory!",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            Application.Exit();
        }

        if (field[ny, nx] is Potion)
        {
            speed      = true;
            speedTimer = 50;
            score     += 20;
            statistics["Potions"]++;
            field[ny, nx] = new Empty();
        }

        score++;
        OnScoreChanged?.Invoke(score);
    }

    void MoveGhosts()
    {
        ghostMoveDelay++;
        if (ghostMoveDelay < (IsSpeedActive ? 2 : 4)) return;
        ghostMoveDelay = 0;

        for (int i = 0; i < ghosts.Count; i++)
        {
            var g = ghosts[i];
            int dx = 0, dy = 0;

            if (rand.Next(100) < 60)
            {
                if (px < g.x) dx = -1;
                if (px > g.x) dx =  1;
                if (py < g.y) dy = -1;
                if (py > g.y) dy =  1;
            }
            else
            {
                int dir = rand.Next(4);
                if (dir == 0) dx = -1;
                if (dir == 1) dx =  1;
                if (dir == 2) dy = -1;
                if (dir == 3) dy =  1;
            }

            int nx = g.x + dx;
            int ny = g.y + dy;

            if (nx < 0 || ny < 0 || nx >= field.Width || ny >= field.Height) continue;
            if (!field[ny, nx].Walkable()) continue;

            ghosts[i] = (nx, ny);

            if (nx == px && ny == py)
                TakeDamage();
        }

        if (speed)
        {
            speedTimer--;
            if (speedTimer <= 0)
                speed = false;
        }
    }
}



class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MenuForm());
    }
}