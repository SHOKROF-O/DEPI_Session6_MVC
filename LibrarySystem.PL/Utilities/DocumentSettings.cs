namespace LibrarySystem.PL.Utilities
{
    public static class DocumentSettings
    {
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageSize = 2 * 1024 * 1024; // 2 MB

        public static bool IsValidImage(IFormFile file)
            => file.Length > 0
               && file.Length <= MaxImageSize
               && AllowedImageExtensions.Contains(Path.GetExtension(file.FileName).ToLower());

        public static string UploadFile(IFormFile file, string folderName)
        {
            // 1. Folder path => wwwroot/Files/Images
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName);
            Directory.CreateDirectory(folderPath);

            // 2. Unique file name so 2 files with the same name don't replace each other
            string fileName = $"{Guid.NewGuid()}-{Path.GetFileName(file.FileName)}";

            // 3. Full file path
            string filePath = Path.Combine(folderPath, fileName);

            // 4. Save the file
            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            // 5. We save only the name in the database
            return fileName;
        }

        public static void DeleteFile(string fileName, string folderName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName, fileName);

            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}
