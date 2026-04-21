using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaIngressos.Application.DTO.Request;
using SistemaIngressos.Application.Interfaces;

namespace SistemaIngressos.API.Controllers;

[Route("[controller]")]
[ApiController]
public class VendaController : ControllerBase
{
    private readonly IVendaService _service;

    public VendaController(IVendaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        try
        {
            var result = await _service.Listar();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CriarVenda([FromBody] VendaCreateRequest venda)
    {
        try
        {
            var result = await _service.CriarVenda(venda);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
