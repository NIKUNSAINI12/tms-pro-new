
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;
using TMSWebAPI.Models;

public class FileService
{
    private readonly AppSettings _appSettings;

    public FileService(IOptions<AppSettings> appSettings)
    {
        _appSettings = appSettings.Value;
    }

    public async Task<string> SaveFileAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("File cannot be null or empty.");

        // Generate a unique filename
        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

        // Combine the uploads folder path with the user's folder
        var folderPath = Path.Combine(_appSettings.UploadsFolderPath);


        // Ensure the user folder exists
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }


        var filePath = Path.Combine(folderPath, uniqueFileName);

        // Save the file to the specified path
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Return the relative path to the saved file
        //return Path.Combine(userFolder, uniqueFileName); // Adjust the return path as needed

        return $"{uniqueFileName}";
    }

    // Helper method to check if a file is an image
    public bool IsImageFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return false;

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

        return allowedExtensions.Contains(fileExtension) && file.ContentType.StartsWith("image/");


    }


    // Helper method to check if a file is an image
    public bool IsPdfORImageFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return false;

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

        // Check extension
        if (!allowedExtensions.Contains(fileExtension))
            return false;

        // Validate MIME types
        var isImage = file.ContentType.StartsWith("image/");
        var isPdf = file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase);

        return isImage || isPdf;
    }





}
