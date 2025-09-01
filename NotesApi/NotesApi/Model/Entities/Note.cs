namespace NotesApi.Model.Entities
{
    public class Note
    {
        public int id { get; set; }
        public required string headline { get; set; }
        public string topic { get; set; }
        public string description { get; set; }

    }
}
