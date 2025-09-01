using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NotesApi.Data;
using NotesApi.Model;
using NotesApi.Model.Entities;

namespace NotesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public NotesController(ApplicationDbContext dbContext) 
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllNotes() 
        {
            return Ok(dbContext.Notes.ToList());
        }

        [HttpPost]
        public IActionResult AddNotes(AddNoteDto addNoteDto)
        {
            var noteEntity = new Note()
            {
                headline = addNoteDto.headline,
                topic = addNoteDto.topic,
                description = addNoteDto.description
            };
            dbContext.Notes.Add(noteEntity);
            dbContext.SaveChanges();
            return Ok(noteEntity);
        }
    }
}
