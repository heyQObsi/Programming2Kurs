using _2KursProgramming.Model;
using _2KursProgramming.Model.Orders;
using _2KursProgramming.Services;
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
        /// <summary>
        /// Объект магазина, содержащий общие данные приложения.
        /// </summary>
        public Store _store = new Store();
        /// <summary>
        /// Список товаров, доступных для добавления в корзину.
        /// </summary>
        BindingList<Item> CartItems = new BindingList<Item>();
        /// <summary>
        /// Список покупателей, доступных для выбора.
        /// </summary>
        BindingList<Customer> CartCustomers = new BindingList<Customer>();
        /// <summary>
        /// Список товаров в корзине выбранного покупателя.
        /// </summary>
        BindingList<Item> CurrentCustomer = new BindingList<Item>();
        /// <summary>
        /// Инициализирует элементы управления и устанавливает источники данных для списков покупателей и товаров.
        /// </summary>
        public CartsTab()
        {
            InitializeComponent();
            CustomersCombobox.DataSource = CartCustomers;
            CartItemListbox.DataSource = CartItems;
            CartListbox.DataSource = CurrentCustomer;
        }
        /// <summary>
        /// Свойство для получения и обновления списка покупателей в корзине.
        /// При изменении значения обновляет источник данных ComboBox.
        /// </summary>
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
        /// <summary>
        /// Свойство для получения и обновления списка товаров, доступных для добавления в корзину.
        /// При изменении значения обновляет источник данных ListBox.
        /// </summary>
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
        /// <summary>
        /// Обрабатывает нажатие кнопки добавления выбранного товара в корзину покупателя.
        /// </summary>
        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            if (CartItemListbox.SelectedIndex >= 0)
            {
                // Получение выбранного товара и сохранение текущей длины отображаемой цены.
                Item SelectedItem = (Item)CartItemListbox.SelectedItem;
                int Length = PriceTxt.Text.Length;
                // Добавление товара в текущую корзину.
                CurrentCustomer.Add(SelectedItem);
                // Пересчёт общей стоимости товаров в корзине.
                PriceTxt.Text = (double.Parse(PriceTxt.Text) + SelectedItem.Cost).ToString() + ",0";
                // Корректировка положения текстового поля в зависимости от изменения длины цены.
                if (Length < PriceTxt.Text.Length)
                {
                    PriceTxt.Location = new Point(PriceTxt.Location.X - (PriceTxt.Text.Length - Length) * 13, PriceTxt.Location.Y);
                }
                // Сохранение актуального состава корзины в объекте выбранного покупателя.
                ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems = CurrentCustomer.ToList();
                CalculateDiscount();
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки удаления выбранного товара из корзины покупателя.
        /// </summary>
        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            if (CartListbox.SelectedIndex >= 0)
            {
                // Получение выбранного товара и сохранение текущей длины отображаемой цены.
                Item SelectedItem = (Item)CartListbox.SelectedItem;
                int Length = PriceTxt.Text.Length;
                // Вычитание стоимости удаляемого товара из общей стоимости корзины.
                PriceTxt.Text = (Math.Round(double.Parse(PriceTxt.Text) - SelectedItem.Cost, 1)).ToString() + ",0";
                // Корректировка положения текстового поля, если длина цены уменьшилась.
                if (Length > PriceTxt.Text.Length)
                {
                    PriceTxt.Location = new Point(PriceTxt.Location.X + (Length - PriceTxt.Text.Length) * 13, PriceTxt.Location.Y);
                }
                // Удаление товара из текущей корзины.
                CurrentCustomer.Remove(SelectedItem);
                // Сохранение обновлённого состава корзины в объекте выбранного покупателя.
                ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems = CurrentCustomer.ToList();
                CalculateDiscount();
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки очистки корзины выбранного покупателя.
        /// </summary>
        private void ClearCartButton_Click(object sender, EventArgs e)
        {
            // Очистка текущего списка товаров и сохранение пустой корзины покупателя.
            CurrentCustomer.Clear();
            ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems = CurrentCustomer.ToList();
            // Возврат текстового поля цены в исходное положение и сброс отображаемой суммы.
            PriceTxt.Location = new Point(PriceTxt.Location.X + (PriceTxt.Text.Length - 4) * 13, PriceTxt.Location.Y);
            PriceTxt.Text = "0,00";
            CalculateDiscount();
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки создания заказа на основе содержимого корзины выбранного покупателя.
        /// </summary>
        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (CartListbox.Items.Count > 0 && CustomersCombobox.SelectedItem is Customer customer)
            {
                // Создание отдельного списка товаров для передачи в новый заказ.
                List<Item> TestItemList = new List<Item>(CurrentCustomer.ToList());
                List<IDiscount> discount = DiscountCheckedListBox.CheckedItems.Cast<IDiscount>().ToList();
                double initialPrice = double.Parse(PriceTxt.Text);
                double TotalCost = initialPrice - discount.Sum(d => d.Calculate(CartListbox.Items.Cast<Item>().ToList()));
                // Создание приоритетного или обычного заказа в зависимости от типа покупателя.
                if (customer.IsPriorety == true)
                {
                    foreach (IDiscount numberedDiscount in discount)
                    {
                        numberedDiscount.Apply(CartListbox.Items.Cast<Item>().ToList());
                    }
                    PriorityOrder NewOrder = new PriorityOrder(((Customer)CustomersCombobox.SelectedItem).Address, TestItemList, TotalCost);
                    ((Customer)CustomersCombobox.SelectedItem).CartItems.Add(NewOrder);
                }
                else
                {
                    foreach (IDiscount numberedDiscount in discount)
                    {
                        numberedDiscount.Apply(CartListbox.Items.Cast<Item>().ToList());
                    }
                    Order NewOrder = new Order(((Customer)CustomersCombobox.SelectedItem).Address, TestItemList, TotalCost);
                    ((Customer)CustomersCombobox.SelectedItem).CartItems.Add(NewOrder);
                }
                // Очистка текущей корзины и сохранённого списка товаров покупателя.
                CurrentCustomer.Clear();
                ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems.Clear();
                // Сброс отображаемой стоимости и возвращение текстового поля в исходное положение.
                PriceTxt.Location = new Point(PriceTxt.Location.X + (PriceTxt.Text.Length - 4) * 13, PriceTxt.Location.Y);
                PriceTxt.Text = "0,00";
                foreach (IDiscount numberedDiscount in customer.Discounts)
                {
                    numberedDiscount.Update(TestItemList);
                }
            }
        }
        /// <summary>
        /// Обновляет источники данных элементов управления, используя актуальные списки покупателей и товаров.
        /// </summary>
        public void RefreshData()
        {
            CustomersCombobox.DataSource = CartCustomers;
            CustomersCombobox.Text = "";
            CartItemListbox.DataSource = CartItems;
        }
        /// <summary>
        /// Обрабатывает изменение выбранного покупателя и загружает его корзину для отображения.
        /// </summary>
        private void CustomersCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Очистка текущего списка перед загрузкой товаров другого покупателя.
            CurrentCustomer.Clear();
            if (((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems.Count > 0)
            {
                // Копирование товаров из сохранённой корзины выбранного покупателя.
                foreach (Item item in ((Customer)CustomersCombobox.SelectedItem).CustomerCart.CartItems)
                {
                    CurrentCustomer.Add(item);
                }
                // Обновление отображаемой стоимости корзины.
                int Length = PriceTxt.Text.Length;
                PriceTxt.Text = ((Customer)CustomersCombobox.SelectedItem).CustomerCart.Amount.ToString() + ",0";
                // Корректировка положения текстового поля при изменении длины отображаемой цены.
                if (Length < PriceTxt.Text.Length)
                {
                    PriceTxt.Location = new Point(PriceTxt.Location.X - (PriceTxt.Text.Length - Length) * 13, PriceTxt.Location.Y);
                }
                else if (Length > PriceTxt.Text.Length)
                {
                    PriceTxt.Location = new Point(PriceTxt.Location.X + (Length - PriceTxt.Text.Length) * 13, PriceTxt.Location.Y);
                }
                // Обновление отображения данных после загрузки корзины.
                RefreshData();
            }
            else
            {
                // Если корзина покупателя пуста, сброс отображаемой стоимости.
                PriceTxt.Location = new Point(PriceTxt.Location.X + (PriceTxt.Text.Length - 4) * 13, PriceTxt.Location.Y);
                PriceTxt.Text = "0,00";
            }
            if ((Customer)CustomersCombobox.SelectedItem != null)
            {
                ((ListBox)DiscountCheckedListBox).DataSource = ((Customer)CustomersCombobox.SelectedItem)?.Discounts;
                ((ListBox)DiscountCheckedListBox).DisplayMember = "Info";
            }
            for (int i = 0; i < DiscountCheckedListBox.Items.Count; i++)
            {
                DiscountCheckedListBox.SetItemChecked(i, true);
            }
            CalculateDiscount();
        }

        private void CartItemListbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //((ListBox)DiscountCheckedListBox).DataSource = 
        }
        private void CalculateDiscount(int changedIndex = -1, CheckState? newState = null)
        {
            double Skidka = 0;
            int TotalLength = TotalNumberTxt.Text.Length;
            int DiscountLength = DiscountAmountNumberTxt.Text.Length;
            List<IDiscount> discount = DiscountCheckedListBox.CheckedItems.Cast<IDiscount>().ToList();
            if (changedIndex >= 0)
            {
                IDiscount changedDiscount = (IDiscount)DiscountCheckedListBox.Items[changedIndex];
                if (newState == CheckState.Checked)
                    discount.Add(changedDiscount);
                else
                    discount.Remove(changedDiscount);
            }
            foreach (IDiscount numberedDiscount in discount)
            {
                Skidka += numberedDiscount.Calculate(CartListbox.Items.Cast<Item>().ToList());
            }
            DiscountAmountNumberTxt.Text = Skidka.ToString();
            TotalNumberTxt.Text = (double.Parse(PriceTxt.Text) - Skidka).ToString();
            if (DiscountLength < DiscountAmountNumberTxt.Text.Length)
            {
                DiscountAmountNumberTxt.Location = new Point(DiscountAmountNumberTxt.Location.X - (DiscountAmountNumberTxt.Text.Length - DiscountLength) * 12, DiscountAmountNumberTxt.Location.Y);
            }
            else if (DiscountLength > DiscountAmountNumberTxt.Text.Length)
            {
                DiscountAmountNumberTxt.Location = new Point(DiscountAmountNumberTxt.Location.X + (DiscountLength - DiscountAmountNumberTxt.Text.Length) * 12, DiscountAmountNumberTxt.Location.Y);
            }
            if (TotalLength < TotalNumberTxt.Text.Length)
            {
                TotalNumberTxt.Location = new Point(TotalNumberTxt.Location.X - (TotalNumberTxt.Text.Length - TotalLength) * 12, TotalNumberTxt.Location.Y);
            }
            else if (TotalLength > TotalNumberTxt.Text.Length)
            {
                TotalNumberTxt.Location = new Point(TotalNumberTxt.Location.X + (TotalLength - TotalNumberTxt.Text.Length) * 12, TotalNumberTxt.Location.Y);
            }
        }

        private void DiscountCheckedListBox_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            CalculateDiscount(e.Index, e.NewValue);
        }
    }
}