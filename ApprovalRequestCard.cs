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
    public partial class ApprovalRequestCard : UserControl
    {
        public event EventHandler ApproveClicked;
        public event EventHandler RejectClicked;
        public int RequestID { get; private set; }
        public ApprovalRequestCard()
        {
            InitializeComponent();

            pictureSF.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureRF.SizeMode = PictureBoxSizeMode.StretchImage;

            btnApprove.Click += (s, e) =>
            {
                ApproveClicked?.Invoke(this, EventArgs.Empty);
            };

            btnReject.Click += (s, e) =>
            {
                RejectClicked?.Invoke(this, EventArgs.Empty);
            };
        }

        public void SetRequestDetails(
            int requestID,
            string surrenderedItemName,
            string surrenderedDescription,
            string surrenderedLocation,
            string surrenderedCategory,
            string dateSurrendered,
            string surrenderedBy,
            Image surrenderedImage,
            string claimedItemName,
            string claimedDescription,
            string claimedLocation,
            string claimedCategory,
            string dateLost,
            string reportedBy,
            Image proofImage)
        {
            // REQUEST NUMBER
            lblRetrievalRequestNumber.Text = "#" + requestID;
            RequestID = requestID;

            // SURRENDERED ITEM DETAILS
            lblSFItemName.Text = surrenderedItemName;
            lblSFDescription.Text = surrenderedDescription;
            lblSFLocation.Text = surrenderedLocation;
            lblSFCategory.Text = surrenderedCategory;
            lblSFDateSurrendered.Text = dateSurrendered;
            lblSFSurrenderedBy.Text = surrenderedBy;

            pictureSF.Image = surrenderedImage;

            // CLAIMANT'S DETAILS
            lblRFItemName.Text = claimedItemName;
            lblRFDescription.Text = claimedDescription;
            lblRFLocation.Text = claimedLocation;
            lblRFCategory.Text = claimedCategory;
            lblRFDateLost.Text = dateLost;
            lblRFReportedBy.Text = reportedBy;

            pictureRF.Image = proofImage;
        }
        public void SetClaimedMode()
        {
            panelResolved.Visible = false;

            btnApprove.Text = "Mark as Claimed";
            btnApprove.Visible = true;

            btnReject.Visible = false;
        }
        public void ShowResolved()
        {
            panelResolved.Visible = true;
            btnApprove.Visible = false;
            btnReject.Visible = false;
        }
    }
}
