namespace MyStore
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string? Phone { get; set; } // Le ? signifie que le téléphone peut être vide
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
