using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tracker.Classes;
using Tracker.Enums;
using Tracker.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tracker.Forms
{
    public partial class FormAddCreate : Form
    {
        private PurchaseService _purchaseService;
        public FormAddCreate(PurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            comboBoxCategory.DataSource = Enum.GetValues(typeof(Category));
            comboBoxCategory.SelectedItem = null;
        }

        private void CreatePurchase()
        {
            var name = textBoxName.Text.Trim();
            var sum = numericUpDownSum.Value;
            var selectedCategory = (Category)comboBoxCategory.SelectedItem;
            var selectedDate = dateTimePickerDate.Value;
            var isAlways = checkBoxIsAlways.Checked;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Ошибка");
                return;
            }

            if (selectedCategory == null)
            {
                MessageBox.Show("Ошибка");
                return;
            }

            var purchase = new Purchase(name, selectedCategory, selectedDate, isAlways);

            PurchaseData.Purchases.Add(purchase);
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            CreatePurchase();
            MessageBox.Show("Успешно");
            DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
