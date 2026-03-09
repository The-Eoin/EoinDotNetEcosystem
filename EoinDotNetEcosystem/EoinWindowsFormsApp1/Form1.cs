using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EoinWindowsFormsApp1
{
    public partial class Form1 : Form
    {
        List<Job> _Jobs = new List<Job>
        {
            new Job { Id = 1, Title = "job 1", StartDate = DateTime.Now.AddDays(1), EndDate = DateTime.Now.AddDays(2)},
            new Job { Id = 2, Title = "job 2", StartDate = DateTime.Now.AddDays(2), EndDate = DateTime.Now.AddDays(3)},
            new Job { Id = 3, Title = "job 3", StartDate = DateTime.Now.AddDays(3), EndDate = DateTime.Now.AddDays(4)},
            new Job { Id = 4, Title = "job 4", StartDate = DateTime.Now.AddDays(4), EndDate = DateTime.Now.AddDays(5)}
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DrawSomething();
        }

        private void DrawSomething()
        {
            using (var blueBrush = new SolidBrush(Color.Blue))
            {
                using (var graphics = CreateGraphics())
                {
                    graphics.FillRectangle(blueBrush, new Rectangle(10, 10, 100, 100));
                    // graphics.DrawString(SharedClassLibrary.SharedClass.GetCurrentAssemblyLocation(),
                        // this.Font, blueBrush, new Point(125, 125));
                    graphics.DrawString("29/02/19",
                        this.Font, blueBrush, new Point(125, 125));
                }
            }
        }

        private void JobsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Mediator.GetInstance().OnJobChanged(this, (Job)JobsComboBox.SelectedItem);
        }
    }
}
