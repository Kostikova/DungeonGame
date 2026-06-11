using System;
using System.Drawing;
using System.Windows.Forms;

public class GameForm : Form
{
    private Game game;
    private System.Windows.Forms.Timer gameTimer;
    private PictureBox canvas;
    private Label infoLabel;

    private const int CellSize = 20;
    private Font cellFont;

    public GameForm(Difficulty difficulty)
    {
        game = new Game(difficulty);
        game.OnScoreChanged += v => this.Text = "Dungeon Game — Score: " + v;

        cellFont = new Font("Consolas", CellSize - 6, FontStyle.Bold);

        Text            = "Dungeon Game";
        BackColor       = System.Drawing.Color.Black;
        KeyPreview      = true;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;
        StartPosition   = FormStartPosition.CenterScreen;

        KeyDown    += OnKeyDown;
        FormClosed += (s, e) => gameTimer?.Stop();

        canvas = new PictureBox
        {
            Left      = 0,
            Top       = 0,
            Width     = game.FieldWidth  * CellSize,
            Height    = game.FieldHeight * CellSize,
            BackColor = System.Drawing.Color.Black
        };
        canvas.Paint += OnPaint;
        Controls.Add(canvas);

        infoLabel = new Label
        {
            Left      = 0,
            Top       = canvas.Height + 2,
            Width     = canvas.Width,
            Height    = 24,
            ForeColor = System.Drawing.Color.White,
            BackColor = System.Drawing.Color.FromArgb(20, 20, 20),
            Font      = new Font("Consolas", 9)
        };
        Controls.Add(infoLabel);

        Label hint = new Label
        {
            Text      = "WASD — движение   |   Q — выход",
            Left      = 0,
            Top       = canvas.Height + 28,
            Width     = canvas.Width,
            Height    = 18,
            ForeColor = System.Drawing.Color.DimGray,
            BackColor = System.Drawing.Color.FromArgb(20, 20, 20),
            Font      = new Font("Consolas", 8),
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        };
        Controls.Add(hint);

        ClientSize = new System.Drawing.Size(canvas.Width, canvas.Height + 50);

        gameTimer = new System.Windows.Forms.Timer { Interval = 100 };
        gameTimer.Tick += OnTick;
        gameTimer.Start();
    }

    private void OnTick(object sender, EventArgs e)
    {
        game.UpdateGhosts();
        RefreshUI();
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.W: game.MovePlayer(0, -1); break;
            case Keys.S: game.MovePlayer(0,  1); break;
            case Keys.A: game.MovePlayer(-1, 0); break;
            case Keys.D: game.MovePlayer( 1, 0); break;
            case Keys.Q:
                gameTimer.Stop();
                Close();
                return;
        }
        RefreshUI();
    }

    private void RefreshUI()
    {
        canvas.Invalidate();
        infoLabel.Text = game.GetStatusText();
    }

    private void OnPaint(object sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(System.Drawing.Color.Black);

        for (int y = 0; y < game.FieldHeight; y++)
        {
            for (int x = 0; x < game.FieldWidth; x++)
            {
                float drawX = x * CellSize;
                float drawY = y * CellSize;

                System.Drawing.Color color;
                char sym;

                if (game.IsPlayer(x, y))
                {
                    sym   = 'P';
                    color = System.Drawing.Color.Yellow;
                }
                else if (game.IsGhost(x, y))
                {
                    sym   = 'G';
                    color = System.Drawing.Color.Red;
                }
                else
                {
                    switch (game.GetCell(x, y))
                    {
                        case CellType.Wall:
                            sym   = '#';
                            color = System.Drawing.Color.DimGray;
                            break;
                        case CellType.Exit:
                            sym   = 'E';
                            color = System.Drawing.Color.Lime;
                            break;
                        case CellType.Potion:
                            sym   = '*';
                            color = System.Drawing.Color.Cyan;
                            break;
                        default:
                            sym   = '.';
                            color = System.Drawing.Color.FromArgb(40, 40, 80);
                            break;
                    }
                }

                g.DrawString(
                    sym.ToString(),
                    cellFont,
                    new System.Drawing.SolidBrush(color),
                    drawX, drawY);
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            cellFont?.Dispose();
            gameTimer?.Dispose();
        }
        base.Dispose(disposing);
    }
}