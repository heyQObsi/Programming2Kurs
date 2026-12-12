using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace _2KursProgramming.Model
{
    public class Address
    {
        /// <summary>
        /// Почтовый индекс адреса.
        /// </summary>
        private double? _index;
        /// <summary>
        /// Название страны.
        /// </summary>
        private string _country;
        /// <summary>
        /// Название города.
        /// </summary>
        private string? _city;
        /// <summary>
        /// Название улицы.
        /// </summary>
        private string? _street;
        /// <summary>
        /// Номер здания.
        /// </summary>
        private string? _building;
        /// <summary>
        /// Номер квартиры.
        /// </summary>
        private string? _apartment;
        /// <summary>
        /// Предоставляет доступ к почтовому индексу.
        /// Проверяет, что значение находится в диапазоне от 0 до 999999.
        /// </summary>
        public double? Index
        {
            get { return _index; }
            set
            {
                // Проверка допустимого диапазона почтового индекса.
                if (value<0 || value > 999999)
                {
                    throw new ArgumentException("Index должен быть в диапозоне от 0 до 999.999");
                }
                else { _index= value; }
            }
        }
        /// <summary>
        /// Предоставляет доступ к названию страны.
        /// Проверяет длину строки перед сохранением значения.
        /// </summary>
        public string Country
        {
            get { return _country; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, "Country");
                _country = value;
            }
        }
        /// <summary>
        /// Предоставляет доступ к названию города.
        /// Проверяет, что длина строки не превышает 50 символов.
        /// </summary>
        public string? City
        {
            get { return _city; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, "City");
                _city = value;
            }
        }
        /// <summary>
        /// Предоставляет доступ к названию улицы.
        /// Проверяет, что длина строки не превышает 100 символов.
        /// </summary>
        public string? Street
        {
            get { return _street; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 100, "Street");
                _street = value;
            }
        }
        /// <summary>
        /// Предоставляет доступ к номеру здания.
        /// Проверяет, что длина строки не превышает 10 символов.
        /// </summary>
        public string? Building
        {
            get { return _building; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, "Building");
                _building = value;
            }
        }
        /// <summary>
        /// Предоставляет доступ к номеру квартиры.
        /// Проверяет, что длина строки не превышает 10 символов.
        /// </summary>
        public string? Apartment
        {
            get { return _apartment; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, "Apartament");
                _apartment = value;
            }
        }
        /// <summary>
        /// Создаёт пустой объект адреса.
        /// </summary>
        public Address() { }
        /// <summary>
        /// Создаёт объект адреса и инициализирует его указанными данными.
        /// </summary>
        /// <param name="index">Почтовый индекс.</param>
        /// <param name="country">Название страны.</param>
        /// <param name="city">Название города.</param>
        /// <param name="street">Название улицы.</param>
        /// <param name="building">Номер здания.</param>
        /// <param name="apartment">Номер квартиры.</param>
        public Address(double? index, string? country, string? city, string? street, string? building, string? apartment)
        {
            // Инициализация полей адреса переданными значениями.   
            _index = index;
            Country = country;
            City = city;
            Street = street;
            Building = building;
            Apartment = apartment;
        }
        /// <summary>
        /// Возвращает строковое представление адреса с указанием страны, города, улицы, дома и квартиры.
        /// </summary>
        /// <returns>Строка с полной информацией об адресе.</returns>
        public override string ToString()
        {
            return $"Страна: {Country}, Город: {City}, Улица: {Street}, Дом: {Building}, Квартира: {Apartment}";
        }
    }
}
