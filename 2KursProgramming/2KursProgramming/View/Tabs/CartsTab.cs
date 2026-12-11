using _2KursProgramming.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Windows.Forms;

namespace _2KursProgramming.View.Tabs
{
    public partial class CartsTab : UserControl
    {
        public Store _store = new Store();
        BindingList<Item> CartItems = new BindingList<Item>();
        BindingList<Customer> CartCustomers = new BindingList<Customer>();
        BindingList<Item> CurrentCustomer = new BindingList<Item>();

        public CartsTab()
        {
            InitializeComponent();
            CustomersCombobox.DataSource = CartCustomers;
            CartItemListbox.DataSource = CartItems;
            CartListbox.DataSource = CurrentCustomer;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Customer> CartCustomersUpdater
        {
            get { return CartCustomers; }
            set
            {
                CartCustomers = value;
                CustomersCombobox.DataSource = CartCustomers;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Item> CartItemUpdater
        {
            get { return CartItems; }
            set
            {
                CartItems = value;
                CartItemListbox.DataSource = CartItems;
            }
        }

        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            if (CartItemListbox.SelectedIndex >= 0)
            {
                Item Ash = (Item)CartItemListbox.SelectedItem;
                int Length = PriceTxt.Text.Length;
                CurrentCustomer.Add(Ash);
                PriceTxt.Text = (double.Parse(PriceTxt.Text) + Ash.Cost).ToString() + ",0";
                if (Length < PriceTxt.Text.Length)
                {
                    PriceTxt.Location = new Point(PriceTxt.Location.X - (PriceTxt.Text.Length - Length) * 13, PriceTxt.Location.Y);
                }
                ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems = CurrentCustomer.ToList();
            }
        }

        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            if (CartListbox.SelectedIndex >= 0)
            {
                Item Ash = (Item)CartListbox.SelectedItem;
                int Length = PriceTxt.Text.Length;
                PriceTxt.Text = (Math.Round(double.Parse(PriceTxt.Text) - Ash.Cost, 1)).ToString() + ",0";
                if (Length > PriceTxt.Text.Length)
                {
                    PriceTxt.Location = new Point(PriceTxt.Location.X + (Length - PriceTxt.Text.Length) * 13, PriceTxt.Location.Y);
                }
                CurrentCustomer.Remove(Ash);
                ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems = CurrentCustomer.ToList();
            }
        }

        private void ClearCartButton_Click(object sender, EventArgs e)
        {
            CurrentCustomer.Clear();
            ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems = CurrentCustomer.ToList();
            PriceTxt.Location = new Point(PriceTxt.Location.X + (PriceTxt.Text.Length - 4) * 13, PriceTxt.Location.Y);
            PriceTxt.Text = "0,00";
        }

        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (CartListbox.Items.Count > 0 && CustomersCombobox.SelectedItem is Customer customer)
            {
                List<Item> TestItemList = new List<Item>(CurrentCustomer.ToList());
                Order NewOrder = new Order(((Customer)CustomersCombobox.SelectedItem).Address, TestItemList);
                ((Customer)CustomersCombobox.SelectedItem).CartItems.Add(NewOrder);
                CurrentCustomer.Clear();
                ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems.Clear();
                PriceTxt.Location = new Point(PriceTxt.Location.X + (PriceTxt.Text.Length - 4) * 13, PriceTxt.Location.Y);
                PriceTxt.Text = "0,00";
            }
        }
        public void RefreshData()
        {
            CustomersCombobox.DataSource = CartCustomers;
            CustomersCombobox.Text = "";
            CartItemListbox.DataSource = CartItems;
            //CartListbox.DataSource = CurrentCustomer;
        }

        private void CustomersCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentCustomer.Clear();
            if (((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems.Count > 0)
            {
                foreach (Item item in ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems)
                {
                    CurrentCustomer.Add(item);
                }
                int Length = PriceTxt.Text.Length;
                PriceTxt.Text = ((Customer)CustomersCombobox.SelectedItem).CustomerCart.Amount.ToString() + ",0";
                if (Length < PriceTxt.Text.Length)
                {
                    PriceTxt.Location = new Point(PriceTxt.Location.X - (PriceTxt.Text.Length - Length) * 13, PriceTxt.Location.Y);
                }
                else if (Length > PriceTxt.Text.Length)
                {
                    PriceTxt.Location = new Point(PriceTxt.Location.X + (Length - PriceTxt.Text.Length) * 13, PriceTxt.Location.Y);
                }
                RefreshData();
            }
            else
            {
                PriceTxt.Location = new Point(PriceTxt.Location.X + (PriceTxt.Text.Length - 4) * 13, PriceTxt.Location.Y);
                PriceTxt.Text = "0,00";
            }
        }
    }
}