using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Reclaim_MiniCapstone
{
    public partial class TipsAdminForm : Form
    {
        private List<RecoveryTip> savedTips = new List<RecoveryTip>();

        public TipsAdminForm()
        {
            InitializeComponent();
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            listTips.SelectedIndexChanged += listTips_SelectedIndexChanged;

            try
            {
                LoadTips();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load recovery tips from MongoDB:\n" + ex.Message,
                    "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTips()
        {
            savedTips = MongoDBConnection.Tips
                .Find(t => t.IsActive == true)
                .ToList();

            listTips.Items.Clear();

            foreach (RecoveryTip tip in savedTips)
            {
                listTips.Items.Add(tip.Tip);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string tipText = txtTip.Text.Trim();
            if (string.IsNullOrWhiteSpace(tipText))
            {
                MessageBox.Show("Please enter a recovery tip.",
                    "Missing Tip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newTip = new RecoveryTip
            {
                Tip = tipText,
                IsActive = true
            };

            try
            {
                MongoDBConnection.Tips.InsertOne(newTip);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the recovery tip to MongoDB:\n" + ex.Message,
                    "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtTip.Clear();

            try
            {
                LoadTips();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The tip was saved, but the list could not be refreshed:\n" + ex.Message,
                    "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int index = listTips.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Select a tip to update.",
                    "No Tip Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipText = txtTip.Text.Trim();
            if (string.IsNullOrWhiteSpace(tipText))
            {
                MessageBox.Show("Enter the updated recovery tip.",
                    "Missing Tip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RecoveryTip selected = savedTips[index];
            var update = Builders<RecoveryTip>.Update.Set(t => t.Tip, tipText);

            try
            {
                MongoDBConnection.Tips.UpdateOne(t => t.Id == selected.Id, update);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the recovery tip in MongoDB:\n" + ex.Message,
                    "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtTip.Clear();
            try
            {
                LoadTips();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The tip was updated, but the list could not be refreshed:\n" + ex.Message,
                    "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int index = listTips.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Select a tip to delete.",
                    "No Tip Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Delete this tip?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            RecoveryTip selected = savedTips[index];
            var update = Builders<RecoveryTip>.Update.Set(t => t.IsActive, false);

            try
            {
                MongoDBConnection.Tips.UpdateOne(t => t.Id == selected.Id, update);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the recovery tip from MongoDB:\n" + ex.Message,
                    "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtTip.Clear();
            try
            {
                LoadTips();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The tip was deleted, but the list could not be refreshed:\n" + ex.Message,
                    "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listTips_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listTips.SelectedIndex;
            if (index < 0) return;

            txtTip.Text = savedTips[index].Tip;
        }
    }
}