using Oracle.DataAccess.Client;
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
    public partial class Form2 : Form
    {
        OracleConnection conn;
        string ordb = "Data Source=localhost:1521/orcl;User Id=Coursera;Password=sama";
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
            conn.Open();
        }

        private void Register_txt_Click(object sender, EventArgs e)
        {
            if (txt_username.Text == "" || txt_email.Text == "" || txt_pass.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
              
                int maxid = 0, newID = 1;

                OracleCommand command = new OracleCommand();
                command.Connection = conn;
                command.CommandText = "GetStudentID";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("SID", OracleDbType.Int32).Direction = ParameterDirection.Output;

                command.ExecuteNonQuery();

                if (command.Parameters["SID"].Value != DBNull.Value)
                {
                    maxid = Convert.ToInt32(command.Parameters["SID"].Value.ToString());
                    newID = maxid + 1;
                }

                // 2) Insert 
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                cmd.CommandText = "insert into Coursera_Users values(:id,:name,:email,:pass,:role)";
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.Add("id", OracleDbType.Int32).Value = newID;
                cmd.Parameters.Add("name", OracleDbType.Varchar2).Value = txt_username.Text.Trim();
                cmd.Parameters.Add("email", OracleDbType.Varchar2).Value = txt_email.Text.Trim();
                cmd.Parameters.Add("pass", OracleDbType.Varchar2).Value = txt_pass.Text.Trim();
                cmd.Parameters.Add("role", OracleDbType.Varchar2).Value = "Student";

                int r = cmd.ExecuteNonQuery();

                if (r > 0)
                {
                    MessageBox.Show("Registered successfully");

                    //this.Hide();

                    //StudentForm s = new StudentForm();
                    //s.ShowDialog();

                    this.Close();

                }
                else
                {
                    MessageBox.Show("Registration failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (conn != null)
                conn.Close();
        }
    }
}
