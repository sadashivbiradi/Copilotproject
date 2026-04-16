using System.Windows.Forms;

namespace WindowsFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Label titleLabel;
        private Button rockButton;
        private Button paperButton;
        private Button scissorsButton;
        private Button quitButton;
        private Label scoreLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Name = "Form1";
            this.Text = "Rock Paper Scissors Game";
            this.Font = new System.Drawing.Font("Arial", 12F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Title Label
            titleLabel = new Label();
            titleLabel.Text = "Rock Paper Scissors";
            titleLabel.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold);
            titleLabel.AutoSize = true;
            titleLabel.Location = new System.Drawing.Point(100, 30);

            // Score Label
            scoreLabel = new Label();
            scoreLabel.Text = "Score - You: 0 | Computer: 0 | Ties: 0";
            scoreLabel.Font = new System.Drawing.Font("Arial", 12F);
            scoreLabel.AutoSize = true;
            scoreLabel.Location = new System.Drawing.Point(80, 80);

            // Rock Button
            rockButton = new Button();
            rockButton.Text = "Rock";
            rockButton.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            rockButton.Size = new System.Drawing.Size(120, 50);
            rockButton.Location = new System.Drawing.Point(50, 150);
            rockButton.Click += new System.EventHandler(this.ButtonRock_Click);

            // Paper Button
            paperButton = new Button();
            paperButton.Text = "Paper";
            paperButton.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            paperButton.Size = new System.Drawing.Size(120, 50);
            paperButton.Location = new System.Drawing.Point(190, 150);
            paperButton.Click += new System.EventHandler(this.ButtonPaper_Click);

            // Scissors Button
            scissorsButton = new Button();
            scissorsButton.Text = "Scissors";
            scissorsButton.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            scissorsButton.Size = new System.Drawing.Size(120, 50);
            scissorsButton.Location = new System.Drawing.Point(330, 150);
            scissorsButton.Click += new System.EventHandler(this.ButtonScissors_Click);

            // Quit Button
            quitButton = new Button();
            quitButton.Text = "Quit";
            quitButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            quitButton.Size = new System.Drawing.Size(150, 50);
            quitButton.Location = new System.Drawing.Point(175, 280);
            quitButton.Click += new System.EventHandler(this.ButtonQuit_Click);

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(scoreLabel);
            this.Controls.Add(rockButton);
            this.Controls.Add(paperButton);
            this.Controls.Add(scissorsButton);
            this.Controls.Add(quitButton);

            this.Load += new System.EventHandler(this.Form1_Load);
        }
    }
}
