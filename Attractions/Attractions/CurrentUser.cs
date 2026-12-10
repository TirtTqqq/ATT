using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Attractions
{
    internal class CurrentUser
    {
        public static int Id { get; set; }       // Сюда сохраняется ID пользователя из БД
        public static string Login { get; set; }
    }
}
