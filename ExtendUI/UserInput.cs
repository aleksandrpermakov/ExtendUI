using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExtendUI

{
    internal class UserInput
    {
        // Экземпляр класса - полен ввода Label + TextBox
        string name;
        // Верхняя левая точка
        Point point;
        public Point ElementsPoint { get { return point; } }
        // Высота элементов
        int height /*= 38*/;
        // Максимальную длину TextBox
        int tbLenght;
        // Ссылка на TextBox
        TextBox textBox;
        // Максимальную длину Label
        int lbLenght;
        // Ссылка на Label
        Label label;
        // Размер шрифта
        int fontSize;
        // Отступ между Label и TextBox
        int horizontalSpace;
        // Вертикальный отступ между Label и TextBox
        int verticalSpace;
        // Прямоугольная область пользовательского ввода
        Rectangle area;
        //  Количество сохраняемых служебных элементов
        int savedElements; 
        public int SavedElements { get { return savedElements; } }
        public string NameElement
        {
            get { return label.Text; }
        }
        public Rectangle Area { get { return area; } }

        private void SetupParametrs()
        {
            height = 38;
            fontSize = 18;
            horizontalSpace = 10;
            verticalSpace = 5;
            textBox.Multiline = true;
            textBox.ScrollBars = ScrollBars.Both;
            Font font = new Font("Microsoft Sans Serif", fontSize);
            textBox.Font = font;
            label.Font = font;
            textBox.Size = new Size(textBox.Size.Width, height);
            label.Size = new Size(label.Size.Width, height);
            label.Text = "Описание _ элемента";
            label.AutoSize = true;
            savedElements = 3;
        }
        
        public Object GetValue()
        {
            return textBox.Text;
        }
        public string GetValueName()
        {
            return this.label.Text;
        }
        public int GetX()
        {
            return point.X;
        }
        public int GetY()
        {
            return point.Y;
        }
        public UserInput(string name,Point point) 
        { 
            this.name = name;
            this.point = point;
            label = new Label();
            textBox = new TextBox();
            SetupParametrs();
            label.Location = new Point ( point.X , point.Y);
            textBox.Location = 
                new Point
                (point.X,
                point.Y + verticalSpace + label.Height);
            int max_long = label.Width < textBox.Width ?
                textBox.Width : 
                label.Width;
            area = new Rectangle(point, new Size(max_long,
                label.Height + textBox.Height + 2*verticalSpace));
            //label.Text = AddUIForm.NameItem;
            label.Text = name;
        }
        public UserInput(string name,Label lab,TextBox textb) 
        { 
            this.name = name;
            lab.Location = new Point(point.X, point.Y + (height * 2));
            this.label = lab;
            textb.Location = new Point(point.X + point.X, lab.Location.Y);
            this.textBox = textb;
        }
        public void addToForm ( Form form)
        {
            form.Controls.Add(label);
            form.Controls.Add(textBox);
            label.Show();
            textBox.Show();
        }
        public void RemoveFromForm ( Form form ) 
        {  
            form.Controls.Remove(label); 
            form.Controls.Remove(textBox);
        }
    }
}
