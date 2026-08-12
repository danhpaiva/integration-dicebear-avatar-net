using Flurl.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Consumer.DiceBear.API.ExceptionCustom;
using Consumer.DiceBear.Transversais.Helpers;

namespace Consumer.DiceBear.API.Controllers.Main;

[ApiController]
public class MainController : ControllerBase
{
    public ILogger? _logger;


    /// <summary>
    /// De acordo com a resposta e status code retorna NotFound ou BadRequest finalizando a requisição
    /// </summary>
    /// <param name="cex">Exception do tipo ControllerException do endpoint</param>
    /// <param name="_logger">ILogger da controller</param>
    /// <param name="Log">Log da controller</param>
    /// <returns>Retorna NotFound caso o status code seja 404 ou BadRequest caso não seja</returns>
    protected ActionResult CustomResponse(ControllerException cex, ILogger _logger, string Log)
    {
        if (cex.status == HttpStatusCode.NotFound)
        {
            _logger.LogWarning($"{Log}, StatusCode: NotFound, ControllerException: {cex.Message}");
            return NotFound(cex.Message);
        }

        _logger.LogError($"{Log}, StatusCode: BadRequest, ControllerException: {cex.Message}");
        return BadRequest(cex.Message);
    }


    /// <summary>
    /// De acordo com a resposta e status code retorna NotFound ou BadRequest finalizando a requisição
    /// </summary>
    /// <param name="hex">Exception do tipo HttpListenerException do endpoint</param>
    /// <param name="_logger">ILogger da controller</param>
    /// <param name="Log">Log da controller</param>
    /// <returns>Retorna NotFound caso o status code seja 404 ou BadRequest caso não seja</returns>
    protected ActionResult CustomResponse(HttpListenerException hex, ILogger _logger, string Log)
    {
        if (hex.ErrorCode == (int)HttpStatusCode.NotFound)
        {
            _logger.LogWarning($"{Log}, StatusCode: NotFound, ControllerException: {hex.Message}");
            return NotFound(hex.Message);
        }

        _logger.LogError($"{Log}, StatusCode: BadRequest, ControllerException: {hex.Message}");
        return BadRequest(hex.Message);
    }

    /// <summary>
    /// Retorna BadRequest com a mensagem do Exception e finaliza a requisição
    /// </summary>
    /// <param name="ex">Exception do tipo HttpListenerException do endpoint</param>
    /// <param name="_logger">ILogger da controller</param>
    /// <param name="Log">Log da controller</param>
    /// <returns>Retorna BadRequest com a mensagem do Exception</returns>
    protected ActionResult CustomResponse(Exception ex, ILogger _logger, string Log)
    {
        _logger.LogCritical($"{Log}, StatusCode: BadRequest, Exception: {ex.Message}");
        return BadRequest(ex.Message);
    }

    /// <summary>
    /// Retorna NoContent, NotFound ou BadRequest de acordo com a reposta da requisição
    /// </summary>
    /// <param name="result">HTTP response feita na controller</param>
    /// <param name="_logger">ILogger da controller</param>
    /// <param name="Log">Log da controller</param>
    /// <returns>Retorna NoContent caso Status Code menor que 300, senão retorna NotFound caso Status Code igual a 404, senão vai retornar BadRequest</returns>
    protected ActionResult CustomResponse(IFlurlResponse result, ILogger _logger, string Log)
    {
        if (result.StatusCode < 300)
        {
            _logger.LogInformation($"{Log}, StatusCode: NoContent, Finalizando a execução.");
            return NoContent();
        }

        if (result.StatusCode == (int)HttpStatusCode.NotFound)
        {
            _logger.LogWarning($"{Log}, StatusCode: NotFound, Finalizando a execução.");
            return NotFound();
        }

        _logger.LogError($"{Log}, StatusCode: BadRequest, Finalizando a execução.");
        return BadRequest();
    }

    /// <summary>
    /// Retorna NoContent ou Ok de acordo com a quantidade de elementos na lista
    /// </summary>
    /// <typeparam name="T">Representa uma classe</typeparam>
    /// <param name="results">Lista de objetos</param>
    /// <param name="_logger">ILogger da controller</param>
    /// <param name="Log">Log da controller</param>  
    /// <returns>Retorna NoContent caso não tenha elementos na lista ou a mesma seja nula, ou Ok caso tenha elementos</returns>
    protected ActionResult CustomResponse<T>(IEnumerable<T> results, ILogger _logger, string Log)
    {
        if (results.IsNullOrNotAny())
        {
            _logger.LogInformation($"{Log}, StatusCode: NoContent, Finalizando a execução.");
            return NoContent();
        }
        _logger.LogInformation($"{Log}, StatusCode: Ok, Finalizando a execução.");
        return Ok(results);
    }

    /// <summary>
    /// Retorna BadRequest com a mensagem do Exception e finaliza a requisição
    /// </summary>
    /// <param name="ex">Exception do tipo HttpListenerException do endpoint</param>
    /// <param name="log">Log da controller</param>
    /// <returns>Retorna BadRequest com a mensagem do Exception</returns>
    protected ActionResult ExceptionReturn(Exception ex, string log)
    {
        _logger?.LogCritical("Log: {Log}, StatusCode: {StatusCode}, Exception: {Message}", log, "BadRequest", ex.Message);
        return BadRequest(ex.Message);
    }
}