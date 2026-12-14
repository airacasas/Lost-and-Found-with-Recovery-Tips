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
using MongoDB.Bson;
using MongoDB.Driver;

namespace Reclaim_MiniCapstone
{
    public partial class Admin_Dashboard : Form
    {
        private string currentCategory = "All Reports";
        private const string SearchPlaceholder =
            " Search Item by ID, Name, Location, Description...";
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ReclaimDB_SHAREABLE;Integrated Security=True";
        private string currentAdminName;

        public Admin_Dashboard()
        {
            InitializeComponent();

            btnEditTips.Click += (s, e) =>
            {
                using (var f = new TipsAdminForm())
                {
                    f.ShowDialog();
                }
            };

            //COUNTERS
            LoadDashboardCounters();

            // CATEGORIES FUNCTIONALITY
            cmbCategory.SelectedIndex = 0;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

            // SEARCH BAR FUNCTIONALITY
            txtSearch.Text = " Search Item by ID, Name, Location, Description...";
            txtSearch.ForeColor = Color.DimGray;
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.Leave += txtSearch_Leave;
            txtSearch.TextChanged += txtSearch_TextChanged;

            ConnectNavigationEvents();
            SelectCategory("All Reports");

            // PANEL INVISIBLE
            flowItemRecords.Visible = false;
        }

        // CONSTRUCTOR WITH ADMIN NAME
        public Admin_Dashboard(string adminName) : this()
        {
            currentAdminName = adminName;
            lblAdminName.Text = currentAdminName;
        }

        //CONNECT NAVIGATION BUTTONS=PANELS
        private void ConnectNavigationEvents()
        {
            //SIDEBAR BUTTONS
            btnAllReports.Click += (s, e) =>
                SelectCategory("All Reports");

            btnLostItems.Click += (s, e) =>
                SelectCategory("Lost Items");

            btnFoundItems.Click += (s, e) =>
                SelectCategory("Found Items");

            btnClaimedResolved.Click += (s, e) =>
                SelectCategory("Claimed/Resolved");

            btnApprovalManagement.Click += (s, e) =>
                SelectCategory("Approval Management");

            btnTransactionHistory.Click += (s, e) =>
                SelectCategory("Transaction History");

            //TOP CATEGORY PANELS
            panelAllReports.Click += (s, e) =>
                SelectCategory("All Reports");

            panelLostItems.Click += (s, e) =>
                SelectCategory("Lost Items");

            panelFoundItems.Click += (s, e) =>
                SelectCategory("Found Items");

            panelClaimedResolved.Click += (s, e) =>
                SelectCategory("Claimed/Resolved");

            panelApprovalManagement.Click += (s, e) =>
                SelectCategory("Approval Management");

            panelTransactionHistory.Click += (s, e) =>
                SelectCategory("Transaction History");
        }

        //SELECTION OF CATEGORIES
        private void SelectCategory(string category)
        {
            currentCategory = category;
            Color normalColor = Color.FromArgb(8, 127, 194);
            Color selectedColor = Color.FromArgb(8, 78, 170);
            bool showTransactionHistory = category == "Transaction History";

            flowItemRecords.Visible = !showTransactionHistory;
            dgvTransactionHistory.Visible = showTransactionHistory;

            if (category == "Approval Management")
            {
                LoadPendingRetrievalRequests();
            }
            else if (category == "Claimed/Resolved")
            {
                LoadApprovedRetrievalRequests();
            }
            else if (category == "Transaction History")
            {
                LoadTransactionHistory();
                dgvTransactionHistory.BringToFront();
            }
            else
            {
                LoadDatabaseItems(category, GetSearchText());
            }

            //RESET PANELS
            panelAllReports.BackColor = normalColor;
            panelLostItems.BackColor = normalColor;
            panelFoundItems.BackColor = normalColor;
            panelClaimedResolved.BackColor = normalColor;
            panelApprovalManagement.BackColor = normalColor;
            panelTransactionHistory.BackColor = normalColor;

            //HIGHLIGHT
            switch (category)
            {
                case "All Reports":
                    panelAllReports.BackColor = selectedColor;
                    break;

                case "Lost Items":
                    panelLostItems.BackColor = selectedColor;
                    break;

                case "Found Items":
                    panelFoundItems.BackColor = selectedColor;
                    break;

                case "Claimed/Resolved":
                    panelClaimedResolved.BackColor = selectedColor;
                    break;

                case "Approval Management":
                    panelApprovalManagement.BackColor = selectedColor;
                    break;

                case "Transaction History":
                    panelTransactionHistory.BackColor = selectedColor;
                    break;
            }
        }

        //TESTING.TESTING.TESTING
        private void DisplaySampleItems(string category, string searchText)
        {
            // CLEAR PREV. CARDS
            flowItemRecords.Controls.Clear();

            AddSampleItem(category,
                "0001", "Lost Item", "12-07-2026",
                "Wallet", "Accessories", "Court", "Pending",
                "Black leather wallet with zipper and multiple card slots.",
                searchText);

            AddSampleItem(category,
                "0002", "Found Item", "12-07-2026",
                "iPhone 14 ProMax", "Gadgets/Electronics",
                "Room 604", "Released",
                "Black iPhone with a damaged protective case.",
                searchText);

            AddSampleItem(category,
                "0003", "Found Item", "12-07-2026",
                "Wireless Earbuds", "Gadgets/Electronics",
                "Registrar", "Rejected",
                "White wireless earbuds inside a charging case.",
                searchText);

            AddSampleItem(category,
                "0004", "Found Item", "12-07-2026",
                "ATM Card", "ID/Card",
                "Penthouse", "Pending",
                "Blue ATM card with a visible bank logo.",
                searchText);

            AddSampleItem(category,
                "0005", "Lost Item", "12-07-2026",
                "Rolex", "Accessories", "Room 404", "Pending",
                "Silver wristwatch with a black dial and metal strap.",
                searchText);
        }

