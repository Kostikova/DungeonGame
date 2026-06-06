using System;
using System.Windows.Forms;

public class MenuForm : Form
{
    Button startButton;
    Button exitButton;

    public MenuForm()
    {
        Text = "Dungeon Game";

        Width = 400;
        Height = 250;

        Label title = new Label();
        title.Text = "DUNGEON GAME";
        title.AutoSize = true;
        title.Top = 30;
        title.Left = 120;

        startButton = new Button();
        startButton.Text = "Start Game";
        startButton.Width = 120;
        startButton.Top = 80;
        startButton.Left = 120;

        exitButton = new Button();
        exitButton.Text = "Exit";
        exitButton.Width = 120;
        exitButton.Top = 130;
        exitButton.Left = 120;

        startButton.Click += StartGame;
        exitButton.Click += ExitGame;

        Controls.Add(title);
        Controls.Add(startButton);
        Controls.Add(exitButton);
    }

    private void StartGame(object sender, EventArgs e)
    {
        Hide();

        Game game = new Game(Difficulty.Easy);
        game.Run();

        Show();
    }

    private void ExitGame(object sender, EventArgs e)
    {
        Close();
    }
}