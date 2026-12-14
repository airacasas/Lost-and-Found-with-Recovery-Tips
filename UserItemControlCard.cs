using System.Drawing.Imaging;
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
    public partial class UserItemControlCard : UserControl
    {
        public event EventHandler RetrieveClicked;
        public UserItemControlCard()
        {
            InitializeComponent();
            //RETRIEVE ITEM NG CARDS
            btnITCCRetrieveItem.Click += (s, e) =>
            {
                RetrieveClicked?.Invoke(this, EventArgs.Empty);
            };

            picITCCItemImage.SizeMode = PictureBoxSizeMode.StretchImage;
            //MAKE THE TEXT TRANSPARENT SA IMAGE
            picITCCItemImage.Controls.Add(lblITCCItemName);
            picITCCItemImage.Controls.Add(lblITCCItemCategory);
            picITCCItemImage.Controls.Add(lblITCCLocation);
            picITCCItemImage.Controls.Add(lblITCCDateReported);
            picITCCItemImage.Controls.Add(btnITCCRetrieveItem);
        }
        public void SetItemDetails(
            string itemName,
            string category,
            string location,
            string dateReported,
            Image itemImage)
        {
            lblITCCItemName.Text = itemName;
            lblITCCItemCategory.Text = category;
            lblITCCLocation.Text = location;
            lblITCCDateReported.Text = dateReported;
            picITCCItemImage.Image = DarkenImage(itemImage);

            if (itemImage == null)
            {
                picITCCItemImage.BackColor = Color.LightGray;
            }
            else
            {
                picITCCItemImage.BackColor = Color.Transparent;
            }
        }

        //DARKEN IMAGE FADE
        private Image DarkenImage(Image originalImage)
        {
            if (originalImage == null)
                return null;

            Bitmap darkenedImage = new Bitmap(
                originalImage.Width,
                originalImage.Height
            );

            using (Graphics graphics = Graphics.FromImage(darkenedImage))
            using (ImageAttributes attributes = new ImageAttributes())
            {
                ColorMatrix colorMatrix = new ColorMatrix();

                colorMatrix.Matrix00 = 0.80f;
                colorMatrix.Matrix11 = 0.80f;
                colorMatrix.Matrix22 = 0.80f;
                colorMatrix.Matrix33 = 1.00f;
                colorMatrix.Matrix44 = 1.00f;

                attributes.SetColorMatrix(colorMatrix);

                graphics.DrawImage(
                    originalImage,
                    new Rectangle(0, 0, darkenedImage.Width, darkenedImage.Height),
                    0,
                    0,
                    originalImage.Width,
                    originalImage.Height,
                    GraphicsUnit.Pixel,
                    attributes
                );
            }

            return darkenedImage;
        }
    }
}
