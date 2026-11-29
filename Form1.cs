using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#EAE5DC");

            gbSize.BackColor = ColorTranslator.FromHtml("#F3F0E9");
            gbCrustType.BackColor = ColorTranslator.FromHtml("#F3F0E9");
            gbOrderSummary.BackColor = ColorTranslator.FromHtml("#F3F0E9");
            gbToppings.BackColor = ColorTranslator.FromHtml("#F3F0E9");
            gbWhereToEat.BackColor = ColorTranslator.FromHtml("#F3F0E9");
            gbOrderSummary.BackColor = ColorTranslator.FromHtml("#F3F0E9");


            _ResetForm();

            _InitializeButton(btnOrderPizza);
            _InitializeButton(btnResetForm);
        }

        private void _InitializeButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;

            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.Gray;

            btn.FlatAppearance.MouseOverBackColor =
                ColorTranslator.FromHtml("#DCD5C9");

            btn.FlatAppearance.MouseDownBackColor =
                ColorTranslator.FromHtml("#CDC4B6");
        }

        private float _GetSelectedSizePrice()
        {
            if (radSmall.Checked)
                return float.Parse(radSmall.Tag.ToString());
            else if (radMedium.Checked)
                return float.Parse(radMedium.Tag.ToString());
            else
                return float.Parse(radLarge.Tag.ToString());
        }
        private float _GetSelectedCrustPrice()
        {
            if (radThinCrust.Checked)
                return float.Parse(radThinCrust.Tag.ToString());
            else
                return float.Parse(radThickCrust.Tag.ToString());
        }
        private float _GetToppingsPrice()
        {
            float price = 0;

            if (chkExtraChees.Checked)
                price += float.Parse(chkExtraChees.Tag.ToString());

            if (chkOnions.Checked)
                price += float.Parse(chkOnions.Tag.ToString());

            if (chkMashrooms.Checked)
                price += float.Parse(chkMashrooms.Tag.ToString());

            if (chkOlives.Checked)
                price += float.Parse(chkOlives.Tag.ToString());

            if (chkTomatoes.Checked)
                price += float.Parse(chkTomatoes.Tag.ToString());

            if (chkGreenPappers.Checked)
                price += float.Parse(chkGreenPappers.Tag.ToString());

            return price;
        }

        private float _GetTotalPrice()
        {
            return _GetSelectedSizePrice() + _GetSelectedCrustPrice() + _GetToppingsPrice();
        }
        private void _UpdateTotalPrice()
        {
            lblTotalPrice.Text = $"${_GetTotalPrice()}";
        }


        private void _UpdateSize()
        {
            _UpdateTotalPrice();
            if (radSmall.Checked)
                lblSize.Text = "Small";

            if (radMedium.Checked)
                lblSize.Text = "Medium";

            if (radLarge.Checked)
                lblSize.Text = "Large";
        }
        private void _UpdateCrust()
        {
            _UpdateTotalPrice();

            if (radThinCrust.Checked)
                lblCrustType.Text = "Thin Crust";

            if (radThickCrust.Checked)
                lblCrustType.Text = "Thick Crust";
        }
        private void _UpdateWhereToEat()
        {
            if (radEatIn.Checked)
                lblWhereToEat.Text = "Eat In";

            if (radTakeOut.Checked)
                lblWhereToEat.Text = "Take Out";
        }
        private void _UpdateToppings()
        {
            _UpdateTotalPrice();

            string sToppings = "";

            if (chkExtraChees.Checked)
                sToppings += "Extra Chees";

            if (chkOnions.Checked)
                sToppings += ", Onions";

            if (chkMashrooms.Checked)
                sToppings += ", Mashrooms";

            if (chkOlives.Checked)
                sToppings += ", Olives";

            if (chkTomatoes.Checked)
                sToppings += ", Tomatoes";

            if (chkGreenPappers.Checked)
                sToppings += ", Green Pappers";

            if (sToppings.StartsWith(","))
                sToppings = sToppings.Substring(1).Trim();

            if (sToppings == "")
                sToppings = "No Toppings";

            lblToppings.Text = sToppings;
        }


        private void _ResetForm()
        {
            gbSize.Enabled = true;
            gbCrustType.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;

            chkExtraChees.Checked = false;
            chkOnions.Checked = false;
            chkOlives.Checked = false;
            chkMashrooms.Checked = false;
            chkGreenPappers.Checked = false;
            chkTomatoes.Checked = false;

            radMedium.Checked = true;
            radThinCrust.Checked = true;
            radEatIn.Checked = true;

            btnOrderPizza.Enabled = true;
        }


        // Manage Size
        private void radSize_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateSize();
        }


        // Manage Crust Type
        private void radCrustType_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateCrust();
        }


        // Manage Where To Eat
        private void radWhereToEat_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateWhereToEat();
        }


        // Manage Toppings
        private void chkTopping_CheckedChange(object sender, EventArgs e)
        {
            _UpdateToppings();
        }


        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do You Want To Confirm Order?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully.", "Success");

                gbSize.Enabled = false;
                gbCrustType.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
                btnOrderPizza.Enabled = false;
            }
        }
        private void btnResetForm_Click(object sender, EventArgs e)
        {
            _ResetForm();
        }
    }
}
