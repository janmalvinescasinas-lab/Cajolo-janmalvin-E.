using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication40
{
    public partial class Form1 : Form
    {
        Dictionary<string, int> _players = new Dictionary<string, int>();
        public Form1()
        {
            InitializeComponent();
            lblLeaderboard.Text = "Leaderboard:";
            lblHighest.Text = "High Score:";
        }

        private void lblAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                int ScoreAA = Int16.Parse(txtScore.Text);
            }
             catch
            {
               MessageBox.Show("Score must be numeric.");
             }
        }
        

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {   
              


        private void tsbStart_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        private void StartGame()
        {

               string Start = tsbStart.Text;
                int Reset = Int16.Parse(tsbReset.Text);
            }
        }
    }
