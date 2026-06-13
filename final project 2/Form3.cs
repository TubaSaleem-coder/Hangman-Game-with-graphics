using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace final_project_2
{
    public partial class Form3 : Form
    {
        Random rand = new Random();

        string[] words = {
    "BRISK","CLIMB","DRIFT","FLAME","GLIDE","GRASP","HASTE","JOLLY","KNACK","LINGER",
    "MIRTH","NOBLE","PROUD","QUEST","RIVAL","SHINE","TENSE","UNITY","VIVID","WITTY",
    "YIELD","ZESTY","ALERT","BLEND","CRAVE","DWELL","EAGER","FAINT","GLOOM","HOARD",
    "IDEAL","JEWEL","KNEEL","LOYAL","MORAL","NERVE","OATH","PLUCK","QUICK","ROUGH",
    "SHARP","THRIVE","URGE","VALUE","WRECK","YEARN","ZONAL","AMUSE","BRAVE","CLEVER"
};
        string secretWord;
        char[] guessedWord;
        int wrongCount = 0;
        int maxWrong = 6;
        Button[] letterButtons = new Button[26];
        public Form3()
        {
            InitializeComponent();
            CreateButtons();
            StartGame();
            DrawHangman();
        }
        void StartGame()
        {

            secretWord = words[rand.Next(words.Length)]; // already uppercase

            guessedWord = new char[secretWord.Length];

            for (int i = 0; i < secretWord.Length; i++)
            {
                guessedWord[i] = '_';
            }

            lbl_word.Text = string.Join(" ", guessedWord);
            lbl_wrong.Text = "Wrong: 0 / 6";
            hint = 2;
            lbl_hint.Text = "Hint:"+hint;
            btn_hint.Enabled = true;
            wrongCount = 0;
            pictureBox1.Image = null;

            for (int i = 0; i < 26; i++)
            {
                if (letterButtons[i] != null)
                {
                    letterButtons[i].Enabled = true;
                    letterButtons[i].BackColor = SystemColors.Control;
                }
            }
        }
        void CreateButtons()
        {
            int x = 10;
            int y = 200;

            for (int i = 0; i < 26; i++)
            {
                char letter = (char)('A' + i);

                Button btn = new Button();
                btn.Text = letter.ToString();
                btn.Width = 35;
                btn.Height = 35;
                btn.Left = x;
                btn.Top = y;
                btn.Click += LetterButton_Click;

                letterButtons[i] = btn;
                this.Controls.Add(btn);

                x += 40;

                if (x > 400)
                {
                    x = 10;
                    y += 40;
                }
            }
        }
        void LetterButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            char guessedLetter = clickedButton.Text[0];

            // Disable clicked button
            clickedButton.Enabled = false;
            clickedButton.BackColor = Color.LightGray;

            // Check if letter is in secret word
            bool letterFound = false;

            for (int i = 0; i < secretWord.Length; i++)
            {
                if (secretWord[i] == guessedLetter)
                {
                    guessedWord[i] = guessedLetter;
                    letterFound = true;
                }
            }
            if (letterFound)
            {
                // Update word display
                lbl_word.Text = string.Join(" ", guessedWord);
            }
            else
            {
                // Wrong guess
                wrongCount++;
                lbl_wrong.Text = "Wrong: " + wrongCount + " / 6";
                DrawHangman();
            }

            // Check if game is over
            CheckGameStatus();
        }
        void DrawHangman()
        {
            Bitmap canvas = new Bitmap(250, 250);
            Graphics g = Graphics.FromImage(canvas);
            Pen pen = new Pen(Color.Black, 3);

            g.Clear(Color.White);

            // Draw gallows (always there)
            g.DrawLine(pen, 20, 220, 120, 220);   // Base
            g.DrawLine(pen, 70, 20, 70, 220);     // Vertical pole
            g.DrawLine(pen, 70, 20, 170, 20);     // Top bar
            g.DrawLine(pen, 170, 20, 170, 50);    // Rope

            // Draw hangman parts based on wrong guesses
            if (wrongCount >= 1)
                g.DrawRectangle(pen, 145, 50, 40, 40);  // Head

            if (wrongCount >= 2)
                g.DrawRectangle(pen, 150, 90, 30, 50);  // Body

            if (wrongCount >= 3)
                g.DrawRectangle(pen, 120, 95, 30, 10);  // Left arm

            if (wrongCount >= 4)
                g.DrawRectangle(pen, 180, 95, 30, 10);  // Right arm

            if (wrongCount >= 5)
                g.DrawRectangle(pen, 145, 140, 10, 40); // Left leg

            if (wrongCount >= 6)
                g.DrawRectangle(pen, 175, 140, 10, 40); // Right leg

            pictureBox1.Image = canvas;

            // Clean up resources
            g.Dispose();
            pen.Dispose();
        }
        void CheckGameStatus()
        {
            // Check if player won (no underscores left)
            bool hasUnderscore = false;
            for (int i = 0; i < guessedWord.Length; i++)
            {
                if (guessedWord[i] == '_')
                {
                    hasUnderscore = true;
                    break;
                }
            }

            if (!hasUnderscore)
            {
                MessageBox.Show("YOU WIN!", "Congratulations!",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DisableAllLetterButtons();
                return;
            }

            // Check if player lost
            if (wrongCount >= maxWrong)
            {
                MessageBox.Show("GAME OVER!\nThe word was: " + secretWord,
                    "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                DisableAllLetterButtons();
            }
        }

        void DisableAllLetterButtons()
        {
            for (int i = 0; i < 26; i++)
            {
                if (letterButtons[i] != null)
                {
                    letterButtons[i].Enabled = false;
                }
            }
        }
        private void btn_restart_Click(object sender, EventArgs e)
        {
            StartGame();
            DrawHangman();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void RevealRandomLetter()
        {
            List<int> hiddenIndexes = new List<int>();

            // find hidden letters in guessedWord
            for (int i = 0; i < secretWord.Length; i++)
            {
                if (guessedWord[i] == '_')
                {
                    hiddenIndexes.Add(i);
                }
            }

            if (hiddenIndexes.Count == 0)
            {
                MessageBox.Show("No more letters to reveal!");
                return;
            }

            // pick random hidden position
            int randomIndex = hiddenIndexes[rand.Next(hiddenIndexes.Count)];
            char hintLetter = secretWord[randomIndex];

            // reveal ALL occurrences of that letter
            for (int i = 0; i < secretWord.Length; i++)
            {
                if (secretWord[i] == hintLetter)
                {
                    guessedWord[i] = hintLetter;
                }
            }

            // update UI (you already use this in your code)
            lbl_word.Text = string.Join(" ", guessedWord);

            // check win after hint
            CheckGameStatus();
        }
        int hint = 1;
        private void btn_hint_Click(object sender, EventArgs e)
        {
            if (hint > 0)
            {
                RevealRandomLetter();
                hint--;

                // first hint is free
                if (hint == 1)
                {
                    lbl_hint.Text = "Free hint used";
                }
                else if (hint == 0)
                {
                    wrongCount++;   // penalty on 2nd hint
                    lbl_wrong.Text = "Wrong: " + wrongCount;

                    lbl_hint.Text = "No hints left";
                    btn_hint.Enabled = false;
                }

                DrawHangman();
                CheckGameStatus();
            }
        }
    }
}
