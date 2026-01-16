using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using TodoWebApp.Models;

namespace TodoWebApp.Services;

public class TodoService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor) : ITodoService
{
    private async Task AddAccessTokenAsync()
    {
        var accessToken = await httpContextAccessor.HttpContext!.GetTokenAsync("access_token");
        if (string.IsNullOrEmpty(accessToken))
        {
            throw new InvalidOperationException("Access token missing. Log out and log in again after setting Auth0:Audience.");
        }

        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }

    public async Task<IReadOnlyList<TodoItem>?> GetAsync()
    {
        await AddAccessTokenAsync();
        return await httpClient.GetFromJsonAsync<IReadOnlyList<TodoItem>>(AppConstants.TodoApi);
    }

    public async Task<TodoItem?> GetByIdAsync(int id)
    {
        await AddAccessTokenAsync();
        return await httpClient.GetFromJsonAsync<TodoItem>($"{AppConstants.TodoApi}/{id}");
    }

    public async Task<TodoItem?> CreateAsync(TodoItem item)
    {
        await AddAccessTokenAsync();
        var response = await httpClient.PostAsJsonAsync(AppConstants.TodoApi, item);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TodoItem>();
    }

    public async Task UpdateAsync(TodoItem item)
    {
        await AddAccessTokenAsync();
        var response = await httpClient.PutAsJsonAsync($"{AppConstants.TodoApi}/{item.Id}", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        await AddAccessTokenAsync();
        var response = await httpClient.DeleteAsync($"{AppConstants.TodoApi}/{id}");
        response.EnsureSuccessStatusCode();
    }
}
