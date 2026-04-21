using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace software
{
    public partial class main : Form
    {
        public main()
        {
            InitializeComponent();
        }

        private void main_Load(object sender, EventArgs e)
        {

        }

        private void registration_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form2 r = new Form2();   
            r.ShowDialog();

            this.Show();

        }

        private void student_Click(object sender, EventArgs e)
        {
            

            this.Hide();

            StudentForm s = new StudentForm();
            s.ShowDialog();

            this.Show();
        }

        private void instructor_Click(object sender, EventArgs e)
        {
            this.Hide();

            InstructorView i = new InstructorView();
            i.ShowDialog();

            this.Show();
        }
    }
}
