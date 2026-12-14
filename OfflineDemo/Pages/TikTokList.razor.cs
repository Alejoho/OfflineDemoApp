using Microsoft.AspNetCore.Components;
using OfflineDemo.Models;
using System.Net.Http.Json;

namespace OfflineDemo.Pages;

public partial class TikTokList
{
    [Inject]
    private HttpClient HttpClient { get; set; }
    [Inject]
    private ApiRoutes ApiRoutes { get; set; }

    private List<ShortsModel>? shorts;
    private string? resultMessage;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            string url = ApiRoutes.Shorts;
            shorts = await HttpClient.GetFromJsonAsync<List<ShortsModel>>(url);
        }
        catch (Exception ex)
        {
            // TODO: Log the error
            resultMessage = "Error fetching shorts";
        }
    }
}