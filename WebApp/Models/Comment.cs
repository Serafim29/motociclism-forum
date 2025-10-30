using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("comments")]
public class Comment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("content")]
    public string Content { get; set; }

    [Required]
    [Column("user_id")]
    public int UserId { get; set; }
    public User User { get; set; }

    [Column("post_id")]
    public int? PostId { get; set; }
    public Post? Post { get; set; }

    [Column("comment_id")]
    public int? ParentCommentId { get; set; }
    public Comment? ParentComment { get; set; }
}
