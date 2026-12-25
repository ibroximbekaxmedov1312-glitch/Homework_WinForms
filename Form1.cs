
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Homework_WinForms
{
    public partial class Form1 : Form
    {
        private Button button1;
        private Button button2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label1;

        public Form1()
        {
            this.Text = "My Homework";
            this.Size = new Size(450, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            button1 = new Button();
            button1.Text = "Change Color";
            button1.Location = new Point(30, 30);
            button1.Size = new Size(150, 35);
            button1.Click += button1_Click;
            this.Controls.Add(button1);

            label1 = new Label();
            label1.Text = "Enter a number:";
            label1.Location = new Point(30, 100);
            label1.Size = new Size(120, 25);
            this.Controls.Add(label1);

            textBox1 = new TextBox();
            textBox1.Location = new Point(160, 100);
            this.Controls.Add(textBox1);

            button2 = new Button();
            button2.Text = "Multiply";
            button2.Location = new Point(30, 140);
            button2.Size = new Size(150, 35);
            button2.Click += button2_Click;
            this.Controls.Add(button2);

            textBox2 = new TextBox();
            textBox2.Location = new Point(30, 200);
            textBox2.Size = new Size(350, 180);
            textBox2.Multiline = true;
            textBox2.ReadOnly = true;
            this.Controls.Add(textBox2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.LightBlue;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int number;

            if (int.TryParse(textBox1.Text, out number))
            {
                textBox2.Clear();

                for (int i = 1; i <= 10; i++)
                {
                    textBox2.AppendText(
                        number + " x " + i + " = " +
                        (number * i) + Environment.NewLine
                    );
                }
            }
            else
            {
                MessageBox.Show("Enter a valid number!");
            }
        }
    }
}
