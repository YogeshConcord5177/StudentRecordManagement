using StudentRecordManagement.Helpers;
using System;

namespace StudentRecordManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            MenuHelper menu = new MenuHelper();
            menu.showMenu();
        }
    }
}