using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp8
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
            RegClick(this);

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }

        private void RegClick(Control parent)
        {
            foreach(Control control in parent.Controls)
            {
                control.Click += ClickCard;
                if (control.HasChildren)
                    RegClick(control);
            }
        }

        private void ClickCard(object sender, EventArgs e)
        {
            this.OnClick(e);
        }

        public void SetData(int id)
        {
            label1.Text += id;

        }
    }
}
