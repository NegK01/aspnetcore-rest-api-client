using PracticaAPIs.Console.Models;
using System.Net;
using System.Net.Http.Json;

namespace PracticaAPIs.Console.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    public ApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7106/api/")
        };
    }

    // Metodo para obtener todos los posts
    public async Task<List<PostModel>> GetPostsAsync()
    {
        var response = await _httpClient.GetAsync("posts");

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Error inesperado, {response.StatusCode}");

        var posts = await response.Content.ReadFromJsonAsync<List<PostModel>>();

        if (posts is null)
            throw new Exception($"La API devolvio null al intentar obtener todos los posts");

        return posts;
    }

    // Metodo para crear un nuevo post
    public async Task<PostModel> CreatePostAsync(PostModel newPost)
    {
        var response = await _httpClient.PostAsJsonAsync("posts", newPost);

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Error inesperado, {response.StatusCode}");

        var createdPost = await response.Content.ReadFromJsonAsync<PostModel>();

        if (createdPost is null)
            throw new Exception($"La API devolvio null al intentar crear un post");

        return createdPost!;
    }

    // Metodo para actualizar un post existente
    public async Task<PostModel> UpdatePostAsync(int id, PostModel newPost)
    {
        var response = await _httpClient.PutAsJsonAsync($"posts/{id}", newPost);

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new Exception("Post no encontrado");

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Error inesperado, {response.StatusCode}");

        var updatedPost = await response.Content.ReadFromJsonAsync<PostModel>();

        if (updatedPost is null)
            throw new Exception($"La API devolvio null al actualizar post #{id}");

        return updatedPost;
    }

    // Metodo para eliminar un post existente
    public async Task DeletePostAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"posts/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new Exception("Post no encontrado");

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Error inesperado, {response.StatusCode}");
    }
}
