using Azure.Storage.Blobs;
using OfflineDemoApi.Data;
using OfflineDemoApi.Models;

namespace OfflineDemoApi.Endpoints;

public static class ShortEndpoints
{
    public static void AddShortEndpoints(this WebApplication app)
    {
        app.MapGet("/api/shorts", LoadAllShorts);

        app.MapPost("/api/upload", UploadShort);
    }

    private static async Task<List<ShortsModel>> LoadAllShorts(ISqlDataAccess sql)
        => await sql.LoadData<ShortsModel, dynamic>("spShorts_GetAll", new { }, "sql");

    private static async Task<IResult> UploadShort(
        HttpRequest request,
        BlobContainerClient containerClient,
        ISqlDataAccess sql)
    {
        if (!request.HasFormContentType || request.Form.Files.Count == 0)
        {
            return Results.BadRequest("Invalid form submission. Files are required.");
        }

        var form = await request.ReadFormAsync();

        // Extract form data
        var title = form["Title"].ToString();
        var description = form["Description"].ToString();
        var hashtags = form["Hashtags"].ToString();
        var videoFile = form.Files["VideoFile"];
        var imageFile = form.Files["ImageFile"];

        if (videoFile == null || imageFile == null)
        {
            return Results.BadRequest("Both video and image files are required.");
        }

        // Validate file size
        const long maxFileSize = Global.MaxFileSixe;
        if (videoFile.Length > maxFileSize)
        {
            return Results.BadRequest("Video file exceeds the 800MB limit.");
        }

        var createNewParameters = new { title, description, hashtags };
        int id = await sql.SaveDataScalar<int, dynamic>("spShorts_CreateNew", createNewParameters, "sql");

        // Rename files
        // TODO - Fix these extension lookups, create a better way to detect the extension.
        string? videoFileName = $"{id}.{imageFile.FileName.Split('.')[1]}";

        string? imageFileName = $"{id}.{imageFile.FileName.Split('.')[1]}";

        // Upload video file
        var videoBlobClient = containerClient.GetBlobClient($"shorts/{videoFileName}");
        await using (var videoStream = videoFile.OpenReadStream())
        {
            await videoBlobClient.UploadAsync(videoStream, true);
        }

        // Upload Image file
        var imageBlobClient = containerClient.GetBlobClient($"images/{imageFileName}");
        await using (var imageStream = imageFile.OpenReadStream())
        {
            await imageBlobClient.UploadAsync(imageStream, true);
        }

        // Update SQL with the uploaded files
        string? videoFileUrl = videoBlobClient.Uri.ToString();
        string? imageFileUrl = imageBlobClient.Uri.ToString();

        var addUploadedFilesParameters = new { id, videoFileUrl, imageFileUrl };

        await sql.SaveData("spShorts_AddUploadedFiles", addUploadedFilesParameters, "sql");

        return Results.Ok(new { Message = "Files uploaded to Azure Blob Storage successfully." });
    }
}
