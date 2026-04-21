using Oracle.DataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace software
{
    public partial class StudentForm : Form
    {
        string ordb = "Data Source=localhost:1521/orcl;User Id=Coursera;Password=sama";
        OracleConnection conn;

        int userId = 0;

        OracleDataAdapter adapter;
        DataSet ds;

        public StudentForm()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
            conn.Open();

            LoadCourses();
        }

        
        private void LoadCourses()
        {
            comboBox1.Items.Clear();

            OracleCommand cmd = new OracleCommand("Get_All_Courses", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;

            cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                comboBox1.Items.Add(dr["course_name"].ToString());
            }

            dr.Close();
        }

       
      

       
        private void search_button_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Select a course first");
                return;
            }

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;

            cmd.CommandText = "SELECT description FROM Coursera_Courses WHERE course_name = :name";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.Add("name", OracleDbType.Varchar2).Value = comboBox1.SelectedItem.ToString();

            OracleDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
                txt_result.Text = dr["description"].ToString();
            else
                txt_result.Text = "Course not found";

            dr.Close();
        }

      
        private void Enroll_Click(object sender, EventArgs e)
        {
            if (userId == 0)
            {
                MessageBox.Show("Enter student ID first");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Select a course first");
                return;
            }

            string courseName = comboBox1.SelectedItem.ToString();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;

            cmd.CommandText = "SELECT course_id FROM Coursera_Courses WHERE course_name = :name";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.Add("name", OracleDbType.Varchar2).Value = courseName;

            OracleDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int courseId = Convert.ToInt32(dr[0]);

                Payment p = new Payment(userId, courseId, courseName);

                this.Hide();
                p.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Course not found");
            }

            dr.Close();
        }

        
        private void btnShowEnrolledCourses_Click(object sender, EventArgs e)
        {
            if (userId == 0)
            {
                MessageBox.Show("Enter student ID first");
                return;
            }

            try
            {
                ds = new DataSet();

                using (OracleConnection con = new OracleConnection(ordb))
                {
                    using (OracleCommand cmd = new OracleCommand("Get_Enrolled_Courses", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.BindByName = true;

                        cmd.Parameters.Add("p_user_id", OracleDbType.Int32).Value = userId;
                        cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                        adapter = new OracleDataAdapter(cmd);
                        adapter.Fill(ds);

                        dgvCourses.DataSource = ds.Tables[0];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

       

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {
           
        }

        private void label2_Click(object sender, EventArgs e)
        {
           
        }

        private void id_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void id_Click(object sender, EventArgs e)
        {
           
        }

        private void txt_result_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

       
        private void StudentForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (conn != null)
                conn.Close();
        }
        private void id_t_Click(object sender, EventArgs e)
        {
            if (id.Text == "")
            {
                MessageBox.Show("Enter student ID");
                return;
            }

            try
            {
                userId = Convert.ToInt32(id.Text);
                MessageBox.Show("Student ID set: " + userId);
            }
            catch
            {
                MessageBox.Show("Invalid ID");
            }
        }
    }
}
