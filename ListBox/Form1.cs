using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbContinente.Items.Add("America");
            cmbContinente.Items.Add("Europa");
            cmbContinente.Items.Add("Asia");


        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbContinente.SelectedIndex == 1)
            {
                MessageBox.Show("Debe de seleccionar un continente",
                    "Uso de ListBox");
                return;
            }

              listPais.Items.Clear();
              switch(cmbContinente.SelectedItem.ToString())
            {
                case "America":
                    listPais.Items.Add("Honduras");
                    listPais.Items.Add("Brasil");
                    listPais.Items.Add("Argentina");
                    break;

                case "Europa":
                    listPais.Items.Add("España");
                    listPais.Items.Add("Italia");
                    listPais.Items.Add("Alemania");
                    break;

                case "Asia":
                    listPais.Items.Add("China");
                    listPais.Items.Add("Japon");
                    listPais.Items.Add("Arabai Saudita");
                    break;
            }
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            if (listPais.SelectedIndex == 1)
            {
                MessageBox.Show("Debe seleccionar un pais",
                 "Uso de ListBox");
                return;
            }
            string pais = listPais.SelectedItem.ToString();
            listlista.Items.Add(pais);
            listPais.Items.Remove(pais);
        }
    }
}
