using System;
using System.Media;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        private int playerWins = 0;
        private int computerWins = 0;
        private int ties = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private string GetComputerChoice()
        {
            Random random = new Random();
            int choice = random.Next(1, 4);
            return choice switch
            {
                1 => "Rock",
                2 => "Paper",
                3 => "Scissors",
                _ => "Rock"
            };
        }

        private string DetermineWinner(string playerChoice, string computerChoice)
        {
            if (playerChoice == computerChoice)
            {
                ties++;
                return "It's a Tie!";
            }

            if ((playerChoice == "Rock" && computerChoice == "Scissors") ||
                (playerChoice == "Paper" && computerChoice == "Rock") ||
                (playerChoice == "Scissors" && computerChoice == "Paper"))
            {
                playerWins++;
                return "You Win!";
            }

            computerWins++;
            return "Computer Wins!";
        }

        private void UpdateScoreLabel()
        {
            scoreLabel.Text = $"Score - You: {playerWins} | Computer: {computerWins} | Ties: {ties}";
            
            if (playerWins > computerWins)
            {
                scoreLabel.ForeColor = System.Drawing.Color.Green;
            }
            else if (computerWins > playerWins)
            {
                scoreLabel.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                scoreLabel.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void PlayGame(string playerChoice)
        {
            string computerChoice = GetComputerChoice();
            string result = DetermineWinner(playerChoice, computerChoice);
            
            UpdateScoreLabel();
            
            if (result == "You Win!")
            {
                SystemSounds.Beep.Play();
            }

            MessageBox.Show(
                $"You chose: {playerChoice}\n" +
                $"Computer chose: {computerChoice}\n\n" +
                $"{result}\n\n" +
                $"Score - You: {playerWins} | Computer: {computerWins} | Ties: {ties}",
                "Rock Paper Scissors");
        }

        public void ButtonRock_Click(object sender, EventArgs e)
        {
            PlayGame("Rock");
        }

        public void ButtonPaper_Click(object sender, EventArgs e)
        {
            PlayGame("Paper");
        }

        public void ButtonScissors_Click(object sender, EventArgs e)
        {
            PlayGame("Scissors");
        }

        public void ButtonQuit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                $"Final Score - You: {playerWins} | Computer: {computerWins} | Ties: {ties}\n\nQuit the game?",
                "Quit Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
