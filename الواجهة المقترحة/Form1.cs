using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace الواجهة_المقترحة
{
    public partial class Form1 : Form
    {
        //fields
        private Button currentbutton;
        private Random random;
        private int tempindex;
        public Form1()
        {
            InitializeComponent();
            random = new Random();  
        }

       private Color SelectThemeColor()
        {
            int index = random.Next(theme_color.colorlist.Count);
            while(tempindex== index)
            {
                index = random.Next(theme_color.colorlist.Count);
            }
            tempindex = index;
            string color = theme_color.colorlist[index];
            return ColorTranslator.FromHtml(color); 
        }
        private void Activatebutton(object btnsender)
        {
            if(btnsender != null)
            {
                if (currentbutton != (Button)btnsender)
                {DisableButton();
                    Color color = SelectThemeColor();
                    currentbutton = (Button)btnsender;
                    currentbutton.BackColor = color;
                    currentbutton.ForeColor = Color.White;
                    currentbutton.Font = new System.Drawing.Font("Tahoma", 12.5F);

                }
            }
        }
       private void DisableButton()
        {
            foreach(Control previousBtn in list.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(0, 0, 90);
                    previousBtn.ForeColor = Color.White;
                    previousBtn.Font = new System.Drawing.Font("Tahoma", 10F);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Activatebutton(sender);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Activatebutton(sender);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Activatebutton(sender);

        }
    }
}
