using System.Configuration;
using System.Data;
using System.Windows;
using ToDoList.Models;

namespace ToDoList
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static List<User> Users { get; set; } = [
            new User {Name ="Safwa", Password = "123"},
            new User {Name ="Mo", Password = "1234"},
            new User {Name ="Seif", Password = "1233"},
            new User {Name ="Safwa 2", Password = "1123"},

            ];


    }

}
