using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using BookBuddy.Api.Infrastructure;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly IBookRepository _bookRepository;

    public BookController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    // Soll nur die eigenen Bücher und die der Freunde liefern!
    [HttpGet]
    public async Task<IEnumerable<LibraryBookDto>> GetAll()  // hier ggf. noch falsches DTO
    {
        var userId = User.GetUserId();
        return await _bookRepository.GetLibraryAsync(userId);
    }

    // Brauchen wird das überhaupt? Wenn ja eher für BookDetails
    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null) return NotFound();
        return book;
    }

    // NOTE: 403 (not owner) checks are missing until auth exists

    [HttpPost]
    public async Task<ActionResult<CreateBookResponse>> Create([FromBody] CreateBookRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title)) return BadRequest();

        var userId = User.GetUserId();
        var bookId = await _bookRepository.CreateAsync(request, userId);
        var response = new CreateBookResponse(bookId);
        return Created($"/books/{bookId}", response);
    }

    [HttpPatch("{bookid:int}")]
    public async Task<IActionResult> Update(int bookid, [FromBody] UpdateBookRequest request)
    {
        var updated = await _bookRepository.UpdateAsync(bookid, request);
        return updated ? Ok() : NotFound();
    }

    [HttpPost("{bookid:int}/loan")]
    public async Task<IActionResult> Loan(int bookid, [FromBody] LoanRequest request)
    {
        var result = await _bookRepository.LoanAsync(bookid, request.UserId);
        return result switch
        {
            LoanResult.Success       => Created($"/books/{bookid}/loan", null),
            LoanResult.NotFound      => NotFound(),
            LoanResult.AlreadyLoaned => Conflict(),
            _                        => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpDelete("{bookid:int}/loan")]
    public async Task<IActionResult> ReturnLoan(int bookid)
    {
        var returned = await _bookRepository.ReturnLoanAsync(bookid);
        return returned ? NoContent() : Conflict(); // 409: nothing currently loaned
    }

    // Delete Book fehlt
}
