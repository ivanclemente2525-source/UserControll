using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserControll
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void RefreshData()
        {
            UserController userCon = new UserController();
            dataGridView1.DataSource = userCon.LoadData();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshData();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            string name = usernametxt.Text;
            string password = passwordtxt.Text;

            UserController useCon = new UserController();
            useCon.AddUser(name, password);
            RefreshData(); 
        }

        

       
    }
}
