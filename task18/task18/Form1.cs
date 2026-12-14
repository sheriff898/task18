using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace task18
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int qalanVaxt = 30;
        Random tesadufi = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void UlduzuYerlesdir()
        {
            int enAzX = 0;
            int enCoxX = this.ClientSize.Width - button2.Width;
            int enAzY = panel1.Height;
            int enCoxY = this.ClientSize.Height - button2.Height;

            int yeniX = tesadufi.Next(enAzX, Math.Max(enAzX + 1, enCoxX));
            int yeniY = tesadufi.Next(enAzY, Math.Max(enAzY + 1, enCoxY));

            button2.Location = new Point(yeniX, yeniY);
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            xal = 0;
            qalanVaxt = 30;

            label2.Text = xal.ToString();
            label4.Text = qalanVaxt.ToString();

            button1.Enabled = false;
            button2.Visible = true;

            UlduzuYerlesdir();

            timer1.Start();
            timer2.Start();
        }

        
        private void timer2_Tick(object sender, EventArgs e)
        {
            UlduzuYerlesdir();
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            xal++;
            label2.Text = xal.ToString();

            timer2.Stop();
            UlduzuYerlesdir();
            timer2.Start();
        }

        
        private void timer1_Tick(object sender, EventArgs e)
        {
            qalanVaxt--;
            label4.Text = qalanVaxt.ToString();

            if (qalanVaxt <= 0)
            {
                timer1.Stop();
                timer2.Stop();
                button2.Visible = false;
                button1.Enabled = true;

                MessageBox.Show("Oyun bitdi! Yekun xalınız: " + xal, "Nəticə", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}