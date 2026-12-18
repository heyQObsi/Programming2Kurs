using System;
using System.Collections.Generic;
using System.Text;

namespace _2KursProgramming.Services
{

    internal static class IdGenerator
    {
        private static int _currentId = 0;

        // Возвращает следующий ID и увеличивает счётчик.
        public static int GetNextId()
        {
            _currentId++;
            return _currentId;
        }

        // Возвращает ID, который будет присвоен следующему объекту.
        // Используется, например, для отображения ID в интерфейсе.
        public static int GetCurrentId()
        {
            return _currentId + 1;
        }
    }

}
