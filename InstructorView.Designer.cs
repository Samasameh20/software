namespace software
{
    partial class InstructorView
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
            this.CourseListCB = new System.Windows.Forms.ComboBox();
            this.CourseDesctxt = new System.Windows.Forms.TextBox();
            this.CoursePricetxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.UpdateCIbttn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.instructor_id = new System.Windows.Forms.TextBox();
            this.id = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // CourseListCB
            // 
            this.CourseListCB.FormattingEnabled = true;
            this.CourseListCB.Location = new System.Drawing.Point(200, 93);
            this.CourseListCB.Name = "CourseListCB";
            this.CourseListCB.Size = new System.Drawing.Size(181, 24);
            this.CourseListCB.TabIndex = 0;
            // 
            // CourseDesctxt
            // 
            this.CourseDesctxt.Location = new System.Drawing.Point(200, 150);
            this.CourseDesctxt.Name = "CourseDesctxt";
            this.CourseDesctxt.Size = new System.Drawing.Size(183, 22);
            this.CourseDesctxt.TabIndex = 1;
            // 
            // CoursePricetxt
            // 
            this.CoursePricetxt.Location = new System.Drawing.Point(200, 205);
            this.CoursePricetxt.Name = "CoursePricetxt";
            this.CoursePricetxt.Size = new System.Drawing.Size(189, 22);
            this.CoursePricetxt.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "enter course name";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "course description";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(36, 211);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "course price";
            // 
            // UpdateCIbttn
            // 
            this.UpdateCIbttn.Location = new System.Drawing.Point(463, 260);
            this.UpdateCIbttn.Name = "UpdateCIbttn";
            this.UpdateCIbttn.Size = new System.Drawing.Size(207, 71);
            this.UpdateCIbttn.TabIndex = 6;
            this.UpdateCIbttn.Text = "update";
            this.UpdateCIbttn.UseVisualStyleBackColor = true;
            this.UpdateCIbttn.Click += new System.EventHandler(this.UpdateCIbttn_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "enter instructor id";
            // 
            // instructor_id
            // 
            this.instructor_id.Location = new System.Drawing.Point(201, 43);
            this.instructor_id.Name = "instructor_id";
            this.instructor_id.Size = new System.Drawing.Size(179, 22);
            this.instructor_id.TabIndex = 8;
            this.instructor_id.TextChanged += new System.EventHandler(this.instructor_id_TextChanged);
            // 
            // id
            // 
            this.id.Location = new System.Drawing.Point(410, 38);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(78, 32);
            this.id.TabIndex = 9;
            this.id.Text = "enter";
            this.id.UseVisualStyleBackColor = true;
            this.id.Click += new System.EventHandler(this.id_Click);
            // 
            // InstructorView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.id);
            this.Controls.Add(this.instructor_id);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.UpdateCIbttn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CoursePricetxt);
            this.Controls.Add(this.CourseDesctxt);
            this.Controls.Add(this.CourseListCB);
            this.Name = "InstructorView";
            this.Text = "InstructorView";
            this.Load += new System.EventHandler(this.InstructorView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox CourseListCB;
        private System.Windows.Forms.TextBox CourseDesctxt;
        private System.Windows.Forms.TextBox CoursePricetxt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button UpdateCIbttn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox instructor_id;
        private System.Windows.Forms.Button id;
    }
}