namespace Proyecto8C_
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void cboLocation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string url = cboLocation.Text.Trim();

                // Si no tiene http/https, se lo agregamos automáticamente
                if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                {
                    url = "https://" + url;
                }

                webView21.Source = new Uri(url, UriKind.Absolute);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //Ir atras
            webView21.GoBack();
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            //Ir adelante
            webView21.GoForward();
        }

        private void bntGo_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(cboLocation.Text))
            {
                string url = cboLocation.Text.Trim();

                // Asegurarse de que la URL tenga esquema
                if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                {
                    url = "https://" + url;
                }

                try
                {
                    webView21.Source = new Uri(url);
                }
                catch (UriFormatException)
                {
                    MessageBox.Show("La URL ingresada no es válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
    }
}
