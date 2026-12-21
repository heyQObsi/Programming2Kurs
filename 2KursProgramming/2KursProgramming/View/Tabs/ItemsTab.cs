using _2KursProgramming.Model;
using _2KursProgramming.Model.Enums;
using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _2KursProgramming.View.Tabs
{
    public partial class ItemsTab : UserControl
    {
        /// <summary>
        /// Массив строк с информацией о товарах, загружаемый из текстового файла.
        /// </summary>
        private string[] FactoryItem = File.ReadAllLines("C:\\Users\\heyQ\\Desktop\\ItemInfo.txt");
        /// <summary>
        /// Инициализирует элементы управления, устанавливает источник данных списка товаров,
        /// отображает следующий доступный идентификатор и заполняет список категорий.
        /// </summary>
        public ItemsTab()
        {
            InitializeComponent();
            ItemsListbox.DataSource = items;
            IdItemTextbox.Text = IdGenerator.GetCurrentId().ToString();
            CategoryCombobox.DataSource = Enum.GetValues(typeof(Category));
        }
        /// <summary>
        /// Список товаров, отображаемый в ListBox.
        /// </summary>
        BindingList<Item> items = new BindingList<Item>();
        /// <summary>
        /// Свойство для получения и обновления списка товаров.
        /// При изменении значения обновляет источник данных ItemsListbox.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BindingList<Item> ItemsUpdater
        {
            get { return items; }
            set
            {
                items = value;
                ItemsListbox.DataSource = items;
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки добавления нового товара.
        /// </summary>
        private void ItemAddButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Получение выбранной категории товара.
                Category category = new Category();
                if (CategoryCombobox.SelectedItem != null)
                {
                    category = (Category)CategoryCombobox.SelectedItem;
                }
                else
                {
                    category = default(Category);
                }
                // Проверка корректности введённой стоимости и создание товара.
                if (int.TryParse(CostTextbox.Text, out int v))
                {
                    Item product = new Item(NameTextbox.Text, DescriptionTextbox.Text, int.Parse(CostTextbox.Text), category);
                    items.Add(product);
                }
                // Если поле стоимости пустое, установка значения по умолчанию.
                else if (CostTextbox.Text == "")
                {
                    CostTextbox.Text = "0";
                    Item product = new Item(NameTextbox.Text, DescriptionTextbox.Text, int.Parse(CostTextbox.Text), category);
                    items.Add(product);
                }
                else
                {
                    // Генерация исключения при некорректном значении стоимости.
                    throw new ArgumentException($"Cost должен содержать только числа");
                }
                // Обновление отображаемого идентификатора для следующего товара.
                IdItemTextbox.Text = IdGenerator.GetCurrentId().ToString();
            }
            catch (ArgumentException Ex)
            {
                // Отображение сообщения при возникновении ошибки проверки введённых данных.
                MessageBox.Show(Ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки удаления выбранного товара.
        /// </summary>
        private void ItemRemoveButton_Click(object sender, EventArgs e)
        {
            // Если товар выбран, удаление элемента по его индексу.
            if (ItemsListbox.Items.Count != 0 && ItemsListbox.SelectedIndex>=0)
            {
                items.RemoveAt(ItemsListbox.SelectedIndex);
            }
            // Если список не пуст, но товар не выбран, удаление последнего элемента.
            else if (ItemsListbox.Items.Count != 0 && ItemsListbox.SelectedIndex < 0)
            {
                items.RemoveAt(ItemsListbox.Items.Count - 1);
            }
        }
        /// <summary>
        /// Обрабатывает изменение выбранного товара и отображает его данные в соответствующих полях.
        /// </summary>
        private void ItemsListbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Получение выбранного товара.
            Item? ItemTub = ItemsListbox.SelectedItem as Item;
            // Заполнение полей данными выбранного товара.
            IdItemTextbox.Text = ItemTub?.Id.ToString();
            NameTextbox.Text = ItemTub?.Name;
            DescriptionTextbox.Text = ItemTub?.Info;
            CostTextbox.Text = ItemTub?.Cost.ToString();
            CategoryCombobox.Text = ItemTub?.Category.ToString();
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки добавления случайного товара.
        /// </summary>
        private void RandomItemButton_Click(object sender, EventArgs e)
        {
            // Получение случайного набора характеристик товара из фабрики.
            ValueTuple<string, string, double, Category> FactoryTuple = ItemFactory.RandomItem(FactoryItem);
            // Создание товара на основе полученных характеристик и добавление его в список.
            Item product = new Item(FactoryTuple.Item1, FactoryTuple.Item2, FactoryTuple.Item3, FactoryTuple.Item4);
            items.Add(product);
            // Обновление отображаемого идентификатора для следующего товара.
            IdItemTextbox.Text = IdGenerator.GetCurrentId().ToString();
        }
        /// <summary>
        /// Обрабатывает изменение стоимости товара и изменяет цвет поля в зависимости от корректности значения.
        /// </summary>
        private void CostTextbox_TextChanged(object sender, EventArgs e)
        {
            // Проверка, что стоимость является числом в допустимом диапазоне или поле пустое.
            if ((double.TryParse(CostTextbox.Text, out double Cost) && Cost < 100000 && Cost >= 0) || CostTextbox.Text == "")
            {
                CostTextbox.BackColor = Color.White;
            }
            else
            {
                CostTextbox.BackColor = Color.Red;
            }
        }
        /// <summary>
        /// Обрабатывает изменение названия товара и изменяет цвет поля при превышении допустимой длины.
        /// </summary>
        private void NameTextbox_TextChanged(object sender, EventArgs e)
        {
            if (NameTextbox.Text.Length > 200)
            {
                NameTextbox.BackColor = Color.Red;
            }
            else
            {
                NameTextbox.BackColor = Color.White;
            }
        }
        /// <summary>
        /// Обрабатывает изменение описания товара и изменяет цвет поля при превышении допустимой длины.
        /// </summary>
        private void DescriptionTextbox_TextChanged(object sender, EventArgs e)
        {
            if (DescriptionTextbox.Text.Length > 1000)
            {
                DescriptionTextbox.BackColor = Color.Red;
            }
            else
            {
                DescriptionTextbox.BackColor = Color.White;
            }
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки редактирования данных выбранного товара.
        /// </summary>
        private void ItemEditButton_Click(object sender, EventArgs e)
        {
            // Получение выбранного товара и его индекса в списке.
            Item? ItemTub = ItemsListbox.SelectedItem as Item;
            int ItemSelectedIndex = ItemsListbox.SelectedIndex;
            try
            {
                if (double.TryParse(CostTextbox.Text, out double v) && (ItemTub != null))
                {
                    // Обновление основных характеристик товара.
                    ItemTub.Name = NameTextbox.Text;
                    ItemTub.Info = DescriptionTextbox.Text;
                    ItemTub.Cost = v;
                    // Обновление категории товара.
                    if (CategoryCombobox.SelectedItem != null)
                    {
                        ItemTub.Category = (Category)CategoryCombobox.SelectedItem;
                    }
                    else
                    {
                        ItemTub.Category = default(Category);
                    }
                    // Обновление элемента в списке товаров.
                    items[ItemSelectedIndex] = ItemTub;
                }
            }
            catch (ArgumentException Ex)
            {
                // Отображение сообщения при возникновении ошибки проверки введённых данных.
                MessageBox.Show(Ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
