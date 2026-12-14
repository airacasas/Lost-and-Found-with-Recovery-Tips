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
    public partial class ItemCardControl : UserControl
    {
        public event EventHandler MarkResolvedClicked;
        public ItemCardControl()
        {
            InitializeComponent();
        }

        public ItemCardControl(
        string itemID,
        string itemType,
        string itemDate,
        string itemName,
        string itemCategory,
        string itemLocation,
        string itemStatus)
        : this()
        {
            // DISPLAY ITEM INFO
            lblItemID.Text = itemID;
            lblItemType.Text = itemType.ToUpper();
            lblItemDate.Text = itemDate;
            lblItemName.Text = itemName;
            lblItemCategory.Text = itemCategory;
            lblItemLocation.Text = itemLocation;
            lblItemStatus.Text = itemStatus.ToUpper();

            // ITEM TYPE COLORS AND BUTTON VISIBILITY
            btnMarkResolved.Visible = false;

            if (itemType.Equals("Lost Item",
                StringComparison.OrdinalIgnoreCase))
            {
                lblItemType.ForeColor = Color.Red;

                // Show button only for Lost Items
                btnMarkResolved.Visible =
                    !itemStatus.Equals("Resolved",
                    StringComparison.OrdinalIgnoreCase);

                btnMarkResolved.Click += (s, e) =>
                {
                    MarkResolvedClicked?.Invoke(this, EventArgs.Empty);
                };
            }
            else if (itemType.Equals("Found Item",
                StringComparison.OrdinalIgnoreCase))
            {
                lblItemType.ForeColor = Color.Blue;
            }

            // STATUS COLORS
            if (itemStatus.Equals("Resolved",
                StringComparison.OrdinalIgnoreCase))
            {
                lblItemStatus.ForeColor = Color.Green;
            }
            else if (itemStatus.Equals("Released",
                StringComparison.OrdinalIgnoreCase))
            {
                lblItemStatus.ForeColor = Color.Green;
            }
            else if (itemStatus.Equals("Rejected",
                StringComparison.OrdinalIgnoreCase))
            {
                lblItemStatus.ForeColor = Color.Red;
            }
            else
            {
                lblItemStatus.ForeColor = Color.DarkOrange;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
