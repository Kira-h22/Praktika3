namespace NotifyWebApp.Models
{
    public class NotificationLog
    {
        public DateTime DateTime { get; set; }
        public string Channel { get; set; } = "Email";
        public string Recipient { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
    }
}