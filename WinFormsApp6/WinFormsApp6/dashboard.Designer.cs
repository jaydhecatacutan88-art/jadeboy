namespace WinFormsApp6
{
    partial class dashboard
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
            b1 = new Button();
            b2 = new Button();
            SuspendLayout();
            // 
            // b1
            // 
            b1.Location = new Point(171, 164);
            b1.Name = "b1";
            b1.Size = new Size(166, 67);
            b1.TabIndex = 0;
            b1.Text = " Register Student";
            b1.UseVisualStyleBackColor = true;
            // 
            // b2
            // 
            b2.Location = new Point(419, 164);
            b2.Name = "b2";
            b2.Size = new Size(146, 67);
            b2.TabIndex = 1;
            b2.Text = "Student List";
            b2.UseVisualStyleBackColor = true;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(b2);
            Controls.Add(b1);
            Name = "dashboard";
            Text = "dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button b1;
        private Button b2;
    }
}