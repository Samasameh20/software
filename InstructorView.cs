using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace software
{
    public partial class InstructorView : Form
    {
        string ordb = "Data Source=localhost:1521/orcl;User Id=Coursera;Password=sama";

        OracleDataAdapter adapter;
        OracleCommandBuilder builder;
        DataSet ds;

        int instructorId = 0;

        public InstructorView()
        {
            InitializeComponent();
        }

        private void InstructorView_Load(object sender, EventArgs e)
        {
            
        }

       
        private void btnEnterID_Click(object sender, EventArgs e)
        {
          
        }

        
        private void LoadInstructorCourses()
        {
            try
            {
                string cmd = @"SELECT course_id, course_name, description, price 
                               FROM Coursera_Courses 
                               WHERE instructor_id = :iid";

                adapter = new OracleDataAdapter(cmd, ordb);

                adapter.SelectCommand.Parameters.Add("iid", OracleDbType.Int32).Value = instructorId;

                ds = new DataSet();
                adapter.Fill(ds, "Courses");

            
                builder = new OracleCommandBuilder(adapter);

                CourseListCB.DataSource = ds.Tables["Courses"];
                CourseListCB.DisplayMember = "course_name";
                CourseListCB.ValueMember = "course_id";

                CourseListCB.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message);
            }
        }

        
        private void CourseListCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CourseListCB.SelectedIndex == -1)
            {
                CourseDesctxt.Text = "";
                CoursePricetxt.Text = "";
                return;
            }

            try
            {
                DataRowView row = (DataRowView)CourseListCB.SelectedItem;

                CourseDesctxt.Text = row["description"].ToString();
                CoursePricetxt.Text = row["price"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading course details: " + ex.Message);
            }
        }

        
        private void UpdateCIbttn_Click(object sender, EventArgs e)
        {
            if (CourseListCB.SelectedIndex == -1)
            {
                MessageBox.Show("Select a course first");
                return;
            }

            if (string.IsNullOrWhiteSpace(CourseDesctxt.Text))
            {
                MessageBox.Show("Description cannot be empty.");
                return;
            }

            if (!decimal.TryParse(CoursePricetxt.Text, out decimal price))
            {
                MessageBox.Show("Enter a valid price.");
                return;
            }

            try
            {
                DataRowView drv = (DataRowView)CourseListCB.SelectedItem;
                DataRow row = drv.Row;

                row["description"] = CourseDesctxt.Text.Trim();
                row["price"] = price;

                adapter.Update(ds, "Courses");

                MessageBox.Show("Course updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating course: " + ex.Message);
            }
        }

       
        private void UpdateCIbttn_Click_1(object sender, EventArgs e)
        {
            UpdateCIbttn_Click(sender, e);
        }
        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void CourseIDtxt_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void CourseNametxt_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void CourseDesctxt_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void CoursePricetxt_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void instructor_id_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void id_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(instructor_id.Text))
            {
                MessageBox.Show("Enter Instructor ID");
                return;
            }

            try
            {
                instructorId = Convert.ToInt32(instructor_id.Text);
                LoadInstructorCourses();
            }
            catch
            {
                MessageBox.Show("Invalid ID");
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            
        }

        private void InstructorView_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }
    }
}