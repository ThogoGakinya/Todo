using Microsoft.EntityFrameworkCore;
using Todo.Infrastructure.Persistence.Entities;

namespace Todo.Infrastructure;

public class TodoDBContext : DbContext
{
    public TodoDBContext(DbContextOptions<TodoDBContext> options) : base(options)
    {
        
    }

    DbSet<TodoList> TodoLists {get; set;}
    DbSet<TodoItem> TodoItems {get; set;}
    DbSet<User> Users {get; set;}
    DbSet<Comment> Comments {get; set;}
    DbSet<TodoItemTag> TodoItemTags {get; set;}
    DbSet<Tag> Tags {get; set;}
    DbSet<RefreshToken> RefreshTokens {get; set;}
    DbSet<ActivityLog> ActivityLogs {get; set;}
}
