using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        // GET: api/Books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
        {
            if (_context.Books == null)
            {
                return NotFound();
            }
            var books = await _context.Books.Include(b => b.Author).ToListAsync();

            var bookDtos = books.Select(b => new BookDto
            {
                Id = b.Id,
                Category = b.Category,
                Name = b.Name,
                Price = b.Price,
                IsBorrowed = b.IsBorrowed,
                Author = b.Author != null ? new AuthorDto
                {
                    Id = b.Author.Id,
                    Name = b.Author.Name
                } : null
            }).ToList();

            return bookDtos;
        }

        // GET: api/Books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            if (_context.Books == null)
            {
                return NotFound();
            }
            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            var bookDto = new BookDto
            {
                Id = book.Id,
                Category = book.Category,
                Name = book.Name,
                Price = book.Price,
                IsBorrowed = book.IsBorrowed,
                Author = book.Author != null ? new AuthorDto
                {
                    Id = book.Author.Id,
                    Name = book.Author.Name
                } : null
            };

            return bookDto;
        }

        // POST: api/Books
        [HttpPost]
        public async Task<ActionResult<BookDto>> PostBook(Book book)
        {
            if (_context.Books == null)
            {
                return Problem("Entity set 'LibraryContext.Books' is null.");
            }

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == book.AuthorId);
            if (!authorExists)
            {
                return BadRequest("Author not found.");
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            // Load the related author to include in the DTO
            await _context.Entry(book).Reference(b => b.Author).LoadAsync();

            var bookDto = new BookDto
            {
                Id = book.Id,
                Category = book.Category,
                Name = book.Name,
                Price = book.Price,
                IsBorrowed = book.IsBorrowed,
                Author = book.Author != null ? new AuthorDto
                {
                    Id = book.Author.Id,
                    Name = book.Author.Name
                } : null
            };

            // Return the DTO instead of the full model
            return CreatedAtAction("GetBook", new { id = book.Id }, bookDto);
        }

        // PUT: api/Books/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, Book book)
        {
            if (id != book.Id)
            {
                return BadRequest();
            }

            // תוקן: בדיקה שהמחבר קיים לפני העדכון
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == book.AuthorId);
            if (!authorExists)
            {
                return BadRequest("Author not found.");
            }

            _context.Entry(book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            if (_context.Books == null)
            {
                return NotFound();
            }
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookExists(int id)
        {
            return (_context.Books?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}