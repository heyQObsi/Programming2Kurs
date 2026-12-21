using _2KursProgramming.Services;
using _2KursProgramming.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _2KursProgramming.Model.Enums;

namespace _2KursProgramming.View.Tabs.Controls
{
    public partial class PriorityOrdersTab : UserControl
    {
        /// <summary>
        /// Массив строк с информацией о товарах, загруженный из текстового файла.
        /// </summary>
        private string[] FactoryItem = File.ReadAllLines("C:\\Users\\heyQ\\Desktop\\ItemInfo.txt");
        /// <summary>
        /// Список товаров, добавленных в приоритетный заказ.
        /// </summary>
        private BindingList<Item> PrioretyItems = [];
        /// <summary>
        /// Инициализирует элементы управления, заполняет списки доступными значениями и устанавливает источник данных для списка товаров.
        /// </summary>
        public PriorityOrdersTab()
        {
            InitializeComponent();
            // Добавление доступных временных интервалов для приоритетной доставки.
            PrioretyStatusCombobox.Items.AddRange(new string[]
            {
                "9:00 – 11:00",
                "11:00 – 13:00",
                "13:00 – 15:00",
                "15:00 – 17:00",
                "17:00 – 19:00",
                "19:00 – 21:00"
            });
            // Заполнение списка доступными статусами заказа.
            NotPrioretyStatusCombobox.DataSource = Enum.GetValues(typeof(OrderStatus));
            // Привязка списка товаров к ListBox.
            PrioretyOrderListbox.DataSource = PrioretyItems;
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки добавления товара в приоритетный заказ.
        /// </summary>
        private void PrioretyAddButton_Click(object sender, EventArgs e)
        {
            // Получение случайного набора характеристик товара из фабрики.
            ValueTuple<string, string, double, Category> FactoryTuple = ItemFactory.RandomItem(FactoryItem);
            // Создание товара на основе полученных характеристик.
            Item product = new Item(FactoryTuple.Item1, FactoryTuple.Item2, FactoryTuple.Item3, FactoryTuple.Item4);
            // Добавление товара в список приоритетного заказа.
            PrioretyItems.Add(product);
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки удаления выбранного товара из приоритетного заказа.
        /// </summary>
        private void PrioretyRemoveButton_Click(object sender, EventArgs e)
        {
            // Получение индекса выбранного элемента
            int index = PrioretyOrderListbox.SelectedIndex;
            // Если элемент не выбран, завершение обработчика.
            if (index < 0) return;
            // Удаление выбранного товара из списка.
            PrioretyItems.Remove((Item)PrioretyOrderListbox.SelectedItem);
            // Если список пуст, дальнейшее изменение выбранного элемента не требуется.
            if (PrioretyItems.Count == 0)
                return;
            // Выбор следующего элемента с учётом изменения размера списка.
            PrioretyOrderListbox.SelectedIndex = Math.Min(index, PrioretyItems.Count - 1);
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки очистки списка товаров приоритетного заказа.
        /// </summary>
        private void PrioretyClearButton_Click(object sender, EventArgs e)
        {
            // Создание нового пустого списка товаров.
            PrioretyItems = new BindingList<Item>();
            // Обновление источника данных ListBox.
            PrioretyOrderListbox.DataSource = PrioretyItems;
        }
    }
}
