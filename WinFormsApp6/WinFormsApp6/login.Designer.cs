namespace WinFormsApp6
{
    partial class login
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
            lb1 = new Label();
            lb2 = new Label();
            txt1 = new TextBox();
            txt2 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.Location = new Point(165, 149);
            lb1.Name = "lb1";
            lb1.Size = new Size(63, 15);
            lb1.TabIndex = 0;
            lb1.Text = "Username:";
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.Location = new Point(168, 189);
            lb2.Name = "lb2";
            lb2.Size = new Size(60, 15);
            lb2.TabIndex = 1;
            lb2.Text = "Password:";
            // 
            // txt1
            // 
            txt1.Location = new Point(296, 141);
            txt1.Name = "txt1";
            txt1.Size = new Size(100, 23);
            txt1.TabIndex = 2;
            // 
            // txt2
            // 
            txt2.Location = new Point(296, 186);
            txt2.Name = "txt2";
            txt2.Size = new Size(100, 23);
            txt2.TabIndex = 3;
            txt2.Text = "Login";
            // 
            // button1
            // 
            button1.Location = new Point(309, 237);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(txt2);
            Controls.Add(txt1);
            Controls.Add(lb2);
            Controls.Add(lb1);
            Name = "login";
            Text = "login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb1;
        private Label lb2;
        private TextBox txt1;
        private TextBox txt2;
        private Button button1;
    }
}