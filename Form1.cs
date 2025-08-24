using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tic_Tac_Toe
{
    public partial class Form1 : Form
    {
        enum enPlayer { Player1, Player2 , Draw, InProgres };
        
        enPlayer _Winner;
        enPlayer _CurrentPlayer;
        PictureBox[] pictureBoxes;

        public Form1()
        {
            InitializeComponent();
        }
        void Restart()
        {
            foreach (var item in pictureBoxes)
            {
                item.Image = Properties.Resources.question_mark_96;
                item.Tag = "Empty";
                item.BackColor = Color.Transparent;
            }
            _CurrentPlayer = enPlayer.Player1;
            _Winner = enPlayer.InProgres;
            lblWinner.Text = GetWinnerText();
            lblTurn.Text=CurrentPlayerText();

        }
        string GetWinnerText()
        {
            switch(_Winner)
            {
                case enPlayer.Player1:
                    return "Player 1";
                case enPlayer.Player2:
                    return "Computer";
                case enPlayer.Draw:
                    return "Draw";
                case enPlayer.InProgres:
                    return "In Progress";
                    default:
                    return "";

            }
        }
        bool IsDraw()
        {
            bool isDraw = pictureBoxes.All(pb => pb.Tag.ToString() != "Empty");

            if (isDraw)
            {
                _Winner = enPlayer.Draw;
                return true;
            }
            return false;
        }
        void ShowWinner()
        {
            MessageBox.Show($"{GetWinnerText()} Wins","GameOver",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        bool CheckWinner()
        {
            int[,] WinningPosition =
            {
                {0,1,2 },
                {3,4,5 },
                {6,7,8 },
                {0,3,6 },
                {1,4,7},
                {2,5,8},
                {0,4,8 },
                {2,4,6 }

            };
            for (int i = 0; i < WinningPosition.GetLength(0); i++)
            {
                int a= WinningPosition[i,0];
                int b= WinningPosition[i,1];
                int c= WinningPosition[i,2];
                if (pictureBoxes[a].Tag==pictureBoxes[b].Tag && pictureBoxes[b].Tag == pictureBoxes[c].Tag && pictureBoxes[a].Tag!= "Empty")
                {
                    pictureBoxes[a].BackColor = Color.LightGreen;
                    pictureBoxes[b].BackColor = Color.LightGreen;
                    pictureBoxes[c].BackColor = Color.LightGreen;
                    _Winner = (pictureBoxes[a].Tag.ToString() == "X") ? enPlayer.Player1 : enPlayer.Player2;
                    lblWinner.Text = GetWinnerText();
                    ShowWinner();

                    return true;
                }
            }
            if(!IsDraw())
            {
                _Winner = enPlayer.InProgres;
            }
            lblWinner.Text =GetWinnerText();
            return false;
        }
        bool CheckIfLegal(object sender)
        {
                
            if (((PictureBox)sender).Tag != "Empty")
            {
                MessageBox.Show("You Cant Choose The same Box Again","Wrong Move",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return false;
            }
            if(_Winner!= enPlayer.InProgres)
                return false;
            return true;
        }
        void NextTurn()
        {
            _CurrentPlayer = (_CurrentPlayer == enPlayer.Player1)? enPlayer.Player2 : enPlayer.Player1;
        }
        string CurrentPlayerText()
        {
            return _CurrentPlayer == enPlayer.Player1 ?  "Player 1" :  "Computer";
        }
        void CumputerChoice()
        {
            Random random = new Random();
            List<int> AvailableIndexes= new List<int>();
            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                if (pictureBoxes[i].Tag.ToString()== "Empty")
                {
                    AvailableIndexes.Add(i);
                }
            }
            if (AvailableIndexes.Count > 0)
            {
                int RandomIndex = random.Next(AvailableIndexes.Count);
                int Choice = AvailableIndexes[RandomIndex]; ;
                PictureBox_Click(pictureBoxes[Choice], EventArgs.Empty);
            }
        }
        void ChangePic(object sender)
        {

            if(!CheckIfLegal(sender))
            {
                return;
            }
            PictureBox pb = (PictureBox)sender;
            if (_CurrentPlayer == enPlayer.Player1)
            {
                pb.Image = Properties.Resources.X;
                pb.Tag = "X";
            }
            else
            {
                pb.Image = Properties.Resources.O;
                pb.Tag = "O";
            }
            if(!CheckWinner()) 
    {
                NextTurn();
                lblTurn.Text = CurrentPlayerText();
            }
           
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White = Color.FromArgb(255, 255, 255, 255);
            Pen pen = new Pen(White);
            pen.Width = 10;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            // الخطوط الأفقيّة
            e.Graphics.DrawLine(pen, 400, 210, 800, 210);
            e.Graphics.DrawLine(pen, 400, 370, 800, 370);

            // الخطوط العموديّة
            e.Graphics.DrawLine(pen, 500, 100, 500, 500);
            e.Graphics.DrawLine(pen, 700, 100, 700, 500);

        }

        private void btnRestart_Click(object sender, EventArgs e)
        {

            Restart();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBoxes = new PictureBox[]
            {
                pictureBox1,
                pictureBox2,
                pictureBox3,
                pictureBox4,
                pictureBox5,
                pictureBox6,
                pictureBox7,
                pictureBox8,
                pictureBox9
            };
            Restart();
            foreach (var pb in pictureBoxes)
            {
                pb.Click += PictureBox_Click;
            }
        }
        private async void PictureBox_Click(object sender, EventArgs e)
        {
            ChangePic(sender);
            
            if (_CurrentPlayer == enPlayer.Player2 && _Winner == enPlayer.InProgres)
            {
                await Task.Delay(400);
                CumputerChoice ();
            }
        }

      
    }
}
