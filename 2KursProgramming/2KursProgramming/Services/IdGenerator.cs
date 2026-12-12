using System;
using System.Collections.Generic;
using System.Text;

namespace _2KursProgramming.Services
{
    internal class IdGenerator
    {
        /// <summary>
        /// Счётчик идентификаторов товаров
        /// </summary>
        private static int ItemId = 0;
        /// <summary>
        /// Счётчик идентификаторов клиентов
        /// </summary>
        private static int CustId = 0;
        /// <summary>
        /// Счётчик идентификаторов заказов
        /// </summary>
        private static int OrderId = 0;
        /// <summary>
        /// Возвращает следующий уникальный идентификатор товара и увеличивает счётчик
        /// </summary>
        /// <returns>Сгенерированный идентификатор товара</returns>
        public static int ItemGetNextId()
        {
            return ItemId++;
        }
        /// <summary>
        /// Возвращает текущее значение счётчика идентификаторов товаров
        /// </summary>
        /// <returns>Текущее значение счётчика товаров</returns>
        public static int ItemGetCurrentId()
        {
            return ItemId;
        }
        /// <summary>
        /// Возвращает следующий уникальный идентификатор клиента и увеличивает счётчик
        /// </summary>
        /// <returns>Сгенерированный идентификатор клиента</returns>
        public static int CustGetNextId()
        {
            return CustId++;
        }
        /// <summary>
        /// Возвращает текущее значение счётчика идентификаторов клиентов
        /// </summary>
        /// <returns>Текущее значение счётчика клиентов</returns>
        public static int CustGetCurrentId()
        {
            return CustId;
        }
        /// <summary>
        /// Возвращает следующий уникальный идентификатор заказа и увеличивает счётчик
        /// </summary>
        /// <returns>Сгенерированный идентификатор заказа</returns>
        public static int OrderGetNextId()
        {
            return OrderId++;
        }
        /// <summary>
        /// Возвращает текущее значение счётчика идентификаторов заказов
        /// </summary>
        /// <returns>Текущее значение счётчика заказов</returns>
        public static int OrderGetCurrentId()
        {
            return OrderId;
        }
    }
}
