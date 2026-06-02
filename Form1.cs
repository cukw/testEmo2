using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using WindowsFormsApp8.models;

namespace WindowsFormsApp8
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=172.19.235.170;Initial Catalog=demo_zyuzin;User ID=stud;Password=1234;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            List<Class1> items = new List<Class1>();
            using (var con = new SqlConnection(connectionString))
            {
                 con.Open();
                using(var com = new SqlCommand("select * from Товары", con))
                {
                    using(var reader =  com.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            items.Add(new Class1(reader.GetInt32(0)));
                        }
                    }
                }
            }

            foreach(var item in items)
            {
                UserControl1 uc = new UserControl1();
                uc.SetData(item.id);

                uc.Tag = item;
                uc.Click += ClickCard;
                flowLayoutPanel1.Controls.Add(uc);
            }
        }
        private void ClickCard(object sender, EventArgs e)
        {
            
            UserControl1 uc = sender as UserControl1;
            var info = (Class1)uc.Tag;
            MessageBox.Show((info.id).ToString());

        }
    }
}
