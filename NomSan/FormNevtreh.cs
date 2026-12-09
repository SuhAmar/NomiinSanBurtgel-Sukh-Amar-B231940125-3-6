using Microsoft.Data.SqlClient;

namespace NomSan
{
    public partial class FormNevtreh : Form
    {
        public FormNevtreh()
        {
            InitializeComponent();
        }
        private void btnNevtreh_Click(object sender, EventArgs e)
        {
            if (txtNer.Text.Trim() == "" || txtNuuts.Text == "")
            {
                MessageBox.Show("Нэр, нууц үгээ оруулна уу");
                return;
            }
            int too;
            try
            {
                using (SqlConnection con = new SqlConnection(Holbolt.ConnStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        "select count(*) from Hereglegch where Ner = @ner and NuutsUg = @nuuts", con);
                    cmd.Parameters.AddWithValue("@ner", txtNer.Text.Trim());
                    cmd.Parameters.AddWithValue("@nuuts", txtNuuts.Text);
                    con.Open();
                    too = (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сантай холбогдож чадсангүй:\n" + ex.Message);
                return;
            }
            if (too > 0)
            {
                this.Hide();
                FormNom f = new FormNom();
                f.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Нэр эсвэл нууц үг буруу байна");
                txtNuuts.Clear();
                txtNuuts.Focus();
            }
        }
    }
}
