using BookApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookApi
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private Book[] _book = new Book[]
        {
            new Book{ Id=1, Title="Title One", Auther="Auther One"},
             new Book{ Id=2, Title="Title Two", Auther="Auther Two"},
              new Book{ Id=3, Title="Title Three", Auther="Auther Three"},
        };


        [HttpGet]
        public ActionResult<IEnumerable<Book>> Getbooks()
        {
            return Ok(_book);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> Getbook(int id)
        {
            var book = _book.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

    }
}
