using System;
using System.Windows.Forms;

namespace MealOrder
{
    public partial class frm_MealOrder : Form
    {
        public frm_MealOrder ()
        {
            InitializeComponent ();
        }

        private void frm_MealOrder_Load(object sender, EventArgs e)
        {
            cmb_MainDish.Items.Add("Teriyaki Glazed Salamon");
            cmb_MainDish.Items.Add("Chicken Katsu Curry");
            cmb_MainDish.Items.Add("Sukiyaki Hotpot");
            cmb_MainDish.Items.Add("Unagi Don (Grilled Eel Rice Bowl)");
            cmb_MainDish.Items.Add("Vegetable Tempura Set");
            cmb_MainDish.Items.Add("Tonkotsu Ramen");

            cmb_MainDish.AutoCompleteMode = AutoCompleteMode.Suggest;
            cmb_MainDish.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmb_MainDish.DropDownStyle = ComboBoxStyle.DropDown;
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            //Main Dish
            lst_Order.Items.Add("Selected Main Dish:");
            string Dish = cmb_MainDish.SelectedItem as string;
            if (string.IsNullOrEmpty(Dish))
            {
                MessageBox.Show("Please select a Dish", "Reminder", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                lst_Order.Items.Add(Dish);
            }

            //Add Ons
            lst_Order.Items.Add("ADD ONS: ");
            if (chk_MisoSoup.Checked)
            {
                lst_Order.Items.Add("Miso Soup");
            }
            if (chk_SteamedEdamame.Checked)
            {
                lst_Order.Items.Add("Steamed Edamame");
            }
            if (chk_PickledVeg.Checked)
            {
                lst_Order.Items.Add("Pickled Vegetables (Tsukemono)");
            }
            if (chk_GyozaDumplings.Checked)
            {
                lst_Order.Items.Add("Gyoza Dumplings");
            }
            if (chk_SeaweedSalad.Checked)
            {
                lst_Order.Items.Add("Seaweed Salad");
            }
            if (chk_Tamago.Checked)
            {
                lst_Order.Items.Add("Tamago (Sweet Egg Omelet)");
            }
            if (chk_Rice.Checked)
            {
                lst_Order.Items.Add("Rice Upgrade");
            }
            if (chk_Tempura.Checked)
            {
                lst_Order.Items.Add("Tempura Side");
            }
            if (chk_Sauce.Checked)
            {
                lst_Order.Items.Add("Extra Sauce");
            }
            if (chk_EdibleFlower.Checked)
            {
                lst_Order.Items.Add("Edible Flower Garnish");
            }
            

            //Dine Options
            
            if (rb_DineIn.Checked)
            {
                lst_Order.Items.Add("Dine Option: Dine In");
            }
            else if (rb_TakeOut.Checked)
            {
                lst_Order.Items.Add("Dine Option: Take Out");
            }
            else if (rb_Delivery.Checked)
            {
                lst_Order.Items.Add("Dine Option: Delivery");
            }
            else
            {
                MessageBox.Show("Please select Dine Option," + "\n" + "Thank you", "Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            //Payment Method
           
            if (rb_Cash.Checked)
            {
                lst_Order.Items.Add("Payment Method: Cash");
            }
            else if (rb_Card.Checked)
            {
                lst_Order.Items.Add("Payment Method: Card");
            }
            else if (rb_EWallet.Checked)
            {
                lst_Order.Items.Add("Payment Method: E-Wallet");
            }
            else
            {
                MessageBox.Show("Please select Payment Method," + "\n" + "Thank you", "Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btn_Confirm_Click(object sender, EventArgs e)
        {
            lst_Order.Items.Add("Note:");
            lst_Order.Items.Add(txt_Input.Text);
            txt_Input.Clear();
            txt_Input.Focus();


            //Restart or Refresh
            cmb_MainDish.SelectedIndex = -1;
            chk_MisoSoup.Checked = false;
            chk_SteamedEdamame.Checked = false;
            chk_PickledVeg.Checked = false;
            chk_GyozaDumplings.Checked = false;
            chk_SeaweedSalad.Checked = false;
            chk_Tamago.Checked = false;
            chk_Rice.Checked = false;
            chk_Tempura.Checked = false;
            chk_Sauce.Checked = false;
            chk_EdibleFlower.Checked = false;
            rb_Card.Checked = false;
            rb_Cash.Checked = false;
            rb_EWallet.Checked = false;
            rb_DineIn.Checked = false;
            rb_TakeOut.Checked = false;
            rb_Delivery.Checked = false;


            string Order = "";
            foreach (string Item in lst_Order.Items)
            {
                Order += Item + "\n";
            }
            MessageBox.Show(Order, "Order Summary", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            while(lst_Order.SelectedItems.Count > 0)
            {
                lst_Order.Items.Remove(lst_Order.SelectedItems[0]);
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            lst_Order.Items.Clear();
        }

        
    }
}
