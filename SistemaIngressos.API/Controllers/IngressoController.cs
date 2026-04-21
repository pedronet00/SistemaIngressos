using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaIngressos.Application.DTO.Request;
using SistemaIngressos.Application.Interfaces;

namespace SistemaIngressos.API.Controllers;

[Route("[controller]")]
[ApiController]
public class IngressoController : ControllerBase
{
    private readonly IIngressoService _service;

    public IngressoController(IIngressoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ObterIngressos()
    {
        try
        {
            var result = await _service.ListarIngressos();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CriarIngresso([FromBody] IngressoCreateRequest ingresso)
    {
        try
        {
            var result = await _service.CriarIngresso(ingresso);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