        private void LoadDatabaseItems(string category, string searchText)
        {
            flowItemRecords.Controls.Clear();

            string query = @"
        SELECT
            ItemID,
            ItemType,
            ItemName,
            ItemCategory,
            ItemLocation,
            ItemDescription,
            DateReported,
            ItemStatus,
            AvailabilityStatus
        FROM dbo.Items
        ORDER BY DateReported DESC;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int itemID = Convert.ToInt32(reader["ItemID"]);

                            string itemType = reader["ItemType"].ToString();
                            string itemName = reader["ItemName"].ToString();
                            string itemCategory = reader["ItemCategory"].ToString();
                            string itemLocation = reader["ItemLocation"].ToString();

                            string itemDescription =
                                reader["ItemDescription"] == DBNull.Value
                                ? ""
                                : reader["ItemDescription"].ToString();

                            string itemDate = Convert.ToDateTime(
                                reader["DateReported"]
                            ).ToString("MM-dd-yyyy");

                            string itemStatus = reader["ItemStatus"].ToString();
                            string availabilityStatus =
                                reader["AvailabilityStatus"].ToString();

                            // CATEGORY FILTERING
                            bool showItem = false;

                            switch (category)
                            {
                                case "All Reports":
                                    showItem = true;
                                    break;

                                case "Lost Items":
                                    showItem = itemType == "Lost";
                                    break;

                                case "Found Items":
                                    showItem = itemType == "Found";
                                    break;

                                case "Claimed/Resolved":
                                    showItem = availabilityStatus == "Released";
                                    break;

                                case "Approval Management":
                                    showItem = itemStatus == "Pending";
                                    break;
                            }

                            // SEARCH FILTERING
                            string searchableText =
                                itemID.ToString("D4") + " " +
                                itemName + " " +
                                itemLocation + " " +
                                itemDescription;

                            bool matchesSearch =
                                string.IsNullOrWhiteSpace(searchText) ||
                                searchableText.IndexOf(
                                    searchText,
                                    StringComparison.OrdinalIgnoreCase
                                ) >= 0;

                            // ITEM CATEGORY FILTERING
                            string selectedItemCategory =
                                cmbCategory.SelectedItem?.ToString()
                                ?? "All Categories";

                            bool matchesCategory =
                                selectedItemCategory == "All Categories" ||
                                itemCategory.Equals(
                                    selectedItemCategory,
                                    StringComparison.OrdinalIgnoreCase
                                );


                            // DETERMINE DISPLAY STATUS
                            string displayStatus;

                            if (itemType == "Lost")
                            {
                                displayStatus = itemStatus;
                            }
                            else
                            {
                                if (itemStatus == "Rejected")
                                {
                                    displayStatus = "Rejected";
                                }
                                else if (availabilityStatus == "Released")
                                {
                                    displayStatus = "Released";
                                }
                                else if (itemStatus == "Approved" &&
                                         availabilityStatus == "Available")
                                {
                                    displayStatus = "Available";
                                }
                                else
                                {
                                    displayStatus = itemStatus;
                                }
                            }

                            // DISPLAY MATCHING ITEMS
                            if (showItem && matchesSearch && matchesCategory)
                            {
                                ItemCardControl item = new ItemCardControl(
                                    itemID.ToString("D4"),
                                    itemType == "Lost" ? "Lost Item" : "Found Item",
                                    itemDate,
                                    itemName,
                                    itemCategory,
                                    itemLocation,
                                    displayStatus
                                );

                                item.MarkResolvedClicked += (s, e) =>
                                {
                                    MarkLostItemAsResolved(itemID);
                                };

                                flowItemRecords.Controls.Add(item);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load database records: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadPendingRetrievalRequests()
        {
            flowItemRecords.Controls.Clear();

            string query = @"
        SELECT
            rr.RequestID,
            rr.RequestStatus,
            i.ItemName AS SurrenderedItemName,
            i.ItemDescription AS SurrenderedDescription,
            i.ItemLocation AS SurrenderedLocation,
            i.ItemCategory AS SurrenderedCategory,
            i.DateReported AS DateSurrendered,
            i.ReportedBy AS SurrenderedBy,
            i.ItemImagePath AS SurrenderedImage,

            rr.RequestDescription AS ClaimDescription,
            rr.ClaimItemName,
            rr.ClaimItemCategory,
            rr.ClaimLocation,
            rr.ClaimDateLost,
            rr.RequestedBy,
            rr.ProofImagePath

        FROM dbo.RetrievalRequests rr
        INNER JOIN dbo.Items i
            ON rr.ItemID = i.ItemID
        WHERE rr.RequestStatus = 'Pending'
        ORDER BY rr.RequestDate DESC;";

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ApprovalRequestCard card =
                                new ApprovalRequestCard();

                            card.SetRequestDetails(
                                Convert.ToInt32(reader["RequestID"]),

                                reader["SurrenderedItemName"].ToString(),
                                reader["SurrenderedDescription"] == DBNull.Value
                                    ? ""
                                    : reader["SurrenderedDescription"].ToString(),
                                reader["SurrenderedLocation"].ToString(),
                                reader["SurrenderedCategory"].ToString(),
                                Convert.ToDateTime(reader["DateSurrendered"])
                                    .ToString("MMMM dd, yyyy"),
                                reader["SurrenderedBy"].ToString(),
                                LoadApprovalImage(reader["SurrenderedImage"]),

                                reader["ClaimItemName"].ToString(),
                                reader["ClaimDescription"] == DBNull.Value
                                    ? ""
                                    : reader["ClaimDescription"].ToString(),
                                reader["ClaimLocation"].ToString(),
                                reader["ClaimItemCategory"].ToString(),
                                reader["ClaimDateLost"] == DBNull.Value
                                    ? "Not provided"
                                    : Convert.ToDateTime(reader["ClaimDateLost"])
                                        .ToString("MMMM dd, yyyy"),
                                reader["RequestedBy"].ToString(),
                                LoadApprovalImage(reader["ProofImagePath"])
                            );
                            // CONNECT APPROVE BUTTON
                            card.ApproveClicked += (s, e) =>
                            {
                                UpdateRetrievalRequestStatus(card.RequestID, "Approved");
                            };

                            // CONNECT REJECT BUTTON
                            card.RejectClicked += (s, e) =>
                            {
                                UpdateRetrievalRequestStatus(card.RequestID, "Rejected");
                            };
                            flowItemRecords.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load pending retrieval requests: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void LoadApprovedRetrievalRequests()
        {
            flowItemRecords.Controls.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT
                rr.RequestID,
                rr.RequestStatus,
                i.ItemName AS SurrenderedItemName,
                i.ItemDescription AS SurrenderedDescription,
                i.ItemLocation AS SurrenderedLocation,
                i.ItemCategory AS SurrenderedCategory,
                i.DateReported AS DateSurrendered,
                i.ReportedBy AS SurrenderedBy,
                i.ItemImagePath AS SurrenderedImage,
                rr.RequestDescription AS ClaimDescription,
                rr.ClaimItemName,
                rr.ClaimItemCategory,
                rr.ClaimLocation,
                rr.ClaimDateLost,
                rr.RequestedBy,
                rr.ProofImagePath
            FROM dbo.RetrievalRequests rr
            INNER JOIN dbo.Items i ON rr.ItemID = i.ItemID
            WHERE rr.RequestStatus IN ('Approved', 'Claimed')
            ORDER BY rr.RequestDate DESC;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            ApprovalRequestCard card = new ApprovalRequestCard();

                            card.SetRequestDetails(
                                Convert.ToInt32(reader["RequestID"]),
                                reader["SurrenderedItemName"].ToString(),
                                reader["SurrenderedDescription"].ToString(),
                                reader["SurrenderedLocation"].ToString(),
                                reader["SurrenderedCategory"].ToString(),
                                Convert.ToDateTime(reader["DateSurrendered"]).ToString("MMMM dd, yyyy"),
                                reader["SurrenderedBy"].ToString(),
                                LoadApprovalImage(reader["SurrenderedImage"]),
                                reader["ClaimItemName"].ToString(),
                                reader["ClaimDescription"].ToString(),
                                reader["ClaimLocation"].ToString(),
                                reader["ClaimItemCategory"].ToString(),
                                reader["ClaimDateLost"] == DBNull.Value
                                    ? "Not provided"
                                    : Convert.ToDateTime(reader["ClaimDateLost"]).ToString("MMMM dd, yyyy"),
                                reader["RequestedBy"].ToString(),
                                LoadApprovalImage(reader["ProofImagePath"])
                            );

                            string requestStatus = reader["RequestStatus"].ToString();

                            if (requestStatus == "Claimed")
                            {
                                card.ShowResolved();
                            }
                            else
                            {
                                card.SetClaimedMode();

                                card.ApproveClicked += (s, e) =>
                                {
                                    MarkRetrievalAsClaimed(card.RequestID);
                                };
                            }

                            flowItemRecords.Controls.Add(card);

                        }
                    }
                }
            }
        }
        private void LoadTransactionHistory()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT
                    TransactionID,
                    ItemID,
                    RequestID,
                    PerformedBy,
                    ActorRole,
                    TransactionDetails,
                    TransactionDate,
                    ItemName,
                    ItemCategory,
                    ItemStatus,
                    UserID
                FROM dbo.TransactionHistory
                ORDER BY TransactionDate DESC;";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvTransactionHistory.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load transaction history: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadDashboardCounters()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Items) AS AllReports,

