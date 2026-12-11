using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _2KursProgramming.Model
{
    public class Order
    {
        readonly private int _id = 0;
        readonly private string _data = "";
        private OrderStatus _orderStatus;
        private Address _address;
        private List<Item> _itemlist = [];
        private double _totalycost = 0;
        public int OrderId { get { return _id; }}
        public string OrderData { get { return _data; }}
        public OrderStatus OrderStatus { get { return _orderStatus; } set { _orderStatus = value; } }
        public Address OrderAddress { get { return _address; } set { _address = value; } }
        public List<Item> OrderItemList { get { return _itemlist; } set { _itemlist = value; } }
        public double TotalyCost { get { return _totalycost; } set { _totalycost = value; } }
        public Order() { }
        public Order(Address address, List<Item> items)
        {
            _id = IdGenerator.OrderGetNextId();
            _data = DateTime.Now.ToString();
            OrderAddress = address;
            OrderItemList = new List<Item>(items);
            OrderStatus = OrderStatus.New;
            foreach (Item item in OrderItemList)
            {
                TotalyCost += item.Cost;
            }
        }
    }
}
