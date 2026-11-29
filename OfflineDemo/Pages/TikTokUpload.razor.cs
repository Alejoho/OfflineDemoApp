using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using OfflineDemo.Models;

namespace OfflineDemo.Pages;

public partial class TikTokUpload
{
    [Inject]
    private HttpClient Http { get; set; }
    [Inject]
    private IConfiguration Config { get; set; }
    [Inject]
    private NavigationManager Nav { get; set; }
    [Inject]
    private ApiRoutes ApiRoutes { get; set; }

    private UploadModel uploadModel = new();
    private IBrowserFile? mp4File;
    private IBrowserFile? imageFile;
    private bool isSubmitting = false;
    private string? resultMessage;

    private void HandleMp4FileChange(InputFileChangeEventArgs e)
    {
        mp4File = e.File;
    }

    private void HandleImageFileChange(InputFileChangeEventArgs e)
    {
        imageFile = e.File;
    }

    private async Task HandleHashtagInput(ChangeEventArgs e)
    {
        var input = e.Value?.ToString() ?? "";
        if (input.EndsWith(" "))
        {
            // Add a hashtag before the space
            uploadModel.Hashtags = input.TrimEnd() + " #";
            // Optionally, reset cursor position
            await InvokeAsync(StateHasChanged);
        }
    }

    private async Task HandleValidSubmit()
    {
        resultMessage = "";

        if (mp4File == null && imageFile == null)
        {
            resultMessage = "Both MP4 and Image files are required.";
            return;
        }
        else if (mp4File == null)
        {
            resultMessage = "MP4 file is required.";
            return;
        }
        else if (imageFile == null)
        {
            resultMessage = "Image file is required.";
            return;
        }

        isSubmitting = true;

        try
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(uploadModel.Title ?? string.Empty), "Title");
            content.Add(new StringContent(uploadModel.Description ?? string.Empty), "Description");
            content.Add(new StringContent(uploadModel.Hashtags ?? string.Empty), "Hashtags");

            // Add files
            AddBrowserFileToFormDataContent(content, mp4File, "Mp4File", 800 * 1024 * 1024);
            AddBrowserFileToFormDataContent(content, imageFile, "ImageFile", 10 * 1024 * 1024);

            // Call the API
            string url = ApiRoutes.Upload;
            var response = await Http.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                resultMessage = "Files uploaded successfully!";
                Nav.NavigateTo("/shorts");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                resultMessage = $"Error: {response.StatusCode} - {error}";
            }
        }
        catch (Exception ex)
        {
            // TODO: Log the error
            resultMessage = $"An error occurred while uploading the files";
        }
        finally
        {
            isSubmitting = false;
        }
    }

    private void AddBrowserFileToFormDataContent(MultipartFormDataContent formDataContent, IBrowserFile file, string contentName, long size)
    {
        var stream = file.OpenReadStream(size);
        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
        formDataContent.Add(fileContent, contentName, file.Name);
    }
}