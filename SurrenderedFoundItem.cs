using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reclaim_MiniCapstone
{
    public partial class SurrenderedFoundItem : Form
    {
        private int currentUserID;
        private string currentFullName;
        private string selectedImagePath;
        public SurrenderedFoundItem()
        {
            InitializeComponent();
            btnSFISubmit.Click += btnSFISubmit_Click;
            btnSFIBack.Click += btnSFIBack_Click;

            cbSFIItemCategory.Items.AddRange(new string[]
            {
                "All Categories",
                "Accessories",
                "Gadgets/Electronics",
                "ID/Card",
                "Clothing",
                "Food",
                "Documents",
                "Bags",
                "Jewelry",
                "Others"
            });

            cbSFIItemCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSFIItemCategory.SelectedIndex = 0;

            btnSFISubmitImage.Click += btnSFISubmitImage_Click;
        }
        public SurrenderedFoundItem(int userID, string fullName)
            : this()
        {
            currentUserID = userID;
            currentFullName = fullName;

            lblSFISurrenderedBy.Text = fullName;
        }
        private void btnSFISubmitImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Found Item Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;

                    using (Image selectedImage = Image.FromFile(selectedImagePath))
                    {
                        pictureSFI.Image = new Bitmap(selectedImage);
                    }

                    pictureSFI.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnSFISubmit_Click(object sender, EventArgs e)
        {
            // VALIDATE FIELDS
            if (string.IsNullOrWhiteSpace(txtSFIItemName.Text) ||
                string.IsNullOrWhiteSpace(txtSFIItemDescription.Text) ||
                string.IsNullOrWhiteSpace(txtSFILocation.Text) ||
                string.IsNullOrWhiteSpace(txtSFIDateSurrendered.Text) ||
                cbSFIItemCategory.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(selectedImagePath))
            {
                MessageBox.Show(
                    "Please complete all fields and upload an item image.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // VALIDATE DATE
            DateTime dateSurrendered;

            if (!DateTime.TryParse(txtSFIDateSurrendered.Text.Trim(),
                out dateSurrendered))
            {
                MessageBox.Show(
                    "Please enter a valid surrender date.",
                    "Invalid Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(
                    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ReclaimDB_SHAREABLE;Integrated Security=True"))
                {
                    string query = @"
                INSERT INTO dbo.Items
                (
                    ItemType,
                    ItemName,
                    ItemCategory,
                    ItemLocation,
                    ItemDescription,
                    ItemImagePath,
                    DateReported,
                    ReportedBy,
                    UserID
                )
                VALUES
                (
                    @ItemType,
                    @ItemName,
                    @ItemCategory,
                    @ItemLocation,
                    @ItemDescription,
                    @ItemImagePath,
                    @DateReported,
                    @ReportedBy,
                    @UserID
                );";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@ItemType", SqlDbType.VarChar, 20)
                            .Value = "Found";

                        cmd.Parameters.Add("@ItemName", SqlDbType.NVarChar, 150)
                            .Value = txtSFIItemName.Text.Trim();

                        cmd.Parameters.Add("@ItemCategory", SqlDbType.NVarChar, 100)
                            .Value = cbSFIItemCategory.SelectedItem.ToString();

                        cmd.Parameters.Add("@ItemLocation", SqlDbType.NVarChar, 200)
                            .Value = txtSFILocation.Text.Trim();

                        cmd.Parameters.Add("@ItemDescription", SqlDbType.NVarChar)
                            .Value = txtSFIItemDescription.Text.Trim();

                        cmd.Parameters.Add("@ItemImagePath", SqlDbType.NVarChar, 500)
                            .Value = selectedImagePath;

                        cmd.Parameters.Add("@DateReported", SqlDbType.DateTime2)
                            .Value = dateSurrendered;

                        cmd.Parameters.Add("@ReportedBy", SqlDbType.NVarChar, 150)
                            .Value = currentFullName;

                        cmd.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = currentUserID;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Found item surrendered successfully!",
                    "Submission Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save the surrendered item: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnSFIBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
