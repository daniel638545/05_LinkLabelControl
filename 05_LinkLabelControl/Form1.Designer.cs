namespace _05_LinkLabelControl
{
    partial class Form1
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
            this.MyLink = new System.Windows.Forms.LinkLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // MyLink
            // 
            this.MyLink.AutoSize = true;
            this.MyLink.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.MyLink.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.MyLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MyLink.ForeColor = System.Drawing.SystemColors.ControlText;
            this.MyLink.LinkColor = System.Drawing.Color.Blue;
            this.MyLink.LinkVisited = true;
            this.MyLink.Location = new System.Drawing.Point(193, 183);
            this.MyLink.Name = "MyLink";
            this.MyLink.Size = new System.Drawing.Size(375, 31);
            this.MyLink.TabIndex = 0;
            this.MyLink.TabStop = true;
            this.MyLink.Text = "Klinkni ten link, a otworzysz wp";
            this.MyLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.MyLink_LinkClicked);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(256, 301);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(249, 60);
            this.button1.TabIndex = 1;
            this.button1.Text = "Klinkji a przejdziesz na druga forme!";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.MyLink);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel MyLink;
        private System.Windows.Forms.Button button1;
    }
}

