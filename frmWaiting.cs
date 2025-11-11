using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DayTradingSystem
{
    public partial class frmWaiting : Form
    {
        Boolean mbCancelable = true;

        public frmWaiting()
        {
            InitializeComponent();
        }
        private void frmWaiting_Load(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 30;
        }

        private void frmWaiting_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(mbCancelable)
            {
                e.Cancel = true;
            }
        }
        public DialogResult DoShowDialog(IWin32Window owner)
        {
            mbCancelable = true;
            timer1.Interval = 1;
            timer1.Enabled = false;
            return ShowDialog(owner);
        }

        public void DoCloseDialog()
        {
            mbCancelable = false;
            timer1.Enabled = false;
            this.DialogResult = DialogResult.OK;
            //Close();
            //Dispose();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value = progressBar1.Value + 1;
            if (progressBar1.Value >= progressBar1.Maximum - 2)
            {
                progressBar1.Value = 1;
            }            
        }
    }
}
