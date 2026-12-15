namespace Forest_Blocks
{
    partial class FormResult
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
            this.Restart = new System.Windows.Forms.Button();
            this.BestUserScore = new System.Windows.Forms.Label();
            this.UserScore = new System.Windows.Forms.Label();
            this.Quit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Restart
            // 
            this.Restart.BackColor = System.Drawing.Color.Transparent;
            this.Restart.BackgroundImage = global::Forest_Blocks.Properties.Resources.normal_button;
            this.Restart.FlatAppearance.BorderSize = 0;
            this.Restart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.Restart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.Restart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Restart.Font = new System.Drawing.Font("Forte", 25.8F);
            this.Restart.ForeColor = System.Drawing.Color.White;
            this.Restart.Location = new System.Drawing.Point(299, 260);
            this.Restart.Name = "Restart";
            this.Restart.Size = new System.Drawing.Size(203, 66);
            this.Restart.TabIndex = 0;
            this.Restart.Text = "Restart";
            this.Restart.UseVisualStyleBackColor = false;
            this.Restart.Click += new System.EventHandler(this.Restart_Click);
            // 
            // BestUserScore
            // 
            this.BestUserScore.AutoSize = true;
            this.BestUserScore.BackColor = System.Drawing.Color.Transparent;
            this.BestUserScore.Font = new System.Drawing.Font("Forte", 25.8F);
            this.BestUserScore.ForeColor = System.Drawing.Color.White;
            this.BestUserScore.Location = new System.Drawing.Point(286, 164);
            this.BestUserScore.Name = "BestUserScore";
            this.BestUserScore.Size = new System.Drawing.Size(229, 47);
            this.BestUserScore.TabIndex = 1;
            this.BestUserScore.Text = "Best Score: ";
            // 
            // UserScore
            // 
            this.UserScore.AutoSize = true;
            this.UserScore.BackColor = System.Drawing.Color.Transparent;
            this.UserScore.Font = new System.Drawing.Font("Forte", 25.8F);
            this.UserScore.ForeColor = System.Drawing.Color.White;
            this.UserScore.Location = new System.Drawing.Point(331, 65);
            this.UserScore.Name = "UserScore";
            this.UserScore.Size = new System.Drawing.Size(138, 47);
            this.UserScore.TabIndex = 2;
            this.UserScore.Text = "Score: ";
            // 
            // Quit
            // 
            this.Quit.BackColor = System.Drawing.Color.Transparent;
            this.Quit.BackgroundImage = global::Forest_Blocks.Properties.Resources.normal_button;
            this.Quit.FlatAppearance.BorderSize = 0;
            this.Quit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.Quit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.Quit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Quit.Font = new System.Drawing.Font("Forte", 25.8F);
            this.Quit.ForeColor = System.Drawing.Color.White;
            this.Quit.Location = new System.Drawing.Point(299, 332);
            this.Quit.Name = "Quit";
            this.Quit.Size = new System.Drawing.Size(203, 66);
            this.Quit.TabIndex = 3;
            this.Quit.Text = "Quit";
            this.Quit.UseVisualStyleBackColor = false;
            this.Quit.Click += new System.EventHandler(this.Quit_Click);
            // 
            // FormResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Forest_Blocks.Properties.Resources.BackGround;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Quit);
            this.Controls.Add(this.UserScore);
            this.Controls.Add(this.BestUserScore);
            this.Controls.Add(this.Restart);
            this.DoubleBuffered = true;
            this.Name = "FormResult";
            this.Text = "FormResult";
            this.Load += new System.EventHandler(this.FormResult_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Restart;
        private System.Windows.Forms.Label BestUserScore;
        private System.Windows.Forms.Label UserScore;
        private System.Windows.Forms.Button Quit;
    }
}