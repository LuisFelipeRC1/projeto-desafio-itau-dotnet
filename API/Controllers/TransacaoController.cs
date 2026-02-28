using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("")]
public sealed class TransacaoController : ControllerBase
{
    private readonly AdicionarTransacaoUseCase _adicionarTransacaoUseCase;
    private readonly DeletarTransacaoUseCase _deletarTransacaoUseCase;

    public TransacaoController(
        AdicionarTransacaoUseCase adicionarTransacaoUseCase,
        DeletarTransacaoUseCase deletarTransacaoUseCase)
    {
        _adicionarTransacaoUseCase = adicionarTransacaoUseCase;
        _deletarTransacaoUseCase = deletarTransacaoUseCase;
    }

    [HttpPost("transacao")]
    public IActionResult PostTransacao([FromBody] TransacaoRequest? request)
    {
        try
        {
            _adicionarTransacaoUseCase.AdicionarTransacao(request);
            return StatusCode(StatusCodes.Status201Created);
        }
        catch (ArgumentException)
        {
            return StatusCode(StatusCodes.Status422UnprocessableEntity);
        }
    }

    [HttpDelete("transacao")]
    public IActionResult DeleteTransacao()
    {
        _deletarTransacaoUseCase.DeletarTransacao();
        return Ok();
    }
}
