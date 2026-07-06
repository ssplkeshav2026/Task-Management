namespace TaskManagementSystem.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }
        public string Title {  get; set; }

        public string Description { get; set; }

        public int ProjectId {  get; set; }

        public Project Project { get; set; }
        public DateTime DueDate { get; set; }

        public string AssignedToUserId {  get; set; }

        public ApplicationUser AssignedToUser { get; set; }

        public TaskProgressStatus Status { get; set; } = TaskProgressStatus.ToDo;

    }
}
