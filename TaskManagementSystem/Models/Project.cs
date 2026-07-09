using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        public string CreatedByUserId {  get; set; }

        public ApplicationUser CreatedByUser { get; set; }

        public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}
