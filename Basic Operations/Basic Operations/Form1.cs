using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Basic_Operations
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnDataBrowse.Enabled = false;
            btnRecSet.Enabled = false;
            globals.InitializeCompany();
        }

        private void btnChCmpDb_Click(object sender, EventArgs e)
        {
            if(globals.oCom.Connected == true)
            {
                btnDataBrowse.Enabled = true;
                btnRecSet.Enabled = true;
            }
        }
    }
}
