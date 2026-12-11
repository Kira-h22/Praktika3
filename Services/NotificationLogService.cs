using System.Text.Json;
using NotifyWebApp.Models;

namespace NotifyWebApp.Services
{
    public class NotificationLogService
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public NotificationLogService(IWebHostEnvironment environment)
        {
            var folder = Path.Combine(environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(folder);

            _filePath = Path.Combine(folder, "notification-log.json");
        }

        public async Task AddAsync(NotificationLog entry)
        {
            await _lock.WaitAsync();

            try
            {
                List<NotificationLog> logs = new();

                if (File.Exists(_filePath))
                {
                    var json = await File.ReadAllTextAsync(_filePath);
                    logs = JsonSerializer.Deserialize<List<NotificationLog>>(json) ?? new();
                }

                logs.Add(entry);

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                var updatedJson = JsonSerializer.Serialize(logs, options);
                await File.WriteAllTextAsync(_filePath, updatedJson);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<List<NotificationLog>> GetAllAsync()
        {
            await _lock.WaitAsync();

            try
            {
                if (!File.Exists(_filePath))
                    return new List<NotificationLog>();

                var json = await File.ReadAllTextAsync(_filePath);

                return JsonSerializer.Deserialize<List<NotificationLog>>(json) ?? new();
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}