using System.ComponentModel.DataAnnotations;
using TaskApp.Validations;

namespace TaskApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Task title is required.")]
        public string Title { get; set; } = "";

        public string AssigneeName { get; set; }= "";

        [Required(ErrorMessage = "Priority is required.")]
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High.")]
        public string Priority { get; set; } = "Low"; // Low, Medium, High

        public string Status { get; set; } = "To Do"; // To Do, In Progress, Done

        [Required(ErrorMessage = "Due date is required.")]
        [FutureDate(ErrorMessage = "Due date cannot be in the past.")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }
    }
}