using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExtendUI
{
    public partial class SaveSet : Form
    {
        Form1 form;
        public SaveSet(Form1 form) 
        {
            InitializeComponent();
            this.form = form;
        }

        private void btAliasName_Click(object sender, EventArgs e)
        {
            List<string> list = new List<string>();
            string name = form.GetDbName();
            DBWorker dbA = new DBWorker(name);
            list = dbA.RiderBd();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == tbAliasName.Text)
                {
                    MessageBox.Show("Такое имя уже есть!");
                    return;
                }
            }
           
            form.SaveSeting(tbAliasName.Text);
            this.Hide();
        }

        private void SaveSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }
    }
}
