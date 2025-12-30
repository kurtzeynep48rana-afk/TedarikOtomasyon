using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TedarikOtomasyonu
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            FrmUrunEkle frm = new FrmUrunEkle();
            frm.ShowDialog();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            panelAna.Controls.Clear(); 

            FrmTedarikciListele frm = new FrmTedarikciListele();
            frm.TopLevel = false;
            frm.Dock = DockStyle.Fill; 

            panelAna.Controls.Add(frm); 
            frm.Show();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }
        private void FrmAnaMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnUrun_Click(object sender, EventArgs e)
        {
            panelAna.Controls.Clear();

            FrmUrunler frm = new FrmUrunler();

            frm.TopLevel = false;             
            frm.FormBorderStyle = FormBorderStyle.None; 
            frm.Dock = DockStyle.Fill;        

            panelAna.Controls.Add(frm);
            frm.Show();
        }
    }
}