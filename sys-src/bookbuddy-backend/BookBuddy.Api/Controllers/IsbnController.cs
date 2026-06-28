using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Models;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/isbn")]
public class IsbnController : ControllerBase
{
    [HttpGet("{isbn}")]
    public ActionResult<IsbnLookupResponse> Lookup(string isbn)
    {
        return new IsbnLookupResponse(
            Title: "Stub Title",
            Author: "Stub Author",
            Isbn: isbn,
            Cover: null);
    }
}
