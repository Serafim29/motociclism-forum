using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.ViewModels
{
    public class HomeViewModel
    {
        public PostViewModel Post { get; set; }
        public CommentViewModel Comment { get; set; }
    }
}