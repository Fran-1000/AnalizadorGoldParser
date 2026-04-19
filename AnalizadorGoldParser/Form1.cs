using com.calitha.goldparser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnalizadorGoldParser
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            rtbResultado.Clear();

            string entrada = txtEntrada.Text.Trim();

            if (string.IsNullOrEmpty(entrada))
            {
                rtbResultado.Text = "⚠️ Escribe un código para analizar.";
                return;
            }

            // Ruta al archivo .cgt (en la carpeta de salida del proyecto)
            string rutaCgt = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "gramatica.cgt"
            );

            try
            {
                MyParser parser = new MyParser(rutaCgt);
                parser.Parse(entrada);
                rtbResultado.Text = parser.Resultado;
            }
            catch (Exception ex)
            {
                rtbResultado.Text = $"❌ Excepción: {ex.Message}";
            }
        }
    }
}
