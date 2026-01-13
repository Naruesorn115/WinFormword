namespace WinFormword
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblFullPrompt = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.btnSplit = new System.Windows.Forms.Button();
            this.lblTitlePrompt = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblFirstNamePrompt = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastNamePrompt = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHeader.Location = new System.Drawing.Point(260, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(232, 24);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "โปรแกรมแยกส่วนของชื่อ สกุล";
            
            this.lblFullPrompt.AutoSize = true;
            this.lblFullPrompt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblFullPrompt.Location = new System.Drawing.Point(50, 80);
            this.lblFullPrompt.Name = "lblFullPrompt";
            this.lblFullPrompt.Size = new System.Drawing.Size(110, 20);
            this.lblFullPrompt.TabIndex = 1;
            this.lblFullPrompt.Text = "ชื่อสกุลแบบเต็ม";
            
            this.txtFullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtFullName.Location = new System.Drawing.Point(180, 77);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(450, 26);
            this.txtFullName.TabIndex = 2;
           
            this.btnSplit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnSplit.Location = new System.Drawing.Point(650, 72);
            this.btnSplit.Name = "btnSplit";
            this.btnSplit.Size = new System.Drawing.Size(120, 40);
            this.btnSplit.TabIndex = 3;
            this.btnSplit.Text = "แยกชื่อ-สกุล";
            this.btnSplit.UseVisualStyleBackColor = true;
            this.btnSplit.Click += new System.EventHandler(this.btnSplit_Click);
            // 
            // lblTitlePrompt
            // 
            this.lblTitlePrompt.AutoSize = true;
            this.lblTitlePrompt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTitlePrompt.Location = new System.Drawing.Point(50, 160);
            this.lblTitlePrompt.Name = "lblTitlePrompt";
            this.lblTitlePrompt.Size = new System.Drawing.Size(68, 20);
            this.lblTitlePrompt.TabIndex = 4;
            this.lblTitlePrompt.Text = "คำนำหน้า";
           
            this.txtTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtTitle.Location = new System.Drawing.Point(180, 157);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(240, 26);
            this.txtTitle.TabIndex = 5;
            
            this.lblFirstNamePrompt.AutoSize = true;
            this.lblFirstNamePrompt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblFirstNamePrompt.Location = new System.Drawing.Point(50, 200);
            this.lblFirstNamePrompt.Name = "lblFirstNamePrompt";
            this.lblFirstNamePrompt.Size = new System.Drawing.Size(26, 20);
            this.lblFirstNamePrompt.TabIndex = 6;
            this.lblFirstNamePrompt.Text = "ชื่อ";
             
            this.txtFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtFirstName.Location = new System.Drawing.Point(180, 197);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(240, 26);
            this.txtFirstName.TabIndex = 7;
           
            this.lblLastNamePrompt.AutoSize = true;
            this.lblLastNamePrompt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblLastNamePrompt.Location = new System.Drawing.Point(50, 240);
            this.lblLastNamePrompt.Name = "lblLastNamePrompt";
            this.lblLastNamePrompt.Size = new System.Drawing.Size(39, 20);
            this.lblLastNamePrompt.TabIndex = 8;
            this.lblLastNamePrompt.Text = "สกุล";
            
            this.txtLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtLastName.Location = new System.Drawing.Point(180, 237);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(240, 26);
            this.txtLastName.TabIndex = 9;
           
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 350);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.lblLastNamePrompt);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblFirstNamePrompt);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitlePrompt);
            this.Controls.Add(this.btnSplit);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullPrompt);
            this.Controls.Add(this.lblHeader);
            this.Name = "Form1";
            this.Text = "โปรแกรมแยกชื่อ-สกุล";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblFullPrompt;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Button btnSplit;
        private System.Windows.Forms.Label lblTitlePrompt;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblFirstNamePrompt;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastNamePrompt;
        private System.Windows.Forms.TextBox txtLastName;
    }
}