using LarosyPosVenda.Application.DTOs;
using LarosyPosVenda.Application.Interfaces;
using LarosyPosVenda.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LarosyPosVenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AtendimentoController : ControllerBase
{
    private readonly IAtendimentoService _service;

    public AtendimentoController(IAtendimentoService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AtendimentoResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AtendimentoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var resultado = await _service.GetByIdAsync(id);
        return resultado is null ? NotFound() : Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AtendimentoRequestDto dto)
    {
        // Se Atendimento.Criar() lançar ValidationException, o middleware trata
        var criado = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AtendimentoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] AtendimentoRequestDto dto)
    {       
        var atualizado = await _service.UpdateAsync(id, dto);
        return atualizado is null ? NotFound() : Ok(atualizado);
        
       
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var removido = await _service.DeleteAsync(id);
        return removido ? NoContent() : NotFound();
    }
}