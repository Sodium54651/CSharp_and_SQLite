using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDconnetcion3000
{
    public partial class InserterForm : Form
    {

        //private string typeTablet;


        public InserterForm(string typeTablet)
        {
            InitializeComponent();
            MessageBox.Show(typeTablet);
        }
    }
}
