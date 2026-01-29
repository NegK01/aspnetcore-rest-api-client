using PracticaAPIs.Console.Models;
using PracticaAPIs.Console.Services;

var apiService = new ApiService();

int input = 0;
bool salir = false;

while (!salir)
{
    Console.Clear();
    Console.WriteLine("\n------ API MENU ------");
    Console.WriteLine("""
    1- Obtener todos los posts existentes
    2- Crear un nuevo post
    3- Actualizar un post existente
    4- Eliminar un post existente
    5- Salir
    """);

    Console.Write("Selecione una opcion: ");

    bool esValido = int.TryParse(Console.ReadLine(), out input);

    Console.WriteLine();

    if (!esValido)
    {
        Console.WriteLine("La opcion no es valida como un numero, presione ENTER para intentar nuevamente");
        Console.ReadLine();
        continue;
    }

    switch (input)
    {
        case 1:
            await ObtenerPosts();
            break;

        case 2:
            await CrearPost();
            break;

        case 3:
            await ActualizarPost();
            break;

        case 4:
            await EliminarPost();
            break;

        case 5:
            salir = true;
            continue;

        default:
            Console.WriteLine("Opcion no valida, intente nuevamente");
            break;
    }
    Console.Write("\nPresione ENTER para volver al menu");
    Console.ReadLine();
}

async Task ObtenerPosts()
{
    try
    {
        var posts = await apiService.GetPostsAsync();
        Console.WriteLine($"Posts recibidos: {posts.Count}");

        foreach (var post in posts.Take(5))
        {
            Console.WriteLine($"\x1b[36m#{post.Id}\x1b[0m - {post.Title} - {post.Body}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

async Task CrearPost()
{
    try
    {
        var newPost = new PostModel
        {
            UserId = 1,
            Title = "Nuevo POST desde C#",
            Body = "Este es el cuerpo del nuevo post creado desde la aplicación de consola en C#."
        };

        var createdPost = await apiService.CreatePostAsync(newPost);

        Console.WriteLine($"Post creado con ID: {createdPost.Id}");
        Console.WriteLine(createdPost.Title);
        Console.WriteLine("-------------------------------");
        Console.WriteLine(createdPost);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

async Task ActualizarPost()
{
    try
    {
        var newPost = new PostModel
        {
            UserId = 1,
            Title = "Actualizacion de un POST existente desde C#",
            Body = "Este es el cuerpo del nuevo post actualizado creado desde la aplicación de consola en C#."
        };

        var createdPost = await apiService.UpdatePostAsync(1, newPost);

        Console.WriteLine($"Post creado con ID: {createdPost.Id}");
        Console.WriteLine(createdPost.Title);
        Console.WriteLine("-------------------------------");
        Console.WriteLine(createdPost);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

async Task EliminarPost()
{
    int id = 1;

    try
    {
        await apiService.DeletePostAsync(id);
        Console.WriteLine($"Post #{id} eliminado correctamente");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}