using System.Runtime.InteropServices;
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
    public partial class User_Dashboard : Form
    {
        public int CurrentUserID { get; private set; }
        public string CurrentFullName { get; private set; }
        public string CurrentContactNumber { get; private set; }
        public string CurrentEmail { get; private set; }
        public string CurrentUserType { get; private set; }

        // SEARCH BAR PLACEHOLDER
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            string lParam
        );
        private const int EM_SETCUEBANNER = 0x1501;

        //DATABASE CONNECTION
        private string connectionString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ReclaimDB_SHAREABLE;Integrated Security=True";
        public User_Dashboard()
        {
            InitializeComponent();

            btnlinkRecovery.Click+= (s, e) =>
            {
                using (var f = new TipsUserForm())
                {
                    f.ShowDialog();
                }
            };

            // SEARCH BAR PLACEHOLDER
            SendMessage(
                txtUserSearchBox.Handle,
                EM_SETCUEBANNER,
                IntPtr.Zero,
                "Search item by name, location, description"
            );

            // PANEL HOVER EFFECTS
            AddPanelHoverEffect(panelReportLostItem);
            AddPanelHoverEffect(panelSurrenderFoundItem);
            AddPanelHoverEffect(panelRetrieveFoundItem);

            // REPORT LOST ITEM
            btnReportLostItem.Click += (s, e) =>
            {
                new ReportLostItem(
                    CurrentUserID,
                    CurrentFullName
                ).Show();
            };

            panelReportLostItem.Click += (s, e) =>
            {
                new ReportLostItem(
                    CurrentUserID,
                    CurrentFullName
                ).Show();
            };

            // SURRENDER FOUND ITEM
            btnSurrenderFoundItem.Click += (s, e) =>
            {
                new SurrenderedFoundItem(
                    CurrentUserID,
                    CurrentFullName
                ).Show();
            };

            panelSurrenderFoundItem.Click += (s, e) =>
            {
                new SurrenderedFoundItem(
                    CurrentUserID,
                    CurrentFullName
                ).Show();
            };
 
            // RETRIEVE FOUND ITEM
            btnRetrieveFoundItem.Click += (s, e) =>
            {
                flowItemsContainer.Focus();
                MessageBox.Show(
                    "Please select the item you want to retrieve from the available items below.",
                    "Retrieve Found Item",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            panelRetrieveFoundItem.Click += (s, e) =>
            {
                flowItemsContainer.Focus();
                MessageBox.Show(
                    "Please select the item you want to retrieve from the available items below.",
                    "Retrieve Found Item",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };
            // LOAD AVAILABLE ITEMS FROM SQL SERVER
            cmbUserCategory.Items.Clear();

            cmbUserCategory.Items.AddRange(new string[]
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

            cmbUserCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserCategory.SelectedIndex = 0;

            // SEARCH AND FILTER EVENTS
            txtUserSearchBox.TextChanged += (s, e) =>
            {
                LoadAvailableItems();
            };

            cmbUserCategory.SelectedIndexChanged += (s, e) =>
            {
                LoadAvailableItems();
            };

            // INITIAL DATABASE LOAD
            LoadAvailableItems();
        }
        public User_Dashboard(
            int userID,
            string fullName,
            string contactNumber,
            string email,
            string userType)
            : this()
        {
            CurrentUserID = userID;
            CurrentFullName = fullName;
            CurrentContactNumber = contactNumber;
            CurrentEmail = email;
            CurrentUserType = userType;
        }

        // PANEL HOVER EFFECT METHOD
        private void AddPanelHoverEffect(Panel panel)
        {
            Color normalColor = Color.FromArgb(8, 127, 194);
            Color hoverColor = Color.FromArgb(8, 78, 170);

            panel.BackColor = normalColor;

            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = hoverColor;
            };

            panel.MouseLeave += (s, e) =>
            {
                panel.BackColor = normalColor;
            };
        }

        //LOAD ITEMS
        private void LoadAvailableItems()
        {
            flowItemsContainer.Controls.Clear();

            string query = @"
                SELECT
                    ItemID,
                    ItemName,
                    ItemCategory,
                    ItemLocation,
                    ItemDescription,
                    ItemImagePath,
                    DateReported
                FROM dbo.Items
                WHERE ItemType = 'Found'
                    AND AvailabilityStatus = 'Available'
                    AND (
                        @SearchText = ''
                        OR ItemName LIKE '%' + @SearchText + '%'
                        OR ItemLocation LIKE '%' + @SearchText + '%'
                        OR ItemDescription LIKE '%' + @SearchText + '%'
                    )
                    AND (
                        @Category = 'All Categories'
                        OR ItemCategory = @Category
                    )
                ORDER BY DateReported DESC;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    string searchText = txtUserSearchBox.Text.Trim();

                    string selectedCategory =
                        cmbUserCategory.SelectedItem?.ToString() ?? "All Categories";

                    cmd.Parameters.AddWithValue("@SearchText", searchText);
                    cmd.Parameters.AddWithValue("@Category", selectedCategory);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int itemID = Convert.ToInt32(reader["ItemID"]);

                            string itemName = reader["ItemName"].ToString();
                            string category = reader["ItemCategory"].ToString();
                            string location = reader["ItemLocation"].ToString();
                            string description = reader["ItemDescription"] == DBNull.Value
                                ? ""
                                : reader["ItemDescription"].ToString();

                            string dateReported = Convert.ToDateTime(
                                reader["DateReported"]
                            ).ToString("MMMM dd, yyyy");

                            string imagePath = reader["ItemImagePath"] == DBNull.Value
                                ? ""
                                : reader["ItemImagePath"].ToString();

                            Image itemImage = null;

                            if (!string.IsNullOrWhiteSpace(imagePath) &&
                                System.IO.File.Exists(imagePath))
                            {
                                using (Image sourceImage = Image.FromFile(imagePath))
                                {
                                    itemImage = new Bitmap(sourceImage);
                                }
                            }

                            UserItemControlCard itemCard =
                                new UserItemControlCard();

                            itemCard.SetItemDetails(
                                itemName,
                                category,
                                location,
                                dateReported,
                                itemImage
                            );

                            // CONNECT RETRIEVE BUTTON
                            itemCard.RetrieveClicked += (s, e) =>
                            {
                                RetrieveLostItem retrieveForm = new RetrieveLostItem(
                                    itemID,
                                    CurrentUserID,
                                    CurrentFullName,
                                    CurrentContactNumber,
                                    CurrentUserType,
                                    itemName,
                                    description,
                                    location,
                                    category
                                );

                                retrieveForm.Show();
                            };

                            flowItemsContainer.Controls.Add(itemCard);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load available items: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUserLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Login_Dashboard loginDashboard = new Login_Dashboard();
                loginDashboard.Show();

                this.Close();

            }
        }
    }
}