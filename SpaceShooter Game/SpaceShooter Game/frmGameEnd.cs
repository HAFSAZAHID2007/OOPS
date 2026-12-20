using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceShooter_Game
{
    public partial class frmGameEnd : Form
    {
        public frmGameEnd(Image backgroundScreen)
        {
            InitializeComponent();

            if (backgroundScreen != null)
            {
                this.BackgroundImage = backgroundScreen;
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            cmdExit.Click += cmdExit_Click;
            cmdRestart.Click += cmdRestart_Click;
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void cmdRestart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}