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
    public partial class Form1 : Form
    {
        List<UserInput> userInputs;
        int x;
        int y;
        int x2;
        int y2;
        int xMR;
        int yMR;
        Rectangle area;
        bool IsFormWritable;
        Color currentBackgroundColor;
        string dbFileName;
        string storageName;
        DBWorker storage;
        string br = "\r\n";
        List<string> aliasUsers;
        string aliasCurrent;
        SaveSet saveSet;
        
        public Form1()
            
        {
            InitializeComponent();
            x = 90;
            y = 90;
            this.Text = "Uxtended User Interface";
            userInputs = new List<UserInput>();
            IsFormWritable = false;
            currentBackgroundColor = this.BackColor;
            dbFileName = "Storage.db";
            storageName = "First";// не нужна
            storage = new DBWorker(dbFileName);
            aliasUsers = new List<string>();
            saveSet = new SaveSet(this);
        }
        public string GetDbName()
        { return dbFileName; }
       // public DBWorker GetStorage {  return storage; }
       public void SaveSeting ( string aliasName) 
        {
            storage.InitStorage02(aliasName, userInputs.ToArray());
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (!IsFormWritable)
            {
                return;
            }
            if (e.Button == MouseButtons.Left)
            {
                x = e.X;
                y = e.Y;
            }
            if(e.Button == MouseButtons.Right)
            {
                xMR = e.X;
                yMR = e.Y;
                this.Text = $"Добавить элемент управления в {xMR}:{yMR} ?";
                AddUIForm addUIForm = new AddUIForm(userInputs, 
                    new Point(xMR, yMR), this);
                addUIForm.Show();
                addUIForm.Focus();
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!IsFormWritable)
            {
                return;
            }
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            List<UserInput> deleteUI = new List<UserInput>();
            x2 = e.X;
            y2 = e.Y;
            int xLeft, yUp;
            int width = Math.Abs(x - x2);
            int height = Math.Abs(y - y2);

            xLeft = x < x2 ? x : x2;
            yUp = y < y2 ? y : y2;
            area = new Rectangle(xLeft, yUp, width, height);
            string foundElements = string.Empty;
            foreach (UserInput item in userInputs)
            {
                if (area.IntersectsWith(item.Area))
                {
                    foundElements += item.NameElement + br;
                    deleteUI.Add(item);
                }
            }
            if (MessageBox.Show($"Удалить {foundElements} ?", 
                "Удалить элементы",
                MessageBoxButtons.YesNo)
                == DialogResult.Yes) 
            {
                for (int i = 0; i < deleteUI.Count; i++)
                {
                    userInputs.Remove(deleteUI[i]);
                    deleteUI[i].RemoveFromForm(this);
                }
            }
        }

        private void MIOpen_Click(object sender, EventArgs e)
        {

            MessageBox.Show($"{sender.ToString()}");
        }

        private void MINew_Click(object sender, EventArgs e)
        {
            IsFormWritable = true;
            this.BackColor = Color.Green;
        }

        private void MISave_Click(object sender, EventArgs e)
        {
            IsFormWritable = false;
            this.BackColor = currentBackgroundColor;
            saveSet.Show();
            
            
        }
    }
}
