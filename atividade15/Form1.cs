using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace atividade15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double n1, n2, n3;
            double menor = 0;
            n1 = double.Parse(txt_n1.Text);
            n2 = double.Parse(txt_n2.Text);
            n3 = double.Parse(txt_n3.Text);

            if (n1 < n2)
            {
                menor = n1;
            }
            else
            {
                menor = 2;

            }

            if (menor < n3) 
            {
                menor = menor;


            }
            else
            {
                menor = n3;
            }
            MessageBox.Show(menor + "");
        }
    }
}
