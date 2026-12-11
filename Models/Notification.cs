
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace NotifyWebApp.Models
{
    public class Notification
    {
        [Required(ErrorMessage = "Укажите адрес получателя")]
        [EmailAddress(ErrorMessage = "Введите корректный адрес электронной почты")]
        public string RecipientEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите тему письма")]
        [StringLength(200, ErrorMessage = "Тема не должна превышать 200 символов")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите текст сообщения")]
        public string Message { get; set; } = string.Empty;

        public List<IFormFile>? Attachments { get; set; } = new();
    }
}
