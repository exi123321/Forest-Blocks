using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forest_Blocks
{
    public partial class ForestMain : Form
    {
        public ForestMain()
        {
            InitializeComponent();
        }
        private void Game_Click(object sender, EventArgs e)
        {
            FormGame formgame = new FormGame();
            formgame.Show();
            this.Hide();
        }

        private void Quit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
