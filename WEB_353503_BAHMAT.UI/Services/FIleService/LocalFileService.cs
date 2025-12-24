using System.Security.Cryptography;

namespace WEB_353503_BAHMAT.UI.Services.FIleService
{
    public class LocalFileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;

        public LocalFileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return "Images/default-profile-picture.png";
            }

            // сгенерировать имя файла
            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";

            // получить путь к сохраняемому файлу
            var imagesPath = Path.Combine(_environment.WebRootPath, "Images");
            if (!Directory.Exists(imagesPath))
            {
                Directory.CreateDirectory(imagesPath);
            }

            var filePath = Path.Combine(imagesPath, fileName);

            // скопировать файл в поток
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine("Images", fileName);
        }

        public async Task DeleteFileAsync(string fileName)
        {
            // Метод не используется в LocalFileService, но требуется для реализации интерфейса
            await Task.CompletedTask;
        }
    }
}

