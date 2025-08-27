using LitRPGBooks.Data;
using LitRPGBooks.Models; // For the Book model
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LitRPGBooks.Controllers
{
    [Route("api/[controller]")] // BaseURL/api/books
    [ApiController]
    public class BooksController : ControllerBase
    {
        //All this commented code is for a static set up Now that I am connected to a DB I dont need it but it is nice to have here to see it 
        // This is a stacic list to simulate a database for demonstration purposes. creates the list once and reuses it. each time you restart the list goes back to default
        // In a real application, you would use a database context to interact with a database.
        //static private List<Book> Books = new List<Book>
        //{
        //    new Book { Id = 1, Title = "The Gam3", Author = "Cosimo Yap", Description = "A thrilling LitRPG adventure where the protagonist is trapped in a virtual reality game." },
        //    new Book { Id = 2, Title = "Ready Player One", Author = "Ernest Cline", Description = "A dystopian future where people escape their harsh realities by entering a virtual world called the OASIS." },
        //    new Book { Id = 3, Title = "Sword Art Online", Author = "Reki Kawahara", Description = "Players of a virtual reality MMORPG find themselves trapped in the game, where dying in the game means dying in real life." },
           
        //};
        //// GET: api/books
        //[HttpGet]
        //public ActionResult<List<Book>> GetBooks() // Get all books
        //{
        //    return Ok(Books); // Returns a 200 OK response with the list of books
        //}
        //// GET: api/books/{id}
        //[HttpGet("{id}")]
        //public ActionResult<Book> GetBookById(int id) // Get a specific book by ID
        //{
        //    var book = Books.FirstOrDefault(b => b.Id == id); // Find the book with the specified ID
        //    if (book == null)
        //    {
        //        return NotFound(); // Returns a 404 Not Found response if the book doesn't exist
        //    }
        //    return Ok(book); // Returns a 200 OK response with the book details
        //}
        //// POST: api/books
        //[HttpPost]
        //public ActionResult<Book> CreateBook(Book newBook) // Create a new book
        //{
        //    if (newBook == null)
        //    {
        //        return BadRequest(); // Returns a 400 Bad Request response if the input is invalid
        //    }
        //    Books.Add(newBook); // Add the new book to the list
        //    return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook); // Returns a 201 Created response with the location of the new book
        //}
        //// PUT: api/books/{id}
        //[HttpPut("{id}")]
        //public ActionResult UpdateBook(int id, Book updatedBook) // Update an existing book
        //{
        //    var book = Books.FirstOrDefault(b => b.Id == id); // Find the book with the specified ID
        //    if (book == null)
        //    {
        //        return NotFound(); // Returns a 404 Not Found response if the book doesn't exist
        //    }
        //    // Update the book details
        //    book.Title = updatedBook.Title;
        //    book.Author = updatedBook.Author;
        //    book.Description = updatedBook.Description;
        //    return NoContent(); // Returns a 204 No Content response indicating the update was successful
        //}
        //// DELETE: api/books/{id}
        //[HttpDelete("{id}")]
        //public ActionResult DeleteBook(int id) // Delete a book by ID
        //{
        //    var book = Books.FirstOrDefault(b => b.Id == id); // Find the book with the specified ID
        //    if (book == null)
        //    {
        //        return NotFound(); // Returns a 404 Not Found response if the book doesn't exist
        //    }
        //    Books.Remove(book); // Remove the book from the list
        //    return NoContent(); // Returns a 204 No Content response indicating the deletion was successful
        //}

        private readonly LitRPGContext _context;
        public BooksController(LitRPGContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks() // Get all books
        {
            
            return Ok(await _context.Books.ToListAsync()); // Returns a 200 OK response with the list of books
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id) // Get a specific book by ID
        {
            var book = await _context.Books.FindAsync(id);// Find the book with the specified ID
            if (book == null)
            {
                return NotFound(); // Returns a 404 Not Found response if the book doesn't exist
            }
            return Ok(book); // Returns a 200 OK response with the book details
        }
        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook(Book newBook) // Create a new book
        {
            if (newBook == null)
            {
                return BadRequest(); // Returns a 400 Bad Request response if the input is invalid
            }
            _context.Books.Add(newBook); // Add the new book to the list
            await _context.SaveChangesAsync(); // Save changes to the database

            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook); // Returns a 201 Created response with the location of the new book
        }
        // PUT: api/books/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook) // Update an existing book
        {
            var book = await _context.Books.FindAsync(id); // Find the book with the specified ID

            if (book == null)
            {
                return NotFound(); // Returns a 404 Not Found response if the book doesn't exist
            }
            // Update the book details
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Description = updatedBook.Description;
            await _context.SaveChangesAsync(); // Save changes to the database

            return NoContent(); // Returns a 204 No Content response indicating the update was successful
        }

        // DELETE: api/books/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id) // Delete a book by ID
        {
            var book = await _context.Books.FindAsync(id); // Find the book with the specified ID
            if (book == null)
            {
                return NotFound(); // Returns a 404 Not Found response if the book doesn't exist
            }
             _context.Books.Remove(book); // Remove the book from the list
            await _context.SaveChangesAsync();// make sure you save the changes made in each method to the database
            return NoContent(); // Returns a 204 No Content response indicating the deletion was successful
        }
    }
}
