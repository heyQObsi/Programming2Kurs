using _2KursProgramming.Model;
using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _2KursProgramming.View.Tabs
{
    public partial class OrdersTab : UserControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Customer> OrderCustomers { get; set; } = [];
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Order> OrderOrders { get; set; } = [];
        public OrdersTab()
        {
            InitializeComponent();
            AddressControl.ReadOnly = true;
            StatusCombobox.DataSource = Enum.GetValues(typeof(OrderStatus));
            OrderTable.Rows.Clear();
            OrderOrders.Clear();
            foreach (Customer customer in OrderCustomers)
            {
                if (customer.CartItems.Count > 0)
                {
                    foreach (Order order in customer.CartItems)
                    {
                        OrderOrders.Add(order);
                        OrderTable.Rows.Add(order.OrderId, order.OrderData, order.OrderStatus, customer.Fullname, order.OrderAddress, order.TotalyCost);
                    }
                }
            }
        }
        public void RefreshData()
        {
            OrderTable.Rows.Clear();
            OrderOrders.Clear();
            foreach (Customer customer in OrderCustomers)
            {
                if (customer.CartItems.Count > 0)
                {
                    foreach (Order order in customer.CartItems)
                    {
                        OrderOrders.Add(order);
                        OrderTable.Rows.Add(order.OrderId, order.OrderData, order.OrderStatus, customer.Fullname, order.OrderAddress, order.TotalyCost);
                    }
                }
            }
        }

        private void OrderTable_SelectionChanged(object sender, EventArgs e)
        {
            if (OrderTable.SelectedRows.Count != 0)
            {
                int Length = PriceTxt.Text.Length;
                DataGridViewRow selectedRow = OrderTable.SelectedRows[0];
                PriceTxt.Text = selectedRow.Cells["Column_Amount"].Value.ToString() + ",0";
                PriceTxt.Location = new Point(PriceTxt.Location.X + (Length - PriceTxt.Text.Length) * 13, PriceTxt.Location.Y);
                IdTextbox.Text = selectedRow.Cells["Column_ID"].Value.ToString();
                CreatedTextbox.Text = selectedRow.Cells["Column_Created"].Value.ToString();
                StatusCombobox.Text = selectedRow.Cells["Column_Status"].Value.ToString();
                AddressControl.AddressSetter(((Address)selectedRow.Cells["Column_Address"].Value).Index, ((Address)selectedRow.Cells["Column_Address"].Value).Country, ((Address)selectedRow.Cells["Column_Address"].Value).City, ((Address)selectedRow.Cells["Column_Address"].Value).Street, ((Address)selectedRow.Cells["Column_Address"].Value).Building, ((Address)selectedRow.Cells["Column_Address"].Value).Apartment);
                OrderItemsListbox.DataSource = OrderOrders[(int)selectedRow.Cells["Column_ID"].Value].OrderItemList;
            }
        }

        private void StatusCombobox_SelectedValueChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow selectedRow in OrderTable.SelectedRows)
            {
                selectedRow.Cells["Column_Status"].Value = StatusCombobox.Text;
            }
        }
    }
}
