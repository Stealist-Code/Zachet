using Tracker.Classes;
using Tracker.Forms;
using Tracker.Services;

namespace Tracker
{
    public partial class FormMain : Form
    {
        private PurchaseService _purchaseService = new PurchaseService();
        private readonly BindingSource _bindingSource = new BindingSource();
        public FormMain()
        {
            InitializeComponent();
            dataGridViewMain.DataSource = _bindingSource;
            LoadAllPurchase();
        }

        private void LoadAllPurchase()
        {
            var purchases = PurchaseData.Purchases;

            _bindingSource.DataSource = purchases;
            dataGridViewMain.Columns["Id"].Visible = false;

            dataGridViewMain.DataSource = _bindingSource;
        }

        private void ResetAllPurchase()
        {
            var purchases = PurchaseData.Purchases;

            _bindingSource.DataSource = purchases;
            _bindingSource.ResetBindings(false);

            dataGridViewMain.Columns["Id"].Visible = false;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var form = new FormAddCreate(_purchaseService);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadAllPurchase();
            }
        }
    }
}
