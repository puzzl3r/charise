namespace MealOrder
{
    partial class frm_MealOrder
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txt_Input = new System.Windows.Forms.TextBox();
            this.lst_Order = new System.Windows.Forms.ListBox();
            this.btn_Remove = new System.Windows.Forms.Button();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.btn_Confirm = new System.Windows.Forms.Button();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.lbl_MainDish = new System.Windows.Forms.Label();
            this.cmb_MainDish = new System.Windows.Forms.ComboBox();
            this.gb_AddOns = new System.Windows.Forms.GroupBox();
            this.chk_EdibleFlower = new System.Windows.Forms.CheckBox();
            this.chk_Sauce = new System.Windows.Forms.CheckBox();
            this.chk_Tempura = new System.Windows.Forms.CheckBox();
            this.chk_Rice = new System.Windows.Forms.CheckBox();
            this.chk_Tamago = new System.Windows.Forms.CheckBox();
            this.chk_SeaweedSalad = new System.Windows.Forms.CheckBox();
            this.chk_GyozaDumplings = new System.Windows.Forms.CheckBox();
            this.chk_PickledVeg = new System.Windows.Forms.CheckBox();
            this.chk_SteamedEdamame = new System.Windows.Forms.CheckBox();
            this.chk_MisoSoup = new System.Windows.Forms.CheckBox();
            this.gb_Payment = new System.Windows.Forms.GroupBox();
            this.rb_EWallet = new System.Windows.Forms.RadioButton();
            this.rb_Card = new System.Windows.Forms.RadioButton();
            this.rb_Cash = new System.Windows.Forms.RadioButton();
            this.gb_DineOption = new System.Windows.Forms.GroupBox();
            this.rb_Delivery = new System.Windows.Forms.RadioButton();
            this.rb_TakeOut = new System.Windows.Forms.RadioButton();
            this.rb_DineIn = new System.Windows.Forms.RadioButton();
            this.btn_Add = new System.Windows.Forms.Button();
            this.gb_AddOns.SuspendLayout();
            this.gb_Payment.SuspendLayout();
            this.gb_DineOption.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_Input
            // 
            this.txt_Input.Location = new System.Drawing.Point(20, 462);
            this.txt_Input.Multiline = true;
            this.txt_Input.Name = "txt_Input";
            this.txt_Input.Size = new System.Drawing.Size(478, 46);
            this.txt_Input.TabIndex = 1;
            // 
            // lst_Order
            // 
            this.lst_Order.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lst_Order.FormattingEnabled = true;
            this.lst_Order.ItemHeight = 16;
            this.lst_Order.Location = new System.Drawing.Point(20, 22);
            this.lst_Order.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lst_Order.Name = "lst_Order";
            this.lst_Order.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lst_Order.Size = new System.Drawing.Size(478, 420);
            this.lst_Order.TabIndex = 0;
            // 
            // btn_Remove
            // 
            this.btn_Remove.BackColor = System.Drawing.Color.White;
            this.btn_Remove.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Remove.Location = new System.Drawing.Point(278, 526);
            this.btn_Remove.Name = "btn_Remove";
            this.btn_Remove.Size = new System.Drawing.Size(220, 46);
            this.btn_Remove.TabIndex = 2;
            this.btn_Remove.Text = "REMOVE";
            this.btn_Remove.UseVisualStyleBackColor = false;
            this.btn_Remove.Click += new System.EventHandler(this.btn_Remove_Click);
            // 
            // btn_Clear
            // 
            this.btn_Clear.BackColor = System.Drawing.Color.White;
            this.btn_Clear.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Clear.Location = new System.Drawing.Point(278, 578);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(220, 46);
            this.btn_Clear.TabIndex = 3;
            this.btn_Clear.Text = "CLEAR";
            this.btn_Clear.UseVisualStyleBackColor = false;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // btn_Confirm
            // 
            this.btn_Confirm.BackColor = System.Drawing.Color.White;
            this.btn_Confirm.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Confirm.Location = new System.Drawing.Point(20, 526);
            this.btn_Confirm.Name = "btn_Confirm";
            this.btn_Confirm.Size = new System.Drawing.Size(220, 98);
            this.btn_Confirm.TabIndex = 4;
            this.btn_Confirm.Text = "CONFIRM";
            this.btn_Confirm.UseVisualStyleBackColor = false;
            this.btn_Confirm.Click += new System.EventHandler(this.btn_Confirm_Click);
            // 
            // lbl_Title
            // 
            this.lbl_Title.AutoSize = true;
            this.lbl_Title.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Title.Font = new System.Drawing.Font("Papyrus", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.Location = new System.Drawing.Point(548, 22);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(361, 46);
            this.lbl_Title.TabIndex = 5;
            this.lbl_Title.Text = "\"Floral Garden Restaurant\"";
            // 
            // lbl_MainDish
            // 
            this.lbl_MainDish.AutoSize = true;
            this.lbl_MainDish.BackColor = System.Drawing.Color.Transparent;
            this.lbl_MainDish.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MainDish.Location = new System.Drawing.Point(547, 86);
            this.lbl_MainDish.Name = "lbl_MainDish";
            this.lbl_MainDish.Size = new System.Drawing.Size(122, 28);
            this.lbl_MainDish.TabIndex = 6;
            this.lbl_MainDish.Text = "Main Dish ";
            // 
            // cmb_MainDish
            // 
            this.cmb_MainDish.FormattingEnabled = true;
            this.cmb_MainDish.Location = new System.Drawing.Point(552, 117);
            this.cmb_MainDish.Name = "cmb_MainDish";
            this.cmb_MainDish.Size = new System.Drawing.Size(291, 30);
            this.cmb_MainDish.TabIndex = 7;
            // 
            // gb_AddOns
            // 
            this.gb_AddOns.BackColor = System.Drawing.Color.Transparent;
            this.gb_AddOns.Controls.Add(this.chk_EdibleFlower);
            this.gb_AddOns.Controls.Add(this.chk_Sauce);
            this.gb_AddOns.Controls.Add(this.chk_Tempura);
            this.gb_AddOns.Controls.Add(this.chk_Rice);
            this.gb_AddOns.Controls.Add(this.chk_Tamago);
            this.gb_AddOns.Controls.Add(this.chk_SeaweedSalad);
            this.gb_AddOns.Controls.Add(this.chk_GyozaDumplings);
            this.gb_AddOns.Controls.Add(this.chk_PickledVeg);
            this.gb_AddOns.Controls.Add(this.chk_SteamedEdamame);
            this.gb_AddOns.Controls.Add(this.chk_MisoSoup);
            this.gb_AddOns.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_AddOns.ForeColor = System.Drawing.Color.Maroon;
            this.gb_AddOns.Location = new System.Drawing.Point(552, 163);
            this.gb_AddOns.Name = "gb_AddOns";
            this.gb_AddOns.Size = new System.Drawing.Size(291, 461);
            this.gb_AddOns.TabIndex = 8;
            this.gb_AddOns.TabStop = false;
            this.gb_AddOns.Text = "ADD ONS";
            // 
            // chk_EdibleFlower
            // 
            this.chk_EdibleFlower.AutoSize = true;
            this.chk_EdibleFlower.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_EdibleFlower.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_EdibleFlower.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_EdibleFlower.Location = new System.Drawing.Point(27, 379);
            this.chk_EdibleFlower.Name = "chk_EdibleFlower";
            this.chk_EdibleFlower.Size = new System.Drawing.Size(178, 26);
            this.chk_EdibleFlower.TabIndex = 9;
            this.chk_EdibleFlower.Text = "Edible Flower Garnish";
            this.chk_EdibleFlower.UseVisualStyleBackColor = true;
            // 
            // chk_Sauce
            // 
            this.chk_Sauce.AutoSize = true;
            this.chk_Sauce.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_Sauce.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_Sauce.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_Sauce.Location = new System.Drawing.Point(27, 342);
            this.chk_Sauce.Name = "chk_Sauce";
            this.chk_Sauce.Size = new System.Drawing.Size(112, 26);
            this.chk_Sauce.TabIndex = 8;
            this.chk_Sauce.Text = "Extra Sauce ";
            this.chk_Sauce.UseVisualStyleBackColor = true;
            // 
            // chk_Tempura
            // 
            this.chk_Tempura.AutoSize = true;
            this.chk_Tempura.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_Tempura.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_Tempura.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_Tempura.Location = new System.Drawing.Point(26, 304);
            this.chk_Tempura.Name = "chk_Tempura";
            this.chk_Tempura.Size = new System.Drawing.Size(121, 26);
            this.chk_Tempura.TabIndex = 7;
            this.chk_Tempura.Text = "Tempura Side";
            this.chk_Tempura.UseVisualStyleBackColor = true;
            // 
            // chk_Rice
            // 
            this.chk_Rice.AutoSize = true;
            this.chk_Rice.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_Rice.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_Rice.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_Rice.Location = new System.Drawing.Point(26, 266);
            this.chk_Rice.Name = "chk_Rice";
            this.chk_Rice.Size = new System.Drawing.Size(120, 26);
            this.chk_Rice.TabIndex = 6;
            this.chk_Rice.Text = "Rice Upgrade";
            this.chk_Rice.UseVisualStyleBackColor = true;
            // 
            // chk_Tamago
            // 
            this.chk_Tamago.AutoSize = true;
            this.chk_Tamago.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_Tamago.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_Tamago.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_Tamago.Location = new System.Drawing.Point(27, 228);
            this.chk_Tamago.Name = "chk_Tamago";
            this.chk_Tamago.Size = new System.Drawing.Size(222, 26);
            this.chk_Tamago.TabIndex = 5;
            this.chk_Tamago.Text = "Tamago (Sweet Egg Omelet)";
            this.chk_Tamago.UseVisualStyleBackColor = true;
            // 
            // chk_SeaweedSalad
            // 
            this.chk_SeaweedSalad.AutoSize = true;
            this.chk_SeaweedSalad.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_SeaweedSalad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_SeaweedSalad.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_SeaweedSalad.Location = new System.Drawing.Point(27, 190);
            this.chk_SeaweedSalad.Name = "chk_SeaweedSalad";
            this.chk_SeaweedSalad.Size = new System.Drawing.Size(128, 26);
            this.chk_SeaweedSalad.TabIndex = 4;
            this.chk_SeaweedSalad.Text = "Seaweed Salad";
            this.chk_SeaweedSalad.UseVisualStyleBackColor = true;
            // 
            // chk_GyozaDumplings
            // 
            this.chk_GyozaDumplings.AutoSize = true;
            this.chk_GyozaDumplings.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_GyozaDumplings.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_GyozaDumplings.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_GyozaDumplings.Location = new System.Drawing.Point(27, 152);
            this.chk_GyozaDumplings.Name = "chk_GyozaDumplings";
            this.chk_GyozaDumplings.Size = new System.Drawing.Size(152, 26);
            this.chk_GyozaDumplings.TabIndex = 3;
            this.chk_GyozaDumplings.Text = "Gyoza Dumplings";
            this.chk_GyozaDumplings.UseVisualStyleBackColor = true;
            // 
            // chk_PickledVeg
            // 
            this.chk_PickledVeg.AutoSize = true;
            this.chk_PickledVeg.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_PickledVeg.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_PickledVeg.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_PickledVeg.Location = new System.Drawing.Point(27, 114);
            this.chk_PickledVeg.Name = "chk_PickledVeg";
            this.chk_PickledVeg.Size = new System.Drawing.Size(245, 26);
            this.chk_PickledVeg.TabIndex = 2;
            this.chk_PickledVeg.Text = "Pickled Vegetables (Tsukemono)";
            this.chk_PickledVeg.UseVisualStyleBackColor = true;
            // 
            // chk_SteamedEdamame
            // 
            this.chk_SteamedEdamame.AutoSize = true;
            this.chk_SteamedEdamame.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_SteamedEdamame.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_SteamedEdamame.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_SteamedEdamame.Location = new System.Drawing.Point(27, 76);
            this.chk_SteamedEdamame.Name = "chk_SteamedEdamame";
            this.chk_SteamedEdamame.Size = new System.Drawing.Size(160, 26);
            this.chk_SteamedEdamame.TabIndex = 1;
            this.chk_SteamedEdamame.Text = "Steamed Edamame";
            this.chk_SteamedEdamame.UseVisualStyleBackColor = true;
            // 
            // chk_MisoSoup
            // 
            this.chk_MisoSoup.AutoSize = true;
            this.chk_MisoSoup.FlatAppearance.CheckedBackColor = System.Drawing.Color.Red;
            this.chk_MisoSoup.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_MisoSoup.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_MisoSoup.Location = new System.Drawing.Point(27, 38);
            this.chk_MisoSoup.Name = "chk_MisoSoup";
            this.chk_MisoSoup.Size = new System.Drawing.Size(99, 26);
            this.chk_MisoSoup.TabIndex = 0;
            this.chk_MisoSoup.Text = "Miso Soup";
            this.chk_MisoSoup.UseVisualStyleBackColor = true;
            // 
            // gb_Payment
            // 
            this.gb_Payment.BackColor = System.Drawing.Color.Transparent;
            this.gb_Payment.Controls.Add(this.rb_EWallet);
            this.gb_Payment.Controls.Add(this.rb_Card);
            this.gb_Payment.Controls.Add(this.rb_Cash);
            this.gb_Payment.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Payment.ForeColor = System.Drawing.Color.DarkRed;
            this.gb_Payment.Location = new System.Drawing.Point(879, 320);
            this.gb_Payment.Name = "gb_Payment";
            this.gb_Payment.Size = new System.Drawing.Size(291, 204);
            this.gb_Payment.TabIndex = 9;
            this.gb_Payment.TabStop = false;
            this.gb_Payment.Text = "PAYMENT MATHOD";
            // 
            // rb_EWallet
            // 
            this.rb_EWallet.AutoSize = true;
            this.rb_EWallet.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_EWallet.Location = new System.Drawing.Point(30, 130);
            this.rb_EWallet.Name = "rb_EWallet";
            this.rb_EWallet.Size = new System.Drawing.Size(111, 32);
            this.rb_EWallet.TabIndex = 32;
            this.rb_EWallet.TabStop = true;
            this.rb_EWallet.Text = "E-Wallet";
            this.rb_EWallet.UseVisualStyleBackColor = true;
            // 
            // rb_Card
            // 
            this.rb_Card.AutoSize = true;
            this.rb_Card.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_Card.Location = new System.Drawing.Point(30, 92);
            this.rb_Card.Name = "rb_Card";
            this.rb_Card.Size = new System.Drawing.Size(77, 32);
            this.rb_Card.TabIndex = 31;
            this.rb_Card.TabStop = true;
            this.rb_Card.Text = "Card";
            this.rb_Card.UseVisualStyleBackColor = true;
            // 
            // rb_Cash
            // 
            this.rb_Cash.AutoSize = true;
            this.rb_Cash.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_Cash.Location = new System.Drawing.Point(30, 54);
            this.rb_Cash.Name = "rb_Cash";
            this.rb_Cash.Size = new System.Drawing.Size(78, 32);
            this.rb_Cash.TabIndex = 30;
            this.rb_Cash.TabStop = true;
            this.rb_Cash.Text = "Cash";
            this.rb_Cash.UseVisualStyleBackColor = true;
            // 
            // gb_DineOption
            // 
            this.gb_DineOption.BackColor = System.Drawing.Color.Transparent;
            this.gb_DineOption.Controls.Add(this.rb_Delivery);
            this.gb_DineOption.Controls.Add(this.rb_TakeOut);
            this.gb_DineOption.Controls.Add(this.rb_DineIn);
            this.gb_DineOption.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_DineOption.ForeColor = System.Drawing.Color.Maroon;
            this.gb_DineOption.Location = new System.Drawing.Point(879, 86);
            this.gb_DineOption.Name = "gb_DineOption";
            this.gb_DineOption.Size = new System.Drawing.Size(291, 222);
            this.gb_DineOption.TabIndex = 10;
            this.gb_DineOption.TabStop = false;
            this.gb_DineOption.Text = "DINE OPTION";
            // 
            // rb_Delivery
            // 
            this.rb_Delivery.AutoSize = true;
            this.rb_Delivery.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_Delivery.Location = new System.Drawing.Point(30, 133);
            this.rb_Delivery.Name = "rb_Delivery";
            this.rb_Delivery.Size = new System.Drawing.Size(112, 32);
            this.rb_Delivery.TabIndex = 29;
            this.rb_Delivery.TabStop = true;
            this.rb_Delivery.Text = "Delivery";
            this.rb_Delivery.UseVisualStyleBackColor = true;
            // 
            // rb_TakeOut
            // 
            this.rb_TakeOut.AutoSize = true;
            this.rb_TakeOut.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_TakeOut.Location = new System.Drawing.Point(30, 95);
            this.rb_TakeOut.Name = "rb_TakeOut";
            this.rb_TakeOut.Size = new System.Drawing.Size(115, 32);
            this.rb_TakeOut.TabIndex = 28;
            this.rb_TakeOut.TabStop = true;
            this.rb_TakeOut.Text = "Take Out";
            this.rb_TakeOut.UseVisualStyleBackColor = true;
            // 
            // rb_DineIn
            // 
            this.rb_DineIn.AutoSize = true;
            this.rb_DineIn.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_DineIn.Location = new System.Drawing.Point(30, 57);
            this.rb_DineIn.Name = "rb_DineIn";
            this.rb_DineIn.Size = new System.Drawing.Size(102, 32);
            this.rb_DineIn.TabIndex = 27;
            this.rb_DineIn.TabStop = true;
            this.rb_DineIn.Text = "Dine In";
            this.rb_DineIn.UseVisualStyleBackColor = true;
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.White;
            this.btn_Add.Font = new System.Drawing.Font("Palatino Linotype", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.Location = new System.Drawing.Point(879, 544);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btn_Add.Size = new System.Drawing.Size(291, 80);
            this.btn_Add.TabIndex = 11;
            this.btn_Add.Text = "ADD";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // frm_MealOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MealOrder.Properties.Resources.bg6;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1200, 647);
            this.Controls.Add(this.gb_DineOption);
            this.Controls.Add(this.gb_Payment);
            this.Controls.Add(this.btn_Add);
            this.Controls.Add(this.gb_AddOns);
            this.Controls.Add(this.cmb_MainDish);
            this.Controls.Add(this.lbl_MainDish);
            this.Controls.Add(this.lbl_Title);
            this.Controls.Add(this.btn_Confirm);
            this.Controls.Add(this.btn_Clear);
            this.Controls.Add(this.btn_Remove);
            this.Controls.Add(this.txt_Input);
            this.Controls.Add(this.lst_Order);
            this.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Maroon;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "frm_MealOrder";
            this.Text = "Meal Order";
            this.Load += new System.EventHandler(this.frm_MealOrder_Load);
            this.gb_AddOns.ResumeLayout(false);
            this.gb_AddOns.PerformLayout();
            this.gb_Payment.ResumeLayout(false);
            this.gb_Payment.PerformLayout();
            this.gb_DineOption.ResumeLayout(false);
            this.gb_DineOption.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lst_Order;
        private System.Windows.Forms.Button btn_Remove;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.Button btn_Confirm;
        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Label lbl_MainDish;
        private System.Windows.Forms.ComboBox cmb_MainDish;
        private System.Windows.Forms.GroupBox gb_AddOns;
        private System.Windows.Forms.GroupBox gb_Payment;
        private System.Windows.Forms.GroupBox gb_DineOption;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.CheckBox chk_EdibleFlower;
        private System.Windows.Forms.CheckBox chk_Sauce;
        private System.Windows.Forms.CheckBox chk_Tempura;
        private System.Windows.Forms.CheckBox chk_Rice;
        private System.Windows.Forms.CheckBox chk_Tamago;
        private System.Windows.Forms.CheckBox chk_SeaweedSalad;
        private System.Windows.Forms.CheckBox chk_GyozaDumplings;
        private System.Windows.Forms.CheckBox chk_PickledVeg;
        private System.Windows.Forms.CheckBox chk_SteamedEdamame;
        private System.Windows.Forms.CheckBox chk_MisoSoup;
        private System.Windows.Forms.RadioButton rb_EWallet;
        private System.Windows.Forms.RadioButton rb_Card;
        private System.Windows.Forms.RadioButton rb_Cash;
        private System.Windows.Forms.RadioButton rb_Delivery;
        private System.Windows.Forms.RadioButton rb_TakeOut;
        private System.Windows.Forms.RadioButton rb_DineIn;
        private System.Windows.Forms.TextBox txt_Input;
    }
}

