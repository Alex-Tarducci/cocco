using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gioco_tavolo
{
    public partial class Form1 : Form
    {
        private bool turnoG1 = true;


        private bool g1VersoDestra = true;
        private bool g2VersoDestra = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pct_pedina1.Location = new Point(22, 395);
            pct_pedina2.Location = new Point(22, 395);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int tiro = new Random().Next(1, 7);
            label1.Text = tiro.ToString();


            switch (tiro)
            {
                case 1: pictureBox1.Image = Properties.Resources.dice1; break;
                case 2: pictureBox1.Image = Properties.Resources.dice2; break;
                case 3: pictureBox1.Image = Properties.Resources.dice3; break;
                case 4: pictureBox1.Image = Properties.Resources.dice4; break;
                case 5: pictureBox1.Image = Properties.Resources.dice5; break;
                case 6: pictureBox1.Image = Properties.Resources.dice6; break;
            }

            for (int i = 0; i < tiro; i++)
            {
                if (turnoG1)
                {
                    // =================== MUOVE LA PEDINA 1 ===================
                    if (g1VersoDestra)
                    {
                        if (pct_pedina1.Left + 54 >= 645)
                        {
                            // 1. Arriva dritto sul bordo destro
                            pct_pedina1.Left = 645;
                            pct_pedina1.Refresh();
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(100);

                            // 2. Salta in verticale dritta verso l'alto
                            pct_pedina1.Top -= 40;
                            g1VersoDestra = false; // Inverte la marcia
                        }
                        else
                        {
                            pct_pedina1.Left += 54;
                        }
                    }
                    else
                    {
                        if (pct_pedina1.Left - 54 <= 32)
                        {
                            // 1. Arriva dritto sul bordo sinistro
                            pct_pedina1.Left = 32;
                            pct_pedina1.Refresh();
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(100);

                            // 2. Salta in verticale dritta verso l'alto
                            pct_pedina1.Top -= 40;
                            g1VersoDestra = true; // Inverte la marcia
                        }
                        else
                        {
                            pct_pedina1.Left -= 54;
                        }
                    }

                    pct_pedina1.Refresh();
                }
                else
                {
                    // =================== MUOVE LA PEDINA 2 ===================
                    if (g2VersoDestra)
                    {
                        if (pct_pedina2.Left + 54 >= 645)
                        {
                            pct_pedina2.Left = 645;
                            pct_pedina2.Refresh();
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(100);

                            pct_pedina2.Top -= 40;
                            g2VersoDestra = false;
                        }
                        else
                        {
                            pct_pedina2.Left += 54;
                        }
                    }
                    else
                    {
                        if (pct_pedina2.Left - 54 <= 32)
                        {
                            pct_pedina2.Left = 32;
                            pct_pedina2.Refresh();
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(100);

                            pct_pedina2.Top -= 40;
                            g2VersoDestra = true;
                        }
                        else
                        {
                            pct_pedina2.Left -= 54;
                        }
                    }

                    pct_pedina2.Refresh();
                }

                Application.DoEvents();
                System.Threading.Thread.Sleep(200);
            }

            // 4. Inverte il turno per il prossimo lancio
            turnoG1 = !turnoG1;
        }
    }
}