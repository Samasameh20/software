namespace software
{
    partial class StudentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.search_button = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.txt_result = new System.Windows.Forms.TextBox();
            this.Enroll = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvCourses = new System.Windows.Forms.DataGridView();
            this.btnShowEnrolledCourses = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.id = new System.Windows.Forms.TextBox();
            this.id_t = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search for a Course";
            // 
            // search_button
            // 
            this.search_button.Location = new System.Drawing.Point(346, 110);
            this.search_button.Name = "search_button";
            this.search_button.Size = new System.Drawing.Size(75, 23);
            this.search_button.TabIndex = 2;
            this.search_button.Text = "Search";
            this.search_button.UseVisualStyleBackColor = true;
            this.search_button.Click += new System.EventHandler(this.search_button_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(176, 110);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(149, 24);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txt_result
            // 
            this.txt_result.Location = new System.Drawing.Point(439, 107);
            this.txt_result.Name = "txt_result";
            this.txt_result.Size = new System.Drawing.Size(268, 22);
            this.txt_result.TabIndex = 4;
            // 
            // Enroll
            // 
            this.Enroll.Location = new System.Drawing.Point(713, 106);
            this.Enroll.Name = "Enroll";
            this.Enroll.Size = new System.Drawing.Size(75, 23);
            this.Enroll.TabIndex = 5;
            this.Enroll.Text = "Enroll";
            this.Enroll.UseVisualStyleBackColor = true;
            this.Enroll.Click += new System.EventHandler(this.Enroll_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 221);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "show enrolled courses";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // dgvCourses
            // 
            this.dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourses.Location = new System.Drawing.Point(176, 215);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.RowHeadersWidth = 51;
            this.dgvCourses.RowTemplate.Height = 24;
            this.dgvCourses.Size = new System.Drawing.Size(443, 173);
            this.dgvCourses.TabIndex = 7;
            // 
            // btnShowEnrolledCourses
            // 
            this.btnShowEnrolledCourses.Location = new System.Drawing.Point(643, 215);
            this.btnShowEnrolledCourses.Name = "btnShowEnrolledCourses";
            this.btnShowEnrolledCourses.Size = new System.Drawing.Size(145, 29);
            this.btnShowEnrolledCourses.TabIndex = 8;
            this.btnShowEnrolledCourses.Text = "show courses";
            this.btnShowEnrolledCourses.UseVisualStyleBackColor = true;
            this.btnShowEnrolledCourses.Click += new System.EventHandler(this.btnShowEnrolledCourses_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(29, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "enter student id";
            // 
            // id
            // 
            this.id.Location = new System.Drawing.Point(176, 35);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(142, 22);
            this.id.TabIndex = 10;
            this.id.TextChanged += new System.EventHandler(this.id_TextChanged);
            // 
            // id_t
            // 
            this.id_t.Location = new System.Drawing.Point(336, 35);
            this.id_t.Name = "id_t";
            this.id_t.Size = new System.Drawing.Size(85, 27);
            this.id_t.TabIndex = 11;
            this.id_t.Text = "enter";
            this.id_t.UseVisualStyleBackColor = true;
            this.id_t.Click += new System.EventHandler(this.id_t_Click);
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.id_t);
            this.Controls.Add(this.id);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnShowEnrolledCourses);
            this.Controls.Add(this.dgvCourses);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Enroll);
            this.Controls.Add(this.txt_result);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.search_button);
            this.Controls.Add(this.label1);
            this.Name = "StudentForm";
            this.Text = "StudentForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.StudentForm_FormClosing);
            this.Load += new System.EventHandler(this.StudentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button search_button;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox txt_result;
        private System.Windows.Forms.Button Enroll;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvCourses;
        private System.Windows.Forms.Button btnShowEnrolledCourses;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox id;
        private System.Windows.Forms.Button id_t;
    }
}