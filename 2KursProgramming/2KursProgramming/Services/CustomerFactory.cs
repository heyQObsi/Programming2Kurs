using System;
using System.Collections.Generic;
using System.Text;

namespace _2KursProgramming.Services
{
    internal class CustomerFactory
    {
        /// <summary>
        /// Генерирует случайное полное имя и адрес покупателя на основе переданных массивов данных
        /// </summary>
        /// <param name="Name">Массив имён</param>
        /// <param name="Surname">Массив фамилий</param>
        /// <param name="Fathername">Массив отчеств</param>
        /// <param name="Address">Массив адресов</param>
        /// <returns>Массив строк, содержащий полное имя и адрес случайного покупателя</returns>
        public static string[] CustGenerate(string[] Name, string[] Surname, string[] Fathername, string[] Address)
        {
            // Создаём генератор случайных чисел
            Random rand = new Random();
            // Выбираем случайное имя, фамилию и отчество из соответствующих массивов
            string RandName = Name[rand.Next(Name.Length)];
            string RandSurname = Surname[rand.Next(Surname.Length)];
            string RandFathername = Fathername[rand.Next(Fathername.Length)];
            // Объединяем полученные данные в полное имя
            string RandFullname = $"{RandName} {RandSurname} {RandFathername}";
            // Выбираем случайный адрес из переданного массива
            string RandAddress = Address[rand.Next(Address.Length)];
            // Возвращаем полное имя и адрес покупателя
            return [RandFullname, RandAddress];
        }
    }
}
