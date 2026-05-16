using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _service;

    public LoansController(ILoanService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetActive() => Ok(await _service.GetActiveAsync());

    [HttpGet("by-member/{memberId:int}")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetForMember(int memberId)
        => Ok(await _service.GetForMemberAsync(memberId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LoanDto>> Get(int id)
    {
        var loan = await _service.GetByIdAsync(id);
        return loan is null ? NotFound() : Ok(loan);
    }

    [HttpPost("borrow")]
    public async Task<ActionResult<LoanDto>> Borrow([FromBody] CreateLoanDto dto)
    {
        var (ok, error, loan) = await _service.BorrowAsync(dto);
        if (!ok) return BadRequest(new { error });
        return CreatedAtAction(nameof(Get), new { id = loan!.Id }, loan);
    }

    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id)
    {
        var (ok, error) = await _service.ReturnAsync(id);
        return ok ? NoContent() : BadRequest(new { error });
    }
}
