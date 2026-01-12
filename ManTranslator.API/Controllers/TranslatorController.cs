using ManTranslator.Application.DTOs;
using ManTranslator.Application.UseCases;
using ManTranslator.Infrastructure.Services.Processing;
using Microsoft.AspNetCore.Mvc;

namespace ManTranslator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TranslatorController : ControllerBase
{
    private readonly TranslatePhraseUseCase _useCase;
    private readonly TranslationProcessor _processor;

    public TranslatorController(TranslatePhraseUseCase useCase, TranslationProcessor processor)
    {
        _useCase = useCase;
        _processor = processor;
    }

    [HttpPost("decode")]
    public async Task<IActionResult> Decode([FromBody] TranslationRequest req) => Ok(await _useCase.ExecuteAsync(req.Phrase));

    [HttpPost("upload-seed")]
    public async Task<IActionResult> UploadSeed(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("Archivo no válido.");
        await _processor.ProcessJsonFileAsync(file);
        return Ok("Diccionario cargado correctamente.");
    }
}