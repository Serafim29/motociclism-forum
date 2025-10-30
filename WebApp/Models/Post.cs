using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("posts")]
public class Post
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("title")]
    public string Title { get; set; }

    [Column("content")]
    public string Content { get; set; }

    [Required]
    [Column("category_id")]
    public int CategoryId { get; set; }
    public Category Category { get; set; }

    [Required]
    [Column("user_id")]
    public int UserId { get; set; }
    public User User { get; set; }

    public List<Comment> Comments { get; set; } = new List<Comment>();
}