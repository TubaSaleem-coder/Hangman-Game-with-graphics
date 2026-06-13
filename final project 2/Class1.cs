using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace final_project_2
{
    internal class GameEngine
    {
        public string Word;
        public char[] Display;
        public int Wrong;
        public int MaxWrong = 6;

        public void Init(string word)
        {
            Word = word.ToUpper();

            Display =
                new string('_', Word.Length)
                .ToCharArray();

            Wrong = 0;
        }

        public bool Guess(char letter)
        {
            letter = char.ToUpper(letter);

            bool found = false;

            for (int i = 0; i < Word.Length; i++)
            {
                if (Word[i] == letter)
                {
                    Display[i] = letter;
                    found = true;
                }
            }

            if (!found)
                Wrong++;

            return found;
        }

        public bool IsWin()
        {
            return !Display.Contains('_');
        }

        public bool IsLose()
        {
            return Wrong >= MaxWrong;
        }

        public string GetDisplay()
        {
            return string.Join(" ", Display);
        }
    }
}/*
  * namespace HangmanMDIPro
    {
        public class GameEngine
        {
            public string Word;
            public char[] Display;
            public int Wrong;
            public int MaxWrong = 6;

            public void Init(string word)
            {
                Word = word.ToUpper();
                Display = new string('_', Word.Length).ToCharArray();
                Wrong = 0;
            }

            public bool Guess(char letter)
            {
                letter = char.ToUpper(letter);

                if (Word.Contains(letter))
                {
                    for (int i = 0; i < Word.Length; i++)
                    {
                        if (Word[i] == letter)
                            Display[i] = letter;
                    }
                    return true;
                }
                else
                {
                    Wrong++;
                    return false;
                }
            }

            public bool IsWin()
            {
                return !Display.Contains('_');
            }

            public bool IsLose()
            {
                return Wrong >= MaxWrong;
            }

            public string GetDisplay()
            {
                return string.Join(" ", Display);
            }
        }
    }
namespace HangmanMDIPro
    {
        public partial class GameForm : Form
        {
            GameEngine engine = new GameEngine();
            string level;
            int score = 0;

            string[] easy = { "CAT", "DOG", "SUN" };
            string[] medium = { "APPLE", "HOUSE", "WATER" };
            string[] hard = { "COMPUTER", "LANGUAGE", "PROGRAM" };

            public GameForm(string lvl)
            {
                InitializeComponent();
                level = lvl;
                StartGame();
                CreateButtons();
            }

            void StartGame()
            {
                Random r = new Random();

                if (level == "EASY")
                    engine.Init(easy[r.Next(easy.Length)]);
                else if (level == "MEDIUM")
                    engine.Init(medium[r.Next(medium.Length)]);
                else
                    engine.Init(hard[r.Next(hard.Length)]);

                lbl_word.Text = engine.GetDisplay();
                lbl_wrong.Text = "Wrong: 0";
            }

            void CreateButtons()
            {
                int x = 10, y = 200;

                for (char c = 'A'; c <= 'Z'; c++)
                {
                    Button btn = new Button();
                    btn.Text = c.ToString();
                    btn.Width = 35;
                    btn.Height = 35;
                    btn.Left = x;
                    btn.Top = y;

                    btn.Click += LetterClick;

                    Controls.Add(btn);

                    x += 40;
                    if (x > 400)
                    {
                        x = 10;
                        y += 40;
                    }
                }
            }

            private void LetterClick(object sender, EventArgs e)
            {
                Button btn = sender as Button;
                btn.Enabled = false;

                bool correct = engine.Guess(btn.Text[0]);

                if (correct)
                    score += 10;
                else
                    score -= 5;

                lbl_word.Text = engine.GetDisplay();
                lbl_wrong.Text = "Wrong: " + engine.Wrong;

                CheckGame();
            }

            void CheckGame()
            {
                if (engine.IsWin())
                {
                    MainForm.GlobalScore += score;
                    MessageBox.Show("🎉 You Win! Score: " + score);
                    DisableButtons();
                }

                if (engine.IsLose())
                {
                    MessageBox.Show("💀 Game Over! Word: " + engine.Word);
                    DisableButtons();
                }
            }

            void DisableButtons()
            {
                foreach (Control c in Controls)
                    if (c is Button)
                        c.Enabled = false;
            }
        }
    }
}
  */