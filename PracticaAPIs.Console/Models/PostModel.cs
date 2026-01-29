namespace PracticaAPIs.Console.Models
{
    public class PostModel
    {
        public int UserId { get; set; }
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;


        public override string ToString()
        {
            return $"UserId: {UserId} \nId: {Id} \nTitle: {Title} \nBody: {Body}";
        }
    }
}
