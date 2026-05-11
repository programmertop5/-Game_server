namespace GameServer.Entities
{
    public class Game
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public int YearOfRelease { get; set; }
        public string? PictureFilePath { get; set; }
    }
}