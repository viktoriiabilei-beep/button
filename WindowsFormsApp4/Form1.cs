using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        int y = 50; 
        int counter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            if (counter % 2 == 0)
            {
                Button b = new Button();
                b.Text = "Я кнопка";       
                b.Location = new Point(150, y);
                b.Parent = this;            
            }
            else
            {
                TextBox t = new TextBox();
                t.Multiline = true;
                t.Text = "Я поле";
                t.Location = new Point(150, y);
                t.Parent = this;
            }

            y += 40;
            counter++;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
              
                if (c is TextBox)
                {
   
                    (c as TextBox).Height = (c as TextBox).Height * 2;
                }
            }
        }
    }
}
