using _2KursProgramming.Model;
using _2KursProgramming.Services;
using _2KursProgramming.View;
using _2KursProgramming.View.Tabs;

namespace _2KursProgramming
{
    public partial class MainForm : Form
    {
        /// <summary>
        /// Хранилище данных магазина, содержащее информацию о товарах и клиентах.
        /// </summary>
        public Store _store = new Store();
        /// <summary>
        /// Инициализирует главную форму и передаёт данные магазина соответствующим вкладкам.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            // Передача списка товаров во вкладку управления товарами.
            itemsTab1.ItemsUpdater = _store.Items;
            // Передача списка клиентов во вкладку управления клиентами.
            customersTab1.CustomersUpdater = _store.Cutomers;
            // Передача списков клиентов и товаров во вкладку корзин.
            cartsTab1.CartCustomersUpdater = _store.Cutomers;
            cartsTab1.CartItemUpdater = _store.Items;
            // Передача списка клиентов во вкладку заказов.
            ordersTab1.OrderCustomers = _store.Cutomers;
        }
        /// <summary>
        /// Обрабатывает изменение выбранной вкладки и обновляет данные корзин и заказов.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void MainIcon_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Проверка наличия выбранной вкладки.
            if (MainIcon.SelectedIndex >= 0)
            {
                // Обновление отображаемых данных корзин и заказов.
                cartsTab1.RefreshData();
                ordersTab1.RefreshData();
            }
        }
    }
}
