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
        int giocatoreCorrente;
        private bool turnoG1 = true;     
        private bool versoDestra = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int tiro = new Random().Next(1, 7);
            label1.Text = tiro.ToString();


            switch (tiro)
            {
                case 1:
                    pictureBox1.Image = Properties.Resources.dice1;
                    break;
                case 2:
                    pictureBox1.Image = Properties.Resources.dice2;
                    break;
                case 3:
                    pictureBox1.Image = Properties.Resources.dice3;
                    break;
                case 4:
                    pictureBox1.Image = Properties.Resources.dice4;
                    break;
                case 5:
                    pictureBox1.Image = Properties.Resources.dice5;
                    break;
                case 6:
                    pictureBox1.Image = Properties.Resources.dice6;
                    break;
            }
            for (int i = 0; i < tiro; i++)
            {
                // Sposta la pedina verso destra di 30 pixel a ogni saltello
                pct_pedina1.Left += 30;

                // Se la pedina arriva in fondo al tabellone, la riporta all'inizio (a sinistra)
                if (pct_pedina1.Left > pct_pedina1.Width - 50)
                {
                    pct_pedina1.Left = 10;
                }

                // Aggiorna la grafica in tempo reale per vedere i saltelli
                pct_pedina1.Refresh();
                Application.DoEvents();
                System.Threading.Thread.Sleep(200);
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            int tiro = new Random().Next(1, 7);
            
            for (int i = 0; i < tiro; i++)
            {
                pct_pedina1.Left += 58;

                
               

                pct_pedina1.Refresh();
                Application.DoEvents();
                System.Threading.Thread.Sleep(200);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int tiro = new Random().Next(1, 7);

            for (int i = 0; i < tiro; i++)
            {
                pct_pedina2.Left += 58;

                

                pct_pedina2.Refresh();
                Application.DoEvents();
                System.Threading.Thread.Sleep(200);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pct_pedina1.Location = new Point(32, 395);

            
            pct_pedina2.Location = new Point(32, 395);
        }
    }
    
}
