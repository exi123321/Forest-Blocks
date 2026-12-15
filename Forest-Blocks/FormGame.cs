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
    public partial class FormGame : Form
    {
        int Score = 0;
        bool isSetting = false;

        
        public FormGame()
        {
            
            InitializeComponent();
            dataGridViewfield.Rows.Add(8);
            shapefield1.Rows.Add(4);
            shapefield2.Rows.Add(4);
            shapefield3.Rows.Add(4);
        }

        private void setting_Click(object sender, EventArgs e)
        {
            isSetting = !isSetting;
            if (isSetting == false)
            {
                SettingPanel.Visible = false;
            }
            else
            {
                SettingPanel.Visible = true;
            }
        }

        private void MainMenu_Click(object sender, EventArgs e)
        {
            ForestMain forestmain = new ForestMain();
            forestmain.Show();
            this.Hide();
        }
    }
}
