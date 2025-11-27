using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sapper
{
    public partial class Form1 : Form
    {
        private Button[,] buttons;
        private bool[,] mines;
        private bool gameOver;
        private const int SIZE = 3;
        private int minesCount;
        private Random random;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            buttons = new Button[SIZE, SIZE] {
                { button1, button2, button3 },
                { button4, button5, button6 },
                { button7, button8, button9 }
            };

            mines = new bool[SIZE, SIZE];
            gameOver = false;
            random = new Random();
            minesCount = random.Next(1, 4);

            for (int i = 0; i < SIZE; i++)
            {
                for (int j = 0; j < SIZE; j++)
                {
                    buttons[i, j].Text = "";
                    buttons[i, j].Enabled = true;
                    buttons[i, j].BackColor = SystemColors.Control;
                }
            }

            this.BackColor = SystemColors.Control;

            PlaceMines();
        }

        private void PlaceMines()
        {
            int placedMines = 0;

            while (placedMines < minesCount)
            {
                int x = random.Next(SIZE);
                int y = random.Next(SIZE);

                if (!mines[x, y])
                {
                    mines[x, y] = true;
                    placedMines++;
                }
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (gameOver) return;

            Button clickedButton = (Button)sender;

            int x = -1, y = -1;
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = 0; j < SIZE; j++)
                {
                    if (buttons[i, j] == clickedButton)
                    {
                        x = i;
                        y = j;
                        break;
                    }
                }
                if (x != -1) break;
            }

            if (mines[x, y])
            {
                clickedButton.Text = "мина!";
                clickedButton.BackColor = Color.Red;
                this.BackColor = Color.LightCoral;
                gameOver = true;
                ShowAllMines();
                MessageBox.Show("Игра окончена! Вы проиграли.", "Поражение");
            }
            else
            {

                int minesAround = CountMinesAround(x, y);
                clickedButton.Text = minesAround.ToString();
                clickedButton.Enabled = false;

                if (CheckWin())
                {
                    this.BackColor = Color.LightGreen;
                    MessageBox.Show("Поздравляем! Вы выиграли!", "Победа");
                    gameOver = true;
                }
            }
        }

        private int CountMinesAround(int x, int y)
        {
            int count = 0;

            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    int newX = x + i;
                    int newY = y + j;

                    if (newX >= 0 && newX < SIZE && newY >= 0 && newY < SIZE)
                    {
                        if (mines[newX, newY])
                        {
                            count++;
                        }
                    }
                }
            }

            return count;
        }

        private bool CheckWin()
        {
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = 0; j < SIZE; j++)
                {
                    if (!mines[i, j] && buttons[i, j].Enabled)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private void ShowAllMines()
        {
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = 0; j < SIZE; j++)
                {
                    if (mines[i, j])
                    {
                        buttons[i, j].Text = "мина!";
                        buttons[i, j].BackColor = Color.Red;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Button_Click(sender, e);
        }

        private void restartButton_Click(object sender, EventArgs e)
        {
            InitializeGame();
        }
    }
}