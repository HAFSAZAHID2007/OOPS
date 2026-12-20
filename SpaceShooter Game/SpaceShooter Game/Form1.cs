using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpaceShooter_Game
{
    public partial class Form1 : Form
    {
        List<PictureBox> FiresKiList = new List<PictureBox>();
        List<PictureBox> EnemiesKiList = new List<PictureBox>();
        List<PictureBox> EnemyFiresKiList = new List<PictureBox>();
        List<PictureBox> MeteorsKiList = new List<PictureBox>();

        string enemy1Direction = "MovingRight";
        string enemy2Direction = "MovingRight";

        int enemyFireCounter = 0;
        int meteorCounter = 0;
        int score = 0;

        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pbPlayerHealth.Minimum = 0;
            pbPlayerHealth.Maximum = 100;
            pbPlayerHealth.Value = 100;

            score = 0;
            lblScore.Text = "Score: 0";

            CreateEnemy();
            CreateEnemy();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Player Movement
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                myPlayer.Left += 25;
            }

            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                myPlayer.Left -= 25;
            }

            // Keep Player Inside Form
            if (myPlayer.Left < 0)
                myPlayer.Left = 0;

            if (myPlayer.Right > this.ClientSize.Width)
                myPlayer.Left = this.ClientSize.Width - myPlayer.Width;

            // Player Firing
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                Image img = Properties.Resources.fireimage;

                PictureBox fire = new PictureBox();
                fire.Width = 10;
                fire.Height = 20;
                fire.BackColor = Color.Transparent;
                fire.Image = img;
                fire.SizeMode = PictureBoxSizeMode.StretchImage;

                fire.Left = myPlayer.Left + (myPlayer.Width / 2) - 5;
                fire.Top = myPlayer.Top;

                FiresKiList.Add(fire);
                this.Controls.Add(fire);
                fire.BringToFront();
            }

            // Move Player Bullets
            foreach (PictureBox fire in FiresKiList)
            {
                fire.Top -= 20;
            }

            // Remove Player Bullets Outside Form
            for (int i = FiresKiList.Count - 1; i >= 0; i--)
            {
                if (FiresKiList[i].Bottom < 0)
                {
                    this.Controls.Remove(FiresKiList[i]);
                    FiresKiList[i].Dispose();
                    FiresKiList.RemoveAt(i);
                }
            }

            // Enemy Movement
            if (EnemiesKiList.Count > 0 && EnemiesKiList[0].Visible)
                moveEnemy(EnemiesKiList[0], ref enemy1Direction);

            if (EnemiesKiList.Count > 1 && EnemiesKiList[1].Visible)
                moveEnemy(EnemiesKiList[1], ref enemy2Direction);

            // Enemy Firing
            enemyFireCounter++;

            if (enemyFireCounter >= 4)
            {
                foreach (PictureBox enemy in EnemiesKiList)
                {
                    if (enemy.Visible)
                    {
                        createEnemyFire(enemy);
                    }
                }

                enemyFireCounter = 0;
            }

            // Move Enemy Bullets
            foreach (PictureBox fire in EnemyFiresKiList)
            {
                fire.Top += 10;
            }

            // Enemy Bullet Collision With Player
            for (int i = EnemyFiresKiList.Count - 1; i >= 0; i--)
            {
                if (EnemyFiresKiList[i].Bounds.IntersectsWith(myPlayer.Bounds))
                {
                    if (pbPlayerHealth.Value > 0)
                    {
                        pbPlayerHealth.Value =
                            Math.Max(0, pbPlayerHealth.Value - 10);
                    }

                    this.Controls.Remove(EnemyFiresKiList[i]);
                    EnemyFiresKiList[i].Dispose();
                    EnemyFiresKiList.RemoveAt(i);

                    if (pbPlayerHealth.Value <= 0)
                    {
                        timer1.Stop();
                        ShowGameEnd(null);
                        return;
                    }
                }
            }

            // Remove Enemy Bullets Outside Form
            for (int i = EnemyFiresKiList.Count - 1; i >= 0; i--)
            {
                if (EnemyFiresKiList[i].Top > this.ClientSize.Height)
                {
                    this.Controls.Remove(EnemyFiresKiList[i]);
                    EnemyFiresKiList[i].Dispose();
                    EnemyFiresKiList.RemoveAt(i);
                }
            }

            // Move Health Bar With Player
            pbPlayerHealth.Left = myPlayer.Left;
            pbPlayerHealth.Top = myPlayer.Bottom + 5;

            // Player Bullet Collision With Enemy
            for (int i = FiresKiList.Count - 1; i >= 0; i--)
            {
                bool hit = false;

                foreach (PictureBox enemy in EnemiesKiList)
                {
                    if (enemy.Visible &&
                        FiresKiList[i].Bounds.IntersectsWith(enemy.Bounds))
                    {
                        enemy.Hide();
                        hit = true;
                        break;
                    }
                }

                if (hit)
                {
                    this.Controls.Remove(FiresKiList[i]);
                    FiresKiList[i].Dispose();
                    FiresKiList.RemoveAt(i);
                }
            }

            // Game Win
            if (EnemiesKiList.Count > 0 &&
                EnemiesKiList.All(enemy => !enemy.Visible))
            {
                timer1.Stop();
                ShowGameEnd(null);
                return;
            }

            // Meteor Generation
            meteorCounter++;

            if (meteorCounter >= 50)
            {
                CreateMeteor();
                meteorCounter = 0;
            }

            // Move Meteors
            foreach (PictureBox meteor in MeteorsKiList)
            {
                meteor.Top += 5;
            }

            // Meteor Collision With Player Bullets
            for (int i = FiresKiList.Count - 1; i >= 0; i--)
            {
                bool hit = false;

                for (int j = MeteorsKiList.Count - 1; j >= 0; j--)
                {
                    if (FiresKiList[i].Bounds.IntersectsWith(
                        MeteorsKiList[j].Bounds))
                    {
                        this.Controls.Remove(MeteorsKiList[j]);
                        MeteorsKiList[j].Dispose();
                        MeteorsKiList.RemoveAt(j);

                        score += 5;
                        lblScore.Text = "Score: " + score;

                        hit = true;
                        break;
                    }
                }

                if (hit)
                {
                    this.Controls.Remove(FiresKiList[i]);
                    FiresKiList[i].Dispose();
                    FiresKiList.RemoveAt(i);
                }
            }

            // Remove Meteors Outside Form
            for (int i = MeteorsKiList.Count - 1; i >= 0; i--)
            {
                if (MeteorsKiList[i].Top > this.ClientSize.Height)
                {
                    this.Controls.Remove(MeteorsKiList[i]);
                    MeteorsKiList[i].Dispose();
                    MeteorsKiList.RemoveAt(i);
                }
            }
        }

        // Create Enemy
        private void CreateEnemy()
        {
            PictureBox enemy = new PictureBox();

            enemy.Width = 60;
            enemy.Height = 60;
            enemy.Image = Properties.Resources.enemyimage;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;

            enemy.Left = EnemiesKiList.Count * 100 + 100;
            enemy.Top = 50;

            EnemiesKiList.Add(enemy);
            this.Controls.Add(enemy);
        }

        // Enemy Movement
        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {
            if (enemyDirection == "MovingRight")
            {
                enemy.Left = enemy.Left + 10;
            }

            if (enemyDirection == "MovingLeft")
            {
                enemy.Left = enemy.Left - 10;
            }

            if ((enemy.Left + enemy.Width) > this.ClientSize.Width)
            {
                enemyDirection = "MovingLeft";
            }

            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }
        }

        // Create Enemy Bullet
        private void createEnemyFire(PictureBox enemy)
        {
            PictureBox fire = new PictureBox();

            fire.Width = 10;
            fire.Height = 20;

            fire.Image = Properties.Resources.enemyfire;
            fire.SizeMode = PictureBoxSizeMode.StretchImage;
            fire.BackColor = Color.Transparent;

            fire.Left = enemy.Left + (enemy.Width / 2) - 5;
            fire.Top = enemy.Bottom;

            EnemyFiresKiList.Add(fire);
            this.Controls.Add(fire);
        }

        // Create Meteor
        private void CreateMeteor()
        {
            PictureBox meteor = new PictureBox();

            meteor.Width = 50;
            meteor.Height = 50;
            meteor.Image = Properties.Resources.meteorimage;
            meteor.SizeMode = PictureBoxSizeMode.StretchImage;
            meteor.BackColor = Color.Transparent;

            meteor.Left = random.Next(
                0,
                Math.Max(1, this.ClientSize.Width - meteor.Width));

            meteor.Top = 0;

            MeteorsKiList.Add(meteor);
            this.Controls.Add(meteor);
        }

        // Show End Game Form
        private void ShowGameEnd(Image img)
        {
            timer1.Stop();

            frmGameEnd gameOver = new frmGameEnd(img);

            DialogResult result = gameOver.ShowDialog();

            if (result == DialogResult.Yes)
            {
                this.Close();
            }

            if (result == DialogResult.No)
            {
                Restart();
            }
        }

        // Restart Game
        private void Restart()
        {
            // Reset Score
            score = 0;
            lblScore.Text = "Score: 0";

            // Remove Player Bullets
            foreach (PictureBox fire in FiresKiList)
            {
                this.Controls.Remove(fire);
                fire.Dispose();
            }

            // Remove Enemy Bullets
            foreach (PictureBox fire in EnemyFiresKiList)
            {
                this.Controls.Remove(fire);
                fire.Dispose();
            }

            // Remove Enemies
            foreach (PictureBox enemy in EnemiesKiList)
            {
                this.Controls.Remove(enemy);
                enemy.Dispose();
            }

            // Remove Meteors
            foreach (PictureBox meteor in MeteorsKiList)
            {
                this.Controls.Remove(meteor);
                meteor.Dispose();
            }

            // Clear Lists
            FiresKiList.Clear();
            EnemyFiresKiList.Clear();
            EnemiesKiList.Clear();
            MeteorsKiList.Clear();

            // Reset Directions
            enemy1Direction = "MovingRight";
            enemy2Direction = "MovingRight";

            // Reset Counters
            enemyFireCounter = 0;
            meteorCounter = 0;

            // Reset Health
            pbPlayerHealth.Value = 100;

            // Reset Player Position
            myPlayer.Left = (this.ClientSize.Width - myPlayer.Width) / 2;
            myPlayer.Top = this.ClientSize.Height - myPlayer.Height - 60;

            // Reset Health Bar Position
            pbPlayerHealth.Left = myPlayer.Left;
            pbPlayerHealth.Top = myPlayer.Bottom + 5;

            // Create Enemies Again
            CreateEnemy();
            CreateEnemy();

            // Start Game
            timer1.Start();
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}