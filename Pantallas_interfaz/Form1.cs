using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pantallas_interfaz
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void accesoriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAccesorios accesoriosForm = new frmAccesorios();
            accesoriosForm.Show();
        }

        private void productosHigieneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHigiene higieneForm = new frmHigiene();
            higieneForm.Show();
        }

        private void comidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmComida comidaForm = new frmComida();
            comidaForm.Show();
        }
    }
}

    


    

