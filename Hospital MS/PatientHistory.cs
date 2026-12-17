using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hospital_MS
{
    public partial class PatientHistory : Form
    {
        // db connection (same one used by the other forms)
        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\c#project\Hospital MS C#\db\HospitalMS.mdf"";Integrated Security=True;Connect Timeout=30");

        public PatientHistory()
        {
            InitializeComponent();
        }

        private void ClearDetails()
        {
            valName.Text = valAge.Text = valGender.Text = "-";
            valPhone.Text = valBlood.Text = valMajor.Text = "-";
            dgvHistory.DataSource = null;
        }

        private void txtPatientId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // no "ding" sound
                btnSearch_Click(sender, EventArgs.Empty);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int pid;
            if (!int.TryParse(txtPatientId.Text.Trim(), out pid))
            {
                MessageBox.Show("Please enter a valid numeric Patient ID.");
                return;
            }

            try
            {
                Con.Open();

                // 1) patient details
                string patientSql = "select PName, PAge, PGen, PPhone, BloodGroup, MajorDisease from Patient where PId = @id";
                using (SqlCommand cmd = new SqlCommand(patientSql, Con))
                {
                    cmd.Parameters.AddWithValue("@id", pid);
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read())
                        {
                            ClearDetails();
                            lblCount.Text = "No patient found with ID " + pid + ".";
                            MessageBox.Show("No patient found with ID " + pid + ".");
                            return;
                        }
                        valName.Text = rdr["PName"].ToString();
                        valAge.Text = rdr["PAge"].ToString();
                        valGender.Text = rdr["PGen"].ToString();
                        valPhone.Text = rdr["PPhone"].ToString();
                        valBlood.Text = rdr["BloodGroup"].ToString();
                        valMajor.Text = rdr["MajorDisease"].ToString();
                    }
                }

                // 2) diagnosis history of that patient (newest first)
                string historySql =
                    "select DID as [Diagnosis ID], Symptoms, DiagnosticTest as [Diagnostic Test], Medicines " +
                    "from Diagnosis where PatientId = @id order by DID desc";
                using (SqlDataAdapter sda = new SqlDataAdapter(historySql, Con))
                {
                    sda.SelectCommand.Parameters.AddWithValue("@id", pid);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    dgvHistory.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        lblCount.Text = "This patient has no diagnosis records yet.";
                    else
                        lblCount.Text = "Total diagnosis records: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Con.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPatientId.Text = "";
            ClearDetails();
            lblCount.Text = "Enter a Patient ID and press Search.";
            txtPatientId.Focus();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Home obj = new Home();
            obj.Show();
            this.Hide();
        }

        private void btnCross_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}