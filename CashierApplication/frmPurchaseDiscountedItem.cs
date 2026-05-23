using System;
using System.Windows.Forms;
using ItemNamespace;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        private DiscountedItem item;

        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtItem.Text;
                double price = Convert.ToDouble(txtPrice.Text);
                double discount = Convert.ToDouble(txtDiscount.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);

                item = new DiscountedItem(name, price, quantity, discount);

                double totalAmount = item.getTotalPrice();
                lblTotalAmount.Text = totalAmount.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please ensure all numeric fields (Price, Discount, Quantity) are filled correctly.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (item == null)
                {
                    MessageBox.Show("Please compute the total amount first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double paymentReceived = Convert.ToDouble(txtPayment.Text);

                if (paymentReceived < item.getTotalPrice())
                {
                    MessageBox.Show("Insufficient payment amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                item.setPayment(paymentReceived);
                double change = item.getChange();

                lblChange.Text = change.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid amount for payment received.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}