namespace Todo.Infrastructure.Persistence.Entities
{
    public class TodoItem : BaseAuditableEntity
    {
        public Guid TodoListId { get; set; }
        public TodoList TodoList { get; set; } = null!; // Navigation Properties

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int Priority { get; set; }
        public int Status { get; set; }

        public DateTime? DueDate { get; set; }
        public DateTime? ReminderDate { get; set; }
        public DateTime? CompletedAt { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<TodoItemTag> TodoItemTags { get; set; } = new List<TodoItemTag>(); // Navigation Properties
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
