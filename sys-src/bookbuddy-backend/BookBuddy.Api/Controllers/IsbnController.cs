using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Models;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/isbn")]
public class IsbnController : ControllerBase
{
    // NOTE: stub — no external lookup yet (no DB involved).

    [HttpGet("{isbn}")]
    public ActionResult<IsbnLookupResponse> Lookup(string isbn)
    {
        // TODO: 422 on invalid ISBN format, 404 if not found,
        //       call external book metadata API for real data + cover.
        return new IsbnLookupResponse(
            Title: "Stub Title",
            Author: "Stub Author",
            Isbn: isbn,
            Cover: null);
    }
}
