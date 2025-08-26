using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ToDoList.Models;

namespace ToDoList.Views
{
    /// <summary>
    /// Interaction logic for ToDoWindow.xaml
    /// </summary>
    public partial class ToDoWindow : Window
    {
        public List<TaskToDo> TasksList { get; set; } = new List<TaskToDo>
        {
            new TaskToDo {Title = "Task 1", Description = "sssssssssss", IsCompleted = false},
            new TaskToDo {Title = "Task 2", Description = "sssssssssss", IsCompleted = true},
            new TaskToDo {Title = "Task 3", Description = "sssssssssss", IsCompleted = false},
            new TaskToDo {Title = "Task 4", Description = "sssssssssss", IsCompleted = true},
        };

        public ToDoWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string title = titleBox.Text;
            string desc = discBox.Text;

            TasksList.Add(new TaskToDo
            {
                Title = title,
                Description = desc
            });

            titleBox.Clear();
            discBox.Clear();

            tasksListBox.ItemsSource = null;
            tasksListBox.ItemsSource = TasksList;

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            tasksListBox.ItemsSource = TasksList.OrderBy(t => t.IsCompleted);
        }

        private void StackPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                var stack = sender as StackPanel;
                if (stack != null)
                {
                    var taskToDo = stack.DataContext as TaskToDo;

                    if (taskToDo != null)
                        TasksList.Remove(taskToDo);

                    tasksListBox.ItemsSource = null;
                    tasksListBox.ItemsSource = TasksList;
                }

            }

        }

        private void completeBox_Checked(object sender, RoutedEventArgs e)
        {

            var checkBox = sender as CheckBox;
            if (checkBox != null)
            {
                var todo = checkBox.Tag as TaskToDo;
                if (todo != null)
                {
                    TasksList.Remove(todo);
                    todo.IsCompleted = true;
                    TasksList.Add(todo);

                    tasksListBox.ItemsSource = null;
                    tasksListBox.ItemsSource = TasksList;
                }
            }


        }
    }
}
