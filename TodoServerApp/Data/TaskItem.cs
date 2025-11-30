using System.ComponentModel.DataAnnotations;

public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "The Title field is required.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "The Description field is required.")]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
    public DateTime? FinishDate { get; set; }
}




