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
    public partial class AddUIForm : Form
    {
        private bool choice;
        public string NameItem;
        bool IsButtonCreatePressed;
        List<UserInput> userInputs;
        Point UILocation;
        Form1 form;

        public AddUIForm(object userInputs, Point UILocation, Form1 form)
        {
            InitializeComponent();
            rbUserInput.Checked = true;
            choice = true;
            if (userInputs is List<UserInput>) 
            { 
                this.userInputs = (List<UserInput>)userInputs;
                this.UILocation = UILocation;
                this.form = form;
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            UserInput userInput = new UserInput(tbNameItem.Text,
                UILocation);
            bool IsIntersects = false;
            foreach (UserInput item in userInputs)
            {
                if (item.Area.IntersectsWith(userInput.Area))
                {
                    IsIntersects = true;
                }
            }
            if (!IsIntersects)
            {
                userInput.addToForm(form);
                userInputs.Add(userInput);
            }
            this.Hide();
            NameItem = tbNameItem.Text;
            this.Close();
            

        }
        public bool IsUserInput()
        {
            if (rbAddFile.Checked)
            {
                choice = false;
            }
            else
            {
                choice = true;
            }
            return choice;
        }
    }
}