                    (SELECT COUNT(*) FROM dbo.Items
                     WHERE ItemType = 'Lost') AS LostItems,

                    (SELECT COUNT(*) FROM dbo.Items
                     WHERE ItemType = 'Found') AS FoundItems,

                    (SELECT COUNT(*) FROM dbo.Items
                     WHERE (ItemType = 'Lost' AND ItemStatus = 'Resolved')
                        OR (ItemType = 'Found' AND AvailabilityStatus = 'Released')
                    ) AS ClaimedResolved,

                    (SELECT COUNT(*) FROM dbo.RetrievalRequests
                     WHERE RequestStatus = 'Pending') AS ApprovalManagement,

                    (SELECT COUNT(*) FROM dbo.TransactionHistory)
                    AS TransactionHistory;
            ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblAllReportsNo.Text =
                                reader["AllReports"].ToString();

                            lblLostItemsNo.Text =
                                reader["LostItems"].ToString();

                            lblFoundItemsNo.Text =
                                reader["FoundItems"].ToString();

                            lblClaimedResolvedNo.Text =
                                reader["ClaimedResolved"].ToString();

                            lblApprovalManagementNo.Text =
                                reader["ApprovalManagement"].ToString();

                            lblTransactionHistoryNo.Text =
                                reader["TransactionHistory"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard counters: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void UpdateRetrievalRequestStatus(int requestID, string newStatus)
        {
            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to " + newStatus.ToLower() +
                " this retrieval request?",
                "Confirm Decision",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            string query = @"
        UPDATE dbo.RetrievalRequests
        SET
            RequestStatus = @RequestStatus,
            ReviewDate = SYSDATETIME()
        WHERE RequestID = @RequestID
            AND RequestStatus = 'Pending';";

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestStatus", newStatus);
                    cmd.Parameters.AddWithValue("@RequestID", requestID);

                    conn.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show(
                            "Retrieval request successfully " +
                            newStatus.ToLower() + "!",
                            "Decision Saved",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadPendingRetrievalRequests();
                    }
                    else
                    {
                        MessageBox.Show(
                            "This request is no longer pending.",
                            "Request Already Reviewed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        LoadPendingRetrievalRequests();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update retrieval request: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void MarkLostItemAsResolved(int itemID)
        {
            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to mark this lost item report as resolved?",
                "Confirm Resolution",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            string query = @"
                UPDATE dbo.Items
                SET ItemStatus = 'Resolved'
                WHERE ItemID = @ItemID
                    AND ItemType = 'Lost'
                    AND ItemStatus <> 'Resolved';";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemID);

                    conn.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show(
                            "Lost item report successfully marked as resolved!",
                            "Resolution Saved",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        LoadDatabaseItems("Lost Items", GetSearchText());
                    }
                    else
                    {
                        MessageBox.Show(
                            "This lost item report is already resolved or could not be found.",
                            "Update Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to resolve lost item report: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void MarkRetrievalAsClaimed(int requestID)
        {
            DialogResult confirmation = MessageBox.Show(
                "Have you physically handed over this item to the claimant?\n\n" +
                "This will mark the retrieval request as Claimed.",
                "Confirm Physical Handover",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    int itemID;
                    object userID;
                    string requestedBy;
                    string itemName;
                    string itemCategory;

                    // GET REQUEST AND ITEM DETAILS
                    string selectQuery = @"
                SELECT
                    rr.ItemID,
                    rr.UserID,
                    rr.RequestedBy,
                    i.ItemName,
                    i.ItemCategory
                FROM dbo.RetrievalRequests rr
                INNER JOIN dbo.Items i ON rr.ItemID = i.ItemID
                WHERE rr.RequestID = @RequestID
                    AND rr.RequestStatus = 'Approved';";

                    using (SqlCommand cmd = new SqlCommand(
                        selectQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RequestID", requestID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new Exception(
                                    "This request is no longer approved."
                                );
                            }

                            itemID = Convert.ToInt32(reader["ItemID"]);
                            userID = reader["UserID"] == DBNull.Value
                                ? DBNull.Value
                                : reader["UserID"];

                            requestedBy = reader["RequestedBy"].ToString();
                            itemName = reader["ItemName"].ToString();
                            itemCategory = reader["ItemCategory"].ToString();
                        }
                    }

                    // UPDATE RETRIEVAL REQUEST
                    string updateRequestQuery = @"
                UPDATE dbo.RetrievalRequests
                SET RequestStatus = 'Claimed'
                WHERE RequestID = @RequestID
                    AND RequestStatus = 'Approved';";

                    using (SqlCommand cmd = new SqlCommand(
                        updateRequestQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RequestID", requestID);

                        if (cmd.ExecuteNonQuery() != 1)
                            throw new Exception("Unable to update retrieval request.");
                    }

                    // UPDATE ITEM AVAILABILITY
                    string updateItemQuery = @"
                UPDATE dbo.Items
                SET AvailabilityStatus = 'Released'
                WHERE ItemID = @ItemID
                    AND AvailabilityStatus = 'Available';";

                    using (SqlCommand cmd = new SqlCommand(
                        updateItemQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", itemID);

                        if (cmd.ExecuteNonQuery() != 1)
                            throw new Exception(
                                "The item is no longer available."
                            );
                    }

                    // INSERT TRANSACTION HISTORY
                    string insertHistoryQuery = @"
                INSERT INTO dbo.TransactionHistory
                (
                    ItemID,
                    RequestID,
                    PerformedBy,
                    ActorRole,
                    TransactionDetails,
                    TransactionDate,
                    ItemName,
                    ItemCategory,
                    ItemStatus,
                    UserID
                )
                VALUES
                (
                    @ItemID,
                    @RequestID,
                    @PerformedBy,
                    @ActorRole,
                    @TransactionDetails,
                    SYSDATETIME(),
                    @ItemName,
                    @ItemCategory,
                    @ItemStatus,
                    @UserID
                );";

                    using (SqlCommand cmd = new SqlCommand(
                        insertHistoryQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", itemID);
                        cmd.Parameters.AddWithValue("@RequestID", requestID);
                        cmd.Parameters.AddWithValue("@PerformedBy", currentAdminName);
                        cmd.Parameters.AddWithValue("@ActorRole", "Admin");

                        cmd.Parameters.AddWithValue(
                            "@TransactionDetails",
                            "Physical handover completed. Item received by " + requestedBy
                        );

                        cmd.Parameters.AddWithValue("@ItemName", itemName);
                        cmd.Parameters.AddWithValue("@ItemCategory", itemCategory);
                        cmd.Parameters.AddWithValue("@ItemStatus", "Claimed");
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        cmd.ExecuteNonQuery();
                    }

                    // SAVE ALL DATABASE CHANGES
                    transaction.Commit();

                    MessageBox.Show(
                        "Physical handover successfully recorded!",
                        "Handover Completed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // REFRESH CLAIMED/RESOLVED SECTION
                    LoadApprovedRetrievalRequests();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "Unable to complete physical handover:\n" + ex.Message,
                        "Handover Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }



        private Image LoadApprovalImage(object imagePath)
        {
            if (imagePath == DBNull.Value ||
                string.IsNullOrWhiteSpace(imagePath.ToString()))
            {
                return null;
            }

            string path = imagePath.ToString();

            if (!File.Exists(path))
            {
                return null;
            }

            using (Image sourceImage = Image.FromFile(path))
            {
                return new Bitmap(sourceImage);
            }
        }


        // FILTER AND ADD ITEM CARDS
        private void AddSampleItem(
            string selectedCategory,
            string itemID,
            string itemType,
            string itemDate,
            string itemName,
            string itemCategory,
            string itemLocation,
            string itemStatus,
            string itemDescription,
            string searchText)
        {
            bool showItem = false;

            // CATEGORY FILTERING
            switch (selectedCategory)
            {
                case "All Reports":
                    showItem = true;
                    break;

                case "Lost Items":
                    showItem = itemType == "Lost Item";
                    break;

                case "Found Items":
                    showItem = itemType == "Found Item";
                    break;

                case "Claimed/Resolved":
                    showItem = itemStatus == "Released";
                    break;

                case "Approval Management":
                    showItem = itemStatus == "Pending";
                    break;
            }

            // SEARCH FILTERING
            string searchableText =
                itemID + " " +
                itemName + " " +
                itemLocation + " " +
                itemDescription;

            bool matchesSearch =
                string.IsNullOrWhiteSpace(searchText) ||
                searchableText.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0;

            string selectedItemCategory =
                cmbCategory.SelectedItem?.ToString() ?? "All Categories";

            bool matchesCategory =
                selectedItemCategory == "All Categories" ||
                itemCategory.Equals(
                    selectedItemCategory,
                    StringComparison.OrdinalIgnoreCase);

            // DISPLAY MATCHING ITEMS
            if (showItem && matchesSearch && matchesCategory)
            {
                ItemCardControl item = new ItemCardControl(
                    itemID,
                    itemType,
                    itemDate,
                    itemName,
                    itemCategory,
                    itemLocation,
                    itemStatus
                );

                flowItemRecords.Controls.Add(item);
            }
        }
        //TESTING.TESTING.TESTING

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == " Search Item by ID, Name, Location, Description...")
            {
                txtSearch.Clear();
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = " Search Item by ID, Name, Location, Description...";
                txtSearch.ForeColor = Color.DimGray;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadDatabaseItems(currentCategory, GetSearchText());
        }

        private string GetSearchText()
        {
            if (txtSearch.Text == SearchPlaceholder)
            {
                return "";
            }

            return txtSearch.Text.Trim();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDatabaseItems(currentCategory, GetSearchText());
        }

        private void btnAdminLogout_Click(object sender, EventArgs e)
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