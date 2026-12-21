using _2KursProgramming.Model;
using _2KursProgramming.Model.Discounts;
using _2KursProgramming.Model.Enums;
using _2KursProgramming.Services;
using _2KursProgramming.View.Tabs.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace _2KursProgramming.View.Tabs
{
    public partial class CustomersTab : UserControl
    {
        /// <summary>
        /// Массив имён покупателей, загружаемый из текстового файла.
        /// </summary>
        private string[] CustomerName = File.ReadAllLines("C:\\Users\\heyQ\\Desktop\\Новая папка (2)\\Name.txt");
        /// <summary>
        /// Массив фамилий покупателей, загружаемый из текстового файла.
        /// </summary>
        private string[] CustomerSurname = File.ReadAllLines("C:\\Users\\heyQ\\Desktop\\Новая папка (2)\\Surname.txt");
        /// <summary>
        /// Массив отчеств покупателей, загружаемый из текстового файла.
        /// </summary>
        private string[] CustomerFathername = File.ReadAllLines("C:\\Users\\heyQ\\Desktop\\Новая папка (2)\\Fathername.txt");
        /// <summary>
        /// Массив адресов покупателей, загружаемый из текстового файла.
        /// </summary>
        private string[] CustomerAddress = File.ReadAllLines("C:\\Users\\heyQ\\Desktop\\Новая папка (2)\\Address.txt");
        /// <summary>
        /// Инициализирует элементы управления, устанавливает источник данных списка покупателей и отображает следующий доступный идентификатор.
        /// </summary>
        public CustomersTab()
        {
            InitializeComponent();
            //CustomersListbox.DataSource = customers;
            CustIdTextbox.Text = IdGenerator.GetCurrentId().ToString();
        }
        /// <summary>
        /// Список покупателей, отображаемый в ListBox.
        /// </summary>
        BindingList<Customer> customers = new BindingList<Customer>();
        /// <summary>
        /// Свойство для получения и обновления списка покупателей.
        /// При изменении значения обновляет источник данных CustomersListbox.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Customer> CustomersUpdater
        {
            get { return customers; }
            set
            {
                customers = value;
                CustomersListbox.DataSource = customers;
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки добавления нового покупателя.
        /// </summary>
        private void AddCustButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Создание объекта адреса на основе данных пользовательского элемента управления.
                Address AddressGenerator = new Address(addressControl1.AddressConstructor.Index, addressControl1.AddressConstructor.Country, addressControl1.AddressConstructor.City, addressControl1.AddressConstructor.Street, addressControl1.AddressConstructor.Building, addressControl1.AddressConstructor.Apartment);
                // Создание покупателя с введённым ФИО и сформированным адресом.
                Customer template_customer = new Customer(FullNameTextbox.Text, AddressGenerator);
                // Установка признака приоритетного покупателя.
                template_customer.IsPriorety = PriorityCheckBox.Checked;
                // Добавление покупателя в общий список.
                customers.Add(template_customer);
                // Обновление отображаемого идентификатора для следующего покупателя.
                CustIdTextbox.Text = IdGenerator.GetCurrentId().ToString();
            }
            catch (ArgumentException Ex)
            {
                MessageBox.Show(Ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки удаления выбранного покупателя.
        /// </summary>
        private void CustRemoveButton_Click(object sender, EventArgs e)
        {
            // Если покупатель выбран, удаление элемента по его индексу.
            if (CustomersListbox.Items.Count != 0 && CustomersListbox.SelectedIndex >= 0)
            {
                customers.RemoveAt(CustomersListbox.SelectedIndex);
            }
            // Если список не пуст, но покупатель не выбран, удаление последнего элемента.
            else if (CustomersListbox.Items.Count != 0 && CustomersListbox.SelectedIndex < 0)
            {
                customers.RemoveAt(CustomersListbox.Items.Count - 1);
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки создания случайного покупателя.
        /// </summary>
        private void RandCustButton_Click(object sender, EventArgs e)
        {
            // Создание адреса для случайно сгенерированного покупателя.
            Address? _address = new Address(2, "Russianaaaaaa", "Tomskaaaa", "Litkinaaaaa", "8aaaa", "832aaaa");
            // Генерация случайных данных покупателя на основе загруженных массивов.
            string[] RandomCustomer = CustomerFactory.CustGenerate(CustomerName, CustomerSurname, CustomerFathername, CustomerAddress);
            // Создание и добавление нового покупателя в список.
            Customer template_customer = new Customer(RandomCustomer[0], _address);
            customers.Add(template_customer);
            // Обновление отображаемого идентификатора для следующего покупателя.
            CustIdTextbox.Text = IdGenerator.GetCurrentId().ToString();
        }
        /// <summary>
        /// Обрабатывает изменение текста в поле ФИО и изменяет цвет фона в зависимости от длины введённой строки.
        /// </summary>
        private void FullNameTextbox_TextChanged(object sender, EventArgs e)
        {
            // Выделение поля красным цветом, если длина ФИО превышает 200 символов.
            if (FullNameTextbox.Text.Length > 200)
            {
                FullNameTextbox.BackColor = Color.Red;
            }
            else
            {
                FullNameTextbox.BackColor = Color.White;
            }
        }
        /// <summary>
        /// Обрабатывает изменение выбранного покупателя и отображает его данные в соответствующих полях.
        /// </summary>
        private void CustomersListbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Получение выбранного покупателя.
            Customer? CustTub = CustomersListbox.SelectedItem as Customer;
            // Заполнение полей ФИО и идентификатора данными выбранного покупателя.
            FullNameTextbox.Text = CustTub?.Fullname;
            CustIdTextbox.Text = CustTub?.Id.ToString();
            // Передача адресных данных в пользовательский элемент управления адресом.
            addressControl1.AddressSetter(CustTub?.Address.Index, CustTub?.Address.Country, CustTub?.Address.City, CustTub?.Address.Street, CustTub?.Address.Building, CustTub?.Address.Apartment);
            DiscountListbox.DataSource = CustTub?.Discounts;
            DiscountListbox.DisplayMember = "Info";
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки редактирования данных выбранного покупателя.
        /// </summary>
        private void CustEditButton_Click(object sender, EventArgs e)
        {
            // Получение выбранного покупателя и его индекса в списке.
            Customer? CustTub = CustomersListbox.SelectedItem as Customer;
            int CustSelectedIndex = CustomersListbox.SelectedIndex;
            try
            {
                if (CustTub != null)
                {
                    // Обновление ФИО покупателя.
                    CustTub.Fullname = FullNameTextbox.Text;
                    // Обновление адресных данных покупателя.
                    CustTub.Address.Index = addressControl1.AddressConstructor.Index;
                    CustTub.Address.Country = addressControl1.AddressConstructor.Country;
                    CustTub.Address.City = addressControl1.AddressConstructor.City;
                    CustTub.Address.Street = addressControl1.AddressConstructor.Street;
                    CustTub.Address.Building = addressControl1.AddressConstructor.Building;
                    CustTub.Address.Apartment = addressControl1.AddressConstructor.Apartment;
                    CustTub.Discounts = DiscountListbox.Items.Cast<IDiscount>().ToList();
                    // Обновление признака приоритетного покупателя.
                    CustTub.IsPriorety = PriorityCheckBox.Checked;
                    // Обновление элемента в списке покупателей.
                    customers[CustSelectedIndex] = CustTub;
                }
            }
            catch (ArgumentException Ex)
            {
                MessageBox.Show(Ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DiscountAddButton_Click(object sender, EventArgs e)
        {
            Customer? CustTub = CustomersListbox.SelectedItem as Customer;
            Form popupForm = new Form();
            popupForm.Text = "Add Discount";
            popupForm.Size = new Size(350, 180);
            AddDiscountControl uc = new AddDiscountControl();
            popupForm.Controls.Add(uc);
            if (popupForm.ShowDialog() == DialogResult.OK)
            {
                Category category = uc.SelectedCategory;
                if (CustTub.Discounts.OfType<PercentDiscount>().Any(d => d.DiscountCategory == category))
                {
                    MessageBox.Show("Скидка для данной категории уже существует!");
                    return;
                }
                else
                {
                    PercentDiscount discount = new PercentDiscount();
                    discount.DiscountCategory = category;
                    CustTub.Discounts.Add(discount);
                    popupForm.Close();
                    DiscountListbox.DataSource = null;
                    DiscountListbox.DataSource = CustTub.Discounts;
                    DiscountListbox.DisplayMember = nameof(IDiscount.Info);
                }
            }
        }

        private void DiscountRemoveButton_Click(object sender, EventArgs e)
        {
            if ((IDiscount)DiscountListbox.SelectedItem is not PointsDiscount)
            {
                Customer? CustTub = CustomersListbox.SelectedItem as Customer;
                CustTub.Discounts.Remove((IDiscount)DiscountListbox.SelectedItem);
                DiscountListbox.DataSource = null;
                DiscountListbox.DataSource = CustTub.Discounts;
                DiscountListbox.DisplayMember = nameof(IDiscount.Info);
            }
        }
    }
}
