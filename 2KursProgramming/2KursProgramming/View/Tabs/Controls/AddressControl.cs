using _2KursProgramming.Model;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _2KursProgramming.View.Tabs.Controls
{
    public partial class AddressControl : UserControl
    {
        /// <summary>
        /// Хранит состояние запрета редактирования полей адреса.
        /// </summary>
        private bool _readonly;
        /// <summary>
        /// Возвращает или задаёт режим только для чтения.
        /// При включении режима запрещает редактирование всех полей адреса.
        /// </summary>
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ReadOnly
        {
            get => _readonly;
            set
            {
                _readonly = value;
                // Применение установленного режима ко всем текстовым полям адреса.
                PostIndexTextbox.ReadOnly = value;
                CountryTextbox.ReadOnly = value;
                CityTextbox.ReadOnly = value;
                StreetTextbox.ReadOnly = value;
                BuildingTextbox.ReadOnly = value;
                ApartmentTextbox.ReadOnly = value;
            }
        }
        /// <summary>
        /// Внутренний объект адреса, используемый для хранения введённых данных.
        /// </summary>
        private Address? _address = new Address();
        /// <summary>
        /// Предоставляет доступ к объекту адреса, сформированному на основе содержимого полей управления.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Address? ControlAddress1
        {
            set { _address = value; }
            get
            {
                // Проверка возможности преобразования почтового индекса в число.
                if (double.TryParse(PostIndexTextbox.Text, out double K))
                {
                    // Создание объекта адреса на основе значений всех текстовых полей.
                    _address = new Address(K, CountryTextbox.Text, CityTextbox.Text, StreetTextbox.Text, BuildingTextbox.Text, ApartmentTextbox.Text);
                }
                return _address;
            }
        }
        /// <summary>
        /// Инициализирует элемент управления и заполняет текстовые поля начальными данными адреса.
        /// </summary>
        public AddressControl()
        {
            InitializeComponent();
            // Заполнение полей значениями из текущего объекта адреса.
            CityTextbox.Text = ControlAddress1?.City;
            CountryTextbox.Text = ControlAddress1?.Country;
            StreetTextbox.Text = ControlAddress1?.Street;
            BuildingTextbox.Text = ControlAddress1?.Building;
            ApartmentTextbox.Text = ControlAddress1?.Apartment;
        }
        /// <summary>
        /// Обрабатывает изменение почтового индекса и проверяет его допустимость.
        /// Подсвечивает поле в зависимости от результата проверки.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void PostIndexTextbox_TextChanged(object sender, EventArgs e)
        {
            // Проверка числового значения и допустимого диапазона почтового индекса.
            if (PostIndexTextbox.Text == "" || (double.TryParse(PostIndexTextbox.Text, out double index) && index >= 0 && index <= 999999))
            {
                PostIndexTextbox.BackColor = Color.White;
            }
            else
            {
                PostIndexTextbox.BackColor = Color.Red;
            }
        }
        /// <summary>
        /// Обрабатывает изменение названия страны и проверяет длину введённого значения.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void CountryTextbox_TextChanged(object sender, EventArgs e)
        {
            // Подсветка поля, если название страны превышает 50 символов.
            if (CountryTextbox.Text.Length > 50)
            {
                CountryTextbox.BackColor = Color.Red;
            }
            else
            {
                CountryTextbox.BackColor = Color.White;
            }
        }
        /// <summary>
        /// Обрабатывает изменение названия города и проверяет длину введённого значения.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void CityTextbox_TextChanged(object sender, EventArgs e)
        {
            // Подсветка поля, если название города превышает 50 символов.
            if (CityTextbox.Text.Length > 50)
            {
                CityTextbox.BackColor = Color.Red;
            }
            else
            {
                CityTextbox.BackColor = Color.White;
            }
        }
        /// <summary>
        /// Обрабатывает изменение названия улицы и проверяет длину введённого значения.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void StreetTextbox_TextChanged(object sender, EventArgs e)
        {
            // Подсветка поля, если название улицы превышает 100 символов.
            if (StreetTextbox.Text.Length > 100)
            {
                StreetTextbox.BackColor = Color.Red;
            }
            else
            {
                StreetTextbox.BackColor = Color.White;
            }
        }
        /// <summary>
        /// Обрабатывает изменение номера здания и проверяет длину введённого значения.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void BuildingTextbox_TextChanged(object sender, EventArgs e)
        {
            ErrorProvider errorProvider1 = new ErrorProvider();
            // Подсветка поля, если номер здания превышает 10 символов.
            if (BuildingTextbox.Text.Length > 10)
            {
                BuildingTextbox.BackColor = Color.Red;
            }
            else
            {
                BuildingTextbox.BackColor = Color.White;
            }
        }
        /// <summary>
        /// Обрабатывает изменение номера квартиры и проверяет длину введённого значения.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void ApartmentTextbox_TextChanged(object sender, EventArgs e)
        {
            // Подсветка поля, если номер квартиры превышает 10 символов.
            if (ApartmentTextbox.Text.Length > 10)
            {
                ApartmentTextbox.BackColor = Color.Red;
            }
            else
            {
                ApartmentTextbox.BackColor = Color.White;
            }
        }
        /// <summary>
        /// Временный объект адреса, используемый для формирования адреса из введённых данных.
        /// </summary>
        private Address TestAddress = new Address(1, "Test", "Test", "Test", "Test", "Test");
        /// <summary>
        /// Возвращает объект адреса, заполненный значениями из текстовых полей управления.
        /// При получении свойства выполняется проверка почтового индекса.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Address AddressConstructor
        {
            get
            {
                // Проверка и преобразование почтового индекса.
                if (double.TryParse(PostIndexTextbox.Text, out double v))
                {
                    TestAddress.Index = v;
                }
                else if (PostIndexTextbox.Text == "")
                {
                    // Если индекс не указан, устанавливается значение 0.
                    TestAddress.Index = 0;
                }
                else
                {
                    // Генерация исключения при вводе некорректного индекса.
                    throw new ArgumentException($"Post Index должен содержать только числа");
                }
                // Заполнение объекта адреса значениями из соответствующих полей.
                TestAddress.Country = CountryTextbox.Text;
                TestAddress.City = CityTextbox.Text;
                TestAddress.Street = StreetTextbox.Text;
                TestAddress.Building = BuildingTextbox.Text;
                TestAddress.Apartment = ApartmentTextbox.Text;
                return TestAddress;
            }
            set
            {

            }
        }
        /// <summary>
        /// Заполняет текстовые поля элемента управления переданными данными адреса.
        /// </summary>
        /// <param name="postindex">Почтовый индекс.</param>
        /// <param name="country">Название страны.</param>
        /// <param name="city">Название города.</param>
        /// <param name="street">Название улицы.</param>
        /// <param name="building">Номер здания.</param>
        /// <param name="apartment">Номер квартиры.</param>
        public void AddressSetter(double? postindex, string? country, string? city, string? street, string? building, string? apartment)
        {
            PostIndexTextbox.Text = postindex.ToString();
            CountryTextbox.Text = country;
            CityTextbox.Text = city;
            StreetTextbox.Text = street;
            BuildingTextbox.Text= building;
            ApartmentTextbox.Text = apartment;
        }
    }
}
