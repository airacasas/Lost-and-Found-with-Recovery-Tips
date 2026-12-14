using MongoDB.Driver;
using System;
using System.Windows.Forms;
using System.Linq;

namespace Reclaim_MiniCapstone
{
    public partial class TipsUserForm : Form
    {
        public TipsUserForm()
        {
            InitializeComponent();
            listTips.HorizontalScrollbar = true;

            var tips = MongoDBConnection.Tips
    .Find(t => t.IsActive == true)
    .ToList()
    .Select(t => t.Tip)
    .ToList();
            if (tips.Count == 0)
            {
                listTips.Items.Add("No recovery tips available yet.");
                return;
            }

            foreach (string tip in tips)
                listTips.Items.Add(tip.Replace("\r\n", " "));
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
