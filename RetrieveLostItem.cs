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
    public partial class RetrieveLostItem : Form
    {
        private int selectedItemID;
        private int currentUserID;
        private string currentUserType;
        private string selectedProofImagePath;
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ReclaimDB_SHAREABLE;Integrated Security=True";
        public RetrieveLostItem()
        {
            InitializeComponent();

            btnRTLISubmit.Click += btnRTLISubmit_Click;
            btnRTLIBack.Click += btnRTLIBack_Click;

            cbRTLIItemCategory.Items.AddRange(new string[]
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

            cbRTLIItemCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRTLIItemCategory.SelectedIndex = 0;

            btnRTLISubmitImage.Click += btnRTLISubmitImage_Click;
        }
        public RetrieveLostItem(string fullName, string contactNumber)
            : this()
        {
            lblRTLIClaimedBy.Text = fullName;

            lblRTLIContactInformation.Text = contactNumber;
        }
        public RetrieveLostItem(
            int itemID,
            int userID,
            string fullName,
            string contactNumber,
            string userType,
            string itemName,
            string description,
            string location,
            string category)
            : this(fullName, contactNumber)
        {
            selectedItemID = itemID;
            currentUserID = userID;
            currentUserType = userType;
        }
        private void btnRTLISubmitImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Lost Item Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedProofImagePath = openFileDialog.FileName;
                    using (Image selectedImage = Image.FromFile(openFileDialog.FileName))
                    {
                        pictureRTLI.Image = new Bitmap(selectedImage);
                    }

                    pictureRTLI.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnRTLISubmit_Click(object sender, EventArgs e)
        {

            //PEDE MABAGO
            if (selectedItemID <= 0 || currentUserID <= 0)
            {
                MessageBox.Show(
                    "Invalid item or user information.",
                    "Submission Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRTLIItemName.Text) ||
                string.IsNullOrWhiteSpace(txtRTLIItemDescription.Text) ||
                string.IsNullOrWhiteSpace(txtRTLILocation.Text) ||
                cbRTLIItemCategory.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(txtRTLIDateLost.Text))
            {
                MessageBox.Show(
                    "Please complete all required item information.",
                    "Incomplete Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Validate the date entered by the claimant
            DateTime claimDateLost;

            if (!DateTime.TryParse(txtRTLIDateLost.Text, out claimDateLost))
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
            if (claimDateLost.Date > DateTime.Today)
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
                INSERT INTO dbo.RetrievalRequests
                (
                    ItemID,
                    RequestedBy,
                    RequesterType,
                    RequestDescription,
                    ProofImagePath,
                    ClaimItemName,
                    ClaimItemCategory,
                    ClaimLocation,
                    ClaimDateLost,
                    UserID
                )
                VALUES
                (
                    @ItemID,
                    @RequestedBy,
                    @RequesterType,
                    @RequestDescription,
                    @ProofImagePath,
                    @ClaimItemName,
                    @ClaimItemCategory,
                    @ClaimLocation,
                    @ClaimDateLost,
                    @UserID
                );";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemID", selectedItemID);
                    cmd.Parameters.AddWithValue("@RequestedBy", lblRTLIClaimedBy.Text);
                    cmd.Parameters.AddWithValue("@RequesterType", currentUserType);

                    cmd.Parameters.AddWithValue("@RequestDescription",
                        txtRTLIItemDescription.Text.Trim());

                    cmd.Parameters.AddWithValue("@ProofImagePath",
                        string.IsNullOrWhiteSpace(selectedProofImagePath)
                            ? (object)DBNull.Value
                            : selectedProofImagePath);

                    cmd.Parameters.AddWithValue("@ClaimItemName",
                        txtRTLIItemName.Text.Trim());

                    cmd.Parameters.AddWithValue("@ClaimItemCategory",
                        cbRTLIItemCategory.SelectedItem.ToString());

                    cmd.Parameters.AddWithValue("@ClaimLocation",
                        txtRTLILocation.Text.Trim());

                    cmd.Parameters.AddWithValue("@ClaimDateLost", claimDateLost);

                    cmd.Parameters.AddWithValue("@UserID", currentUserID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Your retrieval request has been submitted successfully!",
                    "Request Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit retrieval request: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnRTLIBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
