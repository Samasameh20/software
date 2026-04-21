namespace software
{
    partial class main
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
            this.registration = new System.Windows.Forms.Button();
            this.student = new System.Windows.Forms.Button();
            this.instructor = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // registration
            // 
            this.registration.Location = new System.Drawing.Point(299, 84);
            this.registration.Name = "registration";
            this.registration.Size = new System.Drawing.Size(163, 44);
            this.registration.TabIndex = 0;
            this.registration.Text = "register";
            this.registration.UseVisualStyleBackColor = true;
            this.registration.Click += new System.EventHandler(this.registration_Click);
            // 
            // student
            // 
            this.student.Location = new System.Drawing.Point(299, 170);
            this.student.Name = "student";
            this.student.Size = new System.Drawing.Size(158, 46);
            this.student.TabIndex = 1;
            this.student.Text = "student";
            this.student.UseVisualStyleBackColor = true;
            this.student.Click += new System.EventHandler(this.student_Click);
            // 
            // instructor
            // 
            this.instructor.Location = new System.Drawing.Point(299, 247);
            this.instructor.Name = "instructor";
            this.instructor.Size = new System.Drawing.Size(155, 50);
            this.instructor.TabIndex = 2;
            this.instructor.Text = "instructor";
            this.instructor.UseVisualStyleBackColor = true;
            this.instructor.Click += new System.EventHandler(this.instructor_Click);
            // 
            // main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.instructor);
            this.Controls.Add(this.student);
            this.Controls.Add(this.registration);
            this.Name = "main";
            this.Text = "main";
            this.Load += new System.EventHandler(this.main_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button registration;
        private System.Windows.Forms.Button student;
        private System.Windows.Forms.Button instructor;
    }
}