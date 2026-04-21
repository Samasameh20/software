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
    public partial class Payment : Form
    {
        OracleConnection conn;
        string ordb = "Data Source=localhost:1521/orcl;User Id=Coursera;Password=sama";

        int userId, courseId;
        public Payment(int uid, int cid, string courseName)
        {
            InitializeComponent();
            userId = uid;
            courseId = cid;

            textBox_name.Text = courseName; 
        }
        private void Payment_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GetCoursePrice";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;
            cmd.Parameters.Add("cid", OracleDbType.Int32).Value = courseId;
            cmd.Parameters.Add("p", OracleDbType.Decimal).Direction = ParameterDirection.Output;

            cmd.ExecuteNonQuery();

            textBox_payment.Text = cmd.Parameters["p"].Value.ToString();
        }

        private void Payment_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (conn != null)
                conn.Close();
        }

        private void Pay_Button_Click_1(object sender, EventArgs e)
        {
            if (textBox_num.Text == "" || textBox_CVV.Text == "" || textBox_exp.Text == "")
            {
                MessageBox.Show("Enter payment details");
                return;
            }

            try
            {
                
                OracleCommand cmdID = new OracleCommand();
                cmdID.Connection = conn;
                cmdID.CommandText = "SELECT NVL(MAX(payment_id),0) FROM Coursera_Payments";

                int paymentId = Convert.ToInt32(cmdID.ExecuteScalar()) + 1;

              
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                cmd.CommandText = @"INSERT INTO Coursera_Payments 
(payment_id, user_id, course_id, amount, payment_date, card_number, cvv, expiry_date)
VALUES(:1,:2,:3,:4,:5,:6,:7,:8)";

                cmd.Parameters.Add("1", OracleDbType.Int32).Value = paymentId;
                cmd.Parameters.Add("2", OracleDbType.Int32).Value = userId;
                cmd.Parameters.Add("3", OracleDbType.Int32).Value = courseId;
                cmd.Parameters.Add("4", OracleDbType.Int32).Value = Convert.ToInt32(textBox_payment.Text);
                cmd.Parameters.Add("5", OracleDbType.Date).Value = DateTime.Now;
                cmd.Parameters.Add("6", OracleDbType.Varchar2).Value = textBox_num.Text;
                cmd.Parameters.Add("7", OracleDbType.Varchar2).Value = textBox_CVV.Text;
                cmd.Parameters.Add("8", OracleDbType.Varchar2).Value = textBox_exp.Text;
                cmd.ExecuteNonQuery();

                
                OracleCommand cmd2 = new OracleCommand();
                cmd2.Connection = conn;
                cmd2.CommandText = "SELECT NVL(MAX(enrollment_id),0) FROM Coursera_Enrollments";

                int enrollId = Convert.ToInt32(cmd2.ExecuteScalar()) + 1;

                OracleCommand cmd3 = new OracleCommand();
                cmd3.Connection = conn;

                cmd3.CommandText = "INSERT INTO Coursera_Enrollments VALUES(:1,:2,:3,:4,SYSDATE)";
                cmd3.Parameters.Add("1", OracleDbType.Int32).Value = enrollId;
                cmd3.Parameters.Add("2", OracleDbType.Int32).Value = userId;
                cmd3.Parameters.Add("3", OracleDbType.Int32).Value = courseId;
                cmd3.Parameters.Add("4", OracleDbType.Int32).Value = paymentId;
                cmd3.ExecuteNonQuery();

              
                MessageBox.Show("Payment successful! You are enrolled.");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

      
    }
}
