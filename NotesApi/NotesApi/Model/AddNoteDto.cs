namespace NotesApi.Model
{
    public class AddNoteDto
    {
        public required string headline { get; set; }
        public string topic { get; set; }
        public string description { get; set; }
    }
}
