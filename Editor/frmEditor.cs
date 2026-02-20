using System.Xml.Linq;

namespace Editor
{
    public partial class Form1 : Form
    {
        bool guardado = false;
        string path = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Clear();
            //configuraciones
            path = "";
            guardado = false;
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ofdEditor.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(ofdEditor.FileName))
                {
                    rtbEditor.Text = File.ReadAllText(ofdEditor.FileName);
                }

            }

        }

        public void GuardarPropiedad()
        {
            XElement xml = new XElement("Propiedades");

            xml.Add(new XElement("propiedad"),
                            new XAttribute("Id", 1),
                        new XElement("Fuente", fdTexto.Font),
                        new XElement("Color", fdTexto.Color),
                        new XElement("Fondo", cdFuente.Color)
                );

            xml.Save("propiedades.xml");
        }
        
        public void SetPropiedades()
        {
            //String fuente = rtbEditor.get;
        }

        public void GuardarTexto()
        {
            if (sfdEditor.ShowDialog() == DialogResult.OK)
            {
                path = ofdEditor.FileName;
                using (StreamWriter swArchivo = new StreamWriter(path))
                {
                    swArchivo.Write(rtbEditor.Text);
                }
            }
        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GuardarTexto();
            GuardarPropiedad();
            guardado = true;
        }

        private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fdTexto.Font = rtbEditor.Font;

            if (fdTexto.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.Font = fdTexto.Font;
            }
        }

        private void colorDeTextoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cdFuente.Color = rtbEditor.ForeColor;

            if (cdFuente.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.ForeColor = cdFuente.Color;
            }
        }

        private void colorDeFondoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cdFuente.Color = rtbEditor.BackColor;

            if(cdFuente.ShowDialog()== DialogResult.OK)
            {
                rtbEditor.BackColor = cdFuente.Color;
            }
        }
    }
}
