using TaskManagementSystem.Models;

namespace TaskManagementSystem.ViewModels
{
    public class TaskStatusUpdateViewModel
    {
        public int TaskId { get; set; }

        public TaskProgressStatus Status { get; set; }
    }
}
