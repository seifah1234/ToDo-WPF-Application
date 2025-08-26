using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Models
{
    public class TaskToDo
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }

        public bool IsCompleted { get; set; }

        public int UserId { get; set; }

        public bool IsNotCompleted => !IsCompleted;

    }
}
