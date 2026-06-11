using System;
using System.Drawing;
using System.Windows.Forms;

public class MenuForm : Form
{
    Button startEasyButton;
    Button startMediumButton;
    Button startHardButton;
    Button exitButton;

    public MenuForm()
    {
        Text        = "Dungeon Game";
        Width       = 320;
        Height      = 280;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor   = Color.FromArgb(30, 30, 30);

        Label title = new Label
        {
            Text      = "DUNGEON GAME",
            ForeColor = Color.Gold,
            Font      = new Font("Consolas", 16, FontStyle.Bold),
            AutoSize  = true,
            Top       = 24,
            Left      = 60
        };

        startEasyButton   = MakeButton("Easy",   80,  Color.LimeGreen);
        startMediumButton = MakeButton("Medium", 124, Color.Orange);
        startHardButton   = MakeButton("Hard",   168, Color.Tomato);
        exitButton        = MakeButton("Exit",   212, Color.Gray);

        startEasyButton.Click   += (s, e) => StartGame(Difficulty.Easy);
        startMediumButton.Click += (s, e) => StartGame(Difficulty.Medium);
        startHardButton.Click   += (s, e) => StartGame(Difficulty.Hard);
        exitButton.Click        += (s, e) => Close();

        Controls.Add(title);
        Controls.Add(startEasyButton);
        Controls.Add(startMediumButton);
        Controls.Add(startHardButton);
        Controls.Add(exitButton);
    }

    Button MakeButton(string text, int top, Color color)
    {
        return new Button
        {
            Text      = text,
            Width     = 160,
            Height    = 34,
            Top       = top,
            Left      = 68,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Consolas", 10, FontStyle.Bold)
        };
    }

    void StartGame(Difficulty difficulty)
    {
        Hide();
        var gameForm = new GameForm(difficulty);
        gameForm.ShowDialog();
        Show();
    }
}