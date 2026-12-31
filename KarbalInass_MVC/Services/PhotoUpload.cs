namespace KarbalInass_MVC.Services;

public class PhotoUpload(IWebHostEnvironment environment)
{
    public async Task<string?> SaveAsync(IFormFile file)
    {
        if (file.Length is < 12 or > 5242880) return null;
        string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        using var stream = file.OpenReadStream();
        var header = new byte[8];
        await stream.ReadExactlyAsync(header);
        bool valid = extension switch
        {
            ".jpg" or ".jpeg" => file.ContentType == "image/jpeg"
                && header[0] == 255 && header[1] == 216 && header[2] == 255,
            ".png" => file.ContentType == "image/png"
                && header.SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            _ => false
        };
        if (!valid) return null;

        var folder = Directory.CreateDirectory(Path.Combine(environment.WebRootPath, "uploads"));
        var name = Guid.NewGuid().ToString("N") + extension;
        await using var output = File.Create(Path.Combine(folder.FullName, name));
        await file.CopyToAsync(output);
        return "/uploads/" + name;
    }
}
