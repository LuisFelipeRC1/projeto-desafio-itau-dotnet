using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("")]
public class EstatisticaController : ControllerBase
{
   
    private readonly EstatisticaService _estatisticaService;

    public EstatisticaController(EstatisticaService estatisticaService)
    {
        _estatisticaService = estatisticaService;
    }

    [HttpGet("estatistica")]
    public IActionResult GetEstatisticas()
    {
        var estatistica = _estatisticaService.ObterUltimos60Segundos();
        return Ok(estatistica);
    }

}
