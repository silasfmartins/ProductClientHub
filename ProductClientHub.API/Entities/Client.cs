namespace ProductClientHub.API.Entities
{
    public class Client : EntityBase
    {
        public string Name { get; set; } = String.Empty;

        public string Email { get; set; } = String.Empty;

        public List<Product> Products { get; set; } = [];
    }
}
