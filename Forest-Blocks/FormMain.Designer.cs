namespace Forest_Blocks
{
    partial class ForestMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.Game = new System.Windows.Forms.Button();
            this.NameGame = new System.Windows.Forms.Label();
            this.Quit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Game
            // 
            this.Game.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Game.BackColor = System.Drawing.Color.Transparent;
            this.Game.BackgroundImage = global::Forest_Blocks.Properties.Resources.normal_button;
            this.Game.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Game.FlatAppearance.BorderSize = 0;
            this.Game.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.Game.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.Game.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Game.Font = new System.Drawing.Font("Forte", 25.8F);
            this.Game.ForeColor = System.Drawing.Color.White;
            this.Game.Location = new System.Drawing.Point(299, 156);
            this.Game.Name = "Game";
            this.Game.Size = new System.Drawing.Size(203, 66);
            this.Game.TabIndex = 0;
            this.Game.TabStop = false;
            this.Game.Text = "Game";
            this.Game.UseVisualStyleBackColor = false;
            this.Game.Click += new System.EventHandler(this.Game_Click);
            // 
            // NameGame
            // 
            this.NameGame.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.NameGame.AutoSize = true;
            this.NameGame.BackColor = System.Drawing.Color.Transparent;
            this.NameGame.Font = new System.Drawing.Font("Forte", 25.8F);
            this.NameGame.ForeColor = System.Drawing.Color.White;
            this.NameGame.Location = new System.Drawing.Point(265, 45);
            this.NameGame.Name = "NameGame";
            this.NameGame.Size = new System.Drawing.Size(271, 47);
            this.NameGame.TabIndex = 1;
            this.NameGame.Text = "Forest Blocks";
            // 
            // Quit
            // 
            this.Quit.BackColor = System.Drawing.Color.Transparent;
            this.Quit.BackgroundImage = global::Forest_Blocks.Properties.Resources.normal_button;
            this.Quit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Quit.FlatAppearance.BorderSize = 0;
            this.Quit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.Quit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.Quit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Quit.Font = new System.Drawing.Font("Forte", 25.8F);
            this.Quit.ForeColor = System.Drawing.Color.White;
            this.Quit.Location = new System.Drawing.Point(299, 228);
            this.Quit.Name = "Quit";
            this.Quit.Size = new System.Drawing.Size(203, 66);
            this.Quit.TabIndex = 2;
            this.Quit.TabStop = false;
            this.Quit.Text = "Quit";
            this.Quit.UseVisualStyleBackColor = false;
            this.Quit.Click += new System.EventHandler(this.Quit_Click);
            // 
            // ForestMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Forest_Blocks.Properties.Resources.BackGround;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Quit);
            this.Controls.Add(this.Game);
            this.Controls.Add(this.NameGame);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "ForestMain";
            this.Text = "ForestMain";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Game;
        private System.Windows.Forms.Label NameGame;
        private System.Windows.Forms.Button Quit;
    }
}

