using Microsoft.Data.SqlClient;
using System.Data;

namespace NomSan
{
    public partial class FormNom : Form
    {
        int songosonId = 0;
        public FormNom()
        {
            InitializeComponent();
        }
        private void FormNom_Load(object sender, EventArgs e)
        {
            NomUnshih("");
        }
        private void NomUnshih(string hai)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Holbolt.ConnStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "select Id, Ner, Zohiolch, HevlesenOn, Too from Nom " +
                    "where Ner like @hai or Zohiolch like @hai order by Id", con);
                cmd.Parameters.AddWithValue("@hai", "%" + hai + "%");

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            dgvNom.DataSource = dt;
            lblNiit.Text = "Нийт: " + dt.Rows.Count + " ном";
            dgvNom.Columns["Id"].HeaderText = "№";
            dgvNom.Columns["Ner"].HeaderText = "Номын нэр";
            dgvNom.Columns["Zohiolch"].HeaderText = "Зохиолч";
            dgvNom.Columns["HevlesenOn"].HeaderText = "Он";
            dgvNom.Columns["Too"].HeaderText = "Тоо";

            dgvNom.Columns["Id"].FillWeight = 12;
            dgvNom.Columns["Ner"].FillWeight = 45;
            dgvNom.Columns["Zohiolch"].FillWeight = 35;
            dgvNom.Columns["HevlesenOn"].FillWeight = 15;
            dgvNom.Columns["Too"].FillWeight = 12;

            dgvNom.ClearSelection();
        }
        private void Ajilluulah(SqlCommand cmd)
        {
            using (SqlConnection con = new SqlConnection(Holbolt.ConnStr))
            {
                cmd.Connection = con;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        private bool Shalgah()
        {
            if (txtNer.Text.Trim() == "" || txtZohiolch.Text.Trim() == "")
            {
                MessageBox.Show("Номын нэр, зохиолчийг оруулна уу");
                return false;
            }

            int on, too;
            if (!int.TryParse(txtOn.Text, out on) || !int.TryParse(txtToo.Text, out too))
            {
                MessageBox.Show("Он, тоо ширхэгт зөвхөн тоо оруулна уу");
                return false;
            }
            return true;
        }
        private void Parametr(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@ner", txtNer.Text.Trim());
            cmd.Parameters.AddWithValue("@zoh", txtZohiolch.Text.Trim());
            cmd.Parameters.AddWithValue("@on", int.Parse(txtOn.Text));
            cmd.Parameters.AddWithValue("@too", int.Parse(txtToo.Text));
        }
        private void btnNemeh_Click(object sender, EventArgs e)
        {
            if (!Shalgah()) return;

            SqlCommand cmd = new SqlCommand(
                "insert into Nom (Ner, Zohiolch, HevlesenOn, Too) values (@ner, @zoh, @on, @too)");
            Parametr(cmd);
            Ajilluulah(cmd);

            MessageBox.Show("Ном нэмэгдлээ");
            Tseverleh();
            NomUnshih(txtHaih.Text);
        }
        private void btnZasah_Click(object sender, EventArgs e)
        {
            if (songosonId == 0)
            {
                MessageBox.Show("Засах номоо жагсаалтаас сонгоно уу");
                return;
            }
            if (!Shalgah()) return;

            SqlCommand cmd = new SqlCommand(
                "update Nom set Ner = @ner, Zohiolch = @zoh, HevlesenOn = @on, Too = @too where Id = @id");
            Parametr(cmd);
            cmd.Parameters.AddWithValue("@id", songosonId);
            Ajilluulah(cmd);

            MessageBox.Show("Ном засагдлаа");
            Tseverleh();
            NomUnshih(txtHaih.Text);
        }
        private void btnUstgah_Click(object sender, EventArgs e)
        {
            if (songosonId == 0)
            {
                MessageBox.Show("Устгах номоо жагсаалтаас сонгоно уу");
                return;
            }

            DialogResult hariu = MessageBox.Show(
                "\"" + txtNer.Text + "\" номыг устгах уу?", "Устгах",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hariu != DialogResult.Yes) return;

            SqlCommand cmd = new SqlCommand("delete from Nom where Id = @id");
            cmd.Parameters.AddWithValue("@id", songosonId);
            Ajilluulah(cmd);

            MessageBox.Show("Ном устгагдлаа");
            Tseverleh();
            NomUnshih(txtHaih.Text);
        }
        private void btnTseverleh_Click(object sender, EventArgs e)
        {
            Tseverleh();
        }

        private void Tseverleh()
        {
            txtNer.Clear();
            txtZohiolch.Clear();
            txtOn.Clear();
            txtToo.Clear();
            songosonId = 0;
            dgvNom.ClearSelection();
            txtNer.Focus();
        }
        private void txtHaih_TextChanged(object sender, EventArgs e)
        {
            NomUnshih(txtHaih.Text);
        }
        private void dgvNom_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow mor = dgvNom.Rows[e.RowIndex];
            songosonId = Convert.ToInt32(mor.Cells["Id"].Value);
            txtNer.Text = mor.Cells["Ner"].Value.ToString();
            txtZohiolch.Text = mor.Cells["Zohiolch"].Value.ToString();
            txtOn.Text = mor.Cells["HevlesenOn"].Value.ToString();
            txtToo.Text = mor.Cells["Too"].Value.ToString();
        }
    }
}
