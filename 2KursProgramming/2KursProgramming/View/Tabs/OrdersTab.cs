using _2KursProgramming.Model;
using _2KursProgramming.Model.Enums;
using _2KursProgramming.Model.Orders;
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
        /// <summary>
        /// Текущий выбранный заказ.
        /// </summary>
        private Order _selectedOrder;
        /// <summary>
        /// Текущий выбранный приоритетный заказ, если выбранный заказ относится к типу PriorityOrder.
        /// </summary>
        private PriorityOrder _selectedPriorityOrder;
        /// <summary>
        /// Список клиентов, заказы которых отображаются на вкладке.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Customer> OrderCustomers { get; set; } = [];
        /// <summary>
        /// Список заказов, используемый для отображения и поиска заказов.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Order> OrderOrders { get; set; } = [];
        /// <summary>
        /// Инициализирует вкладку заказов, настраивает элементы управления
        /// и загружает существующие заказы клиентов.
        /// </summary>
        public OrdersTab()
        {
            InitializeComponent();
            // Запрет редактирования адреса через элемент управления.
            AddressControl.ReadOnly = true;
            // Заполнение списка возможных статусов заказа.
            StatusCombobox.DataSource = Enum.GetValues(typeof(OrderStatus));
            // Очистка таблицы и списка перед загрузкой заказов.
            OrderTable.Rows.Clear();
            OrderOrders.Clear();
            // Перебор всех клиентов и добавление их заказов в общий список и таблицу.
            foreach (Customer customer in OrderCustomers)
            {
                if (customer.CartItems.Count > 0)
                {
                    foreach (Order order in customer.CartItems)
                    {
                        OrderOrders.Add(order);
                        OrderTable.Rows.Add(order.OrderId, order.OrderData, order.OrderStatus, customer.Fullname, order.OrderAddress, order.TotalyCost, order.TotalColumnCost);
                    }
                }
            }
            // Заполнение списка доступных временных интервалов доставки.
            OrderDeliveryTimeComboBox.Items.AddRange(new string[]
            {
                "9:00 – 11:00",
                "11:00 – 13:00",
                "13:00 – 15:00",
                "15:00 – 17:00",
                "17:00 – 19:00",
                "19:00 – 21:00"
            });
        }
        /// <summary>
        /// Обновляет таблицу заказов на основе актуальных данных клиентов.
        /// </summary>  
        public void RefreshData()
        {
            // Очистка таблицы и списка перед повторной загрузкой данных.
            OrderTable.Rows.Clear();
            OrderOrders.Clear();
            // Повторное получение всех заказов из списков клиентов.
            foreach (Customer customer in OrderCustomers)
            {
                if (customer.CartItems.Count > 0)
                {
                    foreach (Order order in customer.CartItems)
                    {
                        OrderOrders.Add(order);
                        OrderTable.Rows.Add(order.OrderId, order.OrderData, order.OrderStatus, customer.Fullname, order.OrderAddress, order.TotalyCost, order.TotalColumnCost);
                    }
                }
            }
        }
        /// <summary>
        /// Обрабатывает изменение выбранной строки таблицы заказов.
        /// Отображает подробную информацию о выбранном заказе.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void OrderTable_SelectionChanged(object sender, EventArgs e)
        {
            // Проверка наличия выбранной строки.
            if (OrderTable.SelectedRows.Count != 0)
            {
                // Сохранение текущей длины текста для последующего смещения поля стоимости.
                int Length = PriceTxt.Text.Length;
                DataGridViewRow selectedRow = OrderTable.SelectedRows[0];
                // Отображение стоимости заказа и корректировка положения поля.
                PriceTxt.Text = selectedRow.Cells["Column_Amount"].Value.ToString() + ",0";
                PriceTxt.Location = new Point(PriceTxt.Location.X + (Length - PriceTxt.Text.Length) * 13, PriceTxt.Location.Y);
                // Заполнение полей идентификатора, даты создания и статуса заказа.
                IdTextbox.Text = selectedRow.Cells["Column_ID"].Value.ToString();
                CreatedTextbox.Text = selectedRow.Cells["Column_Created"].Value.ToString();
                StatusCombobox.Text = selectedRow.Cells["Column_Status"].Value.ToString();
                // Отображение адреса доставки выбранного заказа.
                AddressControl.AddressSetter(((Address)selectedRow.Cells["Column_Address"].Value).Index, ((Address)selectedRow.Cells["Column_Address"].Value).Country, ((Address)selectedRow.Cells["Column_Address"].Value).City, ((Address)selectedRow.Cells["Column_Address"].Value).Street, ((Address)selectedRow.Cells["Column_Address"].Value).Building, ((Address)selectedRow.Cells["Column_Address"].Value).Apartment);
                // Отображение списка товаров, входящих в заказ.
                // Получаем ID выбранного заказа
                int selectedOrderId = Convert.ToInt32(selectedRow.Cells["Column_ID"].Value);

                // Ищем заказ с соответствующим ID
                Order selectedOrder = OrderOrders.FirstOrDefault(order => order.OrderId == selectedOrderId);

                // Проверяем, удалось ли найти заказ
                if (selectedOrder != null)
                {
                    OrderItemsListbox.DataSource = selectedOrder.OrderItemList;
                }
                else
                {
                    OrderItemsListbox.DataSource = null;
                }
                // Поиск объекта заказа по его идентификатору и установка его в качестве выбранного.
                int id = (int)selectedRow.Cells["Column_ID"].Value;
                Order order = OrderOrders.FirstOrDefault(o => o.OrderId == id);
                SelectedOrder = order;
            }
        }
        /// <summary>
        /// Обрабатывает изменение выбранного статуса и обновляет статус выделенных заказов в таблице.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void StatusCombobox_SelectedValueChanged(object sender, EventArgs e)
        {
            // Применение выбранного статуса ко всем выделенным строкам таблицы.
            foreach (DataGridViewRow selectedRow in OrderTable.SelectedRows)
            {
                selectedRow.Cells["Column_Status"].Value = StatusCombobox.Text;
            }
        }
        /// <summary>
        /// Обрабатывает изменение выбранного времени доставки.
        /// Обновляет время доставки текущего приоритетного заказа.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void OrderDeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Проверка наличия выбранного приоритетного заказа и временного интервала.
            if (_selectedPriorityOrder != null && OrderDeliveryTimeComboBox.SelectedItem != null)
            {
                // Сохранение выбранного времени доставки в объекте заказа.
                _selectedPriorityOrder.DeliveryTime = OrderDeliveryTimeComboBox.SelectedItem.ToString();
            }
        }
        /// <summary>
        /// Предоставляет доступ к текущему выбранному заказу.
        /// При выборе приоритетного заказа отображает панель настройки времени доставки.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Order SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                // Проверка, является ли выбранный заказ приоритетным.
                if (value is PriorityOrder priority)
                {
                    // Сохранение приоритетного заказа и отображение панели его настроек.
                    _selectedPriorityOrder = priority;
                    PriorityPanel.Visible = true;
                    // Отображение текущего времени доставки приоритетного заказа.
                    OrderDeliveryTimeComboBox.SelectedItem = priority.DeliveryTime;
                }
                else
                {
                    // Сброс ссылки на приоритетный заказ и скрытие панели настроек.
                    _selectedPriorityOrder = null;
                    PriorityPanel.Visible = false;
                }
            }
        }
    }
}
