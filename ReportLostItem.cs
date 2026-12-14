using System.Data.SqlClient;
using System.IO;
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
    public partial class ReportLostItem : Form
    {
        private int currentUserID;
        private string currentFullName;
        private string selectedImagePath;

        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ReclaimDB_SHAREABLE;Integrated Security=True";

        public ReportLostItem()
        {
            InitializeComponent();

            btnRLISubmit.Click += btnRLISubmit_Click;
            btnRLIBack.Click += btnRLIBack_Click;

            cbRLIItemCategory.Items.AddRange(new string[]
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

            cbRLIItemCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRLIItemCategory.SelectedIndex = 0;

            btnRLISubmitImage.Click += btnRLISubmitImage_Click;
        }

        public ReportLostItem(int userID, string fullName)
            : this()
        {
            currentUserID = userID;
            currentFullName = fullName;

            lblRLIReportedBy.Text = fullName;
        }

        private void btnRLISubmitImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Item Image";
                openFileDialog.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;

                    using (Image selectedImage =
                        Image.FromFile(openFileDialog.FileName))
                    {
                        pictureRLI.Image = new Bitmap(selectedImage);
                    }

                    pictureRLI.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnRLISubmit_Click(object sender, EventArgs e)
        {
            // Validate logged-in user
            if (currentUserID <= 0)
            {
                MessageBox.Show(
                    "Invalid user information.",
                    "Submission Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtRLIItemName.Text) ||
                string.IsNullOrWhiteSpace(txtRLIItemDescription.Text) ||
                string.IsNullOrWhiteSpace(txtRLILocation.Text) ||
                cbRLIItemCategory.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(txtRLIDateLost.Text))
            {
                MessageBox.Show(
                    "Please complete all required item information.",
                    "Incomplete Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Validate date
            DateTime dateLost;

            if (!DateTime.TryParse(
                txtRLIDateLost.Text, out dateLost))
            {
                MessageBox.Show(
                    "Please enter a valid date lost.",
                    "Invalid Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Prevent future dates
            if (dateLost.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Date Lost cannot be in the future.",
                    "Invalid Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string query = @"
                INSERT INTO dbo.Items
                (
                    ItemType,
                    ItemName,
                    ItemCategory,
                    ItemLocation,
                    ItemDescription,
                    ItemImagePath,
                    DateLost,
                    ReportedBy,
                    ItemStatus,
                    AvailabilityStatus,
                    UserID
                )
                VALUES
                (
                    'Lost',
                    @ItemName,
                    @ItemCategory,
                    @ItemLocation,
                    @ItemDescription,
                    @ItemImagePath,
                    @DateLost,
                    @ReportedBy,
                    'Pending',
                    'Unavailable',
                    @UserID
                );";

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                using (SqlCommand cmd =
                    new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@ItemName",
                        txtRLIItemName.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@ItemCategory",
                        cbRLIItemCategory.SelectedItem.ToString());

                    cmd.Parameters.AddWithValue(
                        "@ItemLocation",
                        txtRLILocation.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@ItemDescription",
                        txtRLIItemDescription.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@ItemImagePath",
                        string.IsNullOrWhiteSpace(selectedImagePath)
                            ? (object)DBNull.Value
                            : selectedImagePath);

                    cmd.Parameters.AddWithValue(
                        "@DateLost",
                        dateLost);

                    cmd.Parameters.AddWithValue(
                        "@ReportedBy",
                        currentFullName);

                    cmd.Parameters.AddWithValue(
                        "@UserID",
                        currentUserID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Your lost item report has been submitted successfully!",
                    "Report Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit lost item report: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnRLIBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}