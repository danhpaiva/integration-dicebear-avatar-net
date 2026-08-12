using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.Net;
using Consumer.DiceBear.API.Controllers.Main;
using Consumer.DiceBear.Servico.Interface;
using Consumer.DiceBear.Transversais;

namespace Consumer.DiceBear.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvatarController : MainController
    {
        private readonly IAvatarServico _avatarServico;
        private readonly IStringLocalizer<Mensagens> _localizer;

        /// <summary>
        /// Construtor controlador de Avatar
        /// </summary>
        public AvatarController(IAvatarServico avatarServico, ILogger<AvatarController> logger, IStringLocalizer<Mensagens> localizer)
        {
            _avatarServico = avatarServico;
            _logger = logger;
            _localizer = localizer;
        }

        /// <summary>
        /// Gera um avatar SVG/PNG/JPG/WebP/AVIF a partir da API pública do DiceBear (https://api.dicebear.com).
        /// </summary>
        /// <param name="estilo">Estilo do avatar (ex.: lorelei, pixel-art, adventurer-neutral).</param>
        /// <param name="seed">Semente determinística usada para gerar sempre o mesmo avatar.</param>
        /// <param name="formato">Formato de saída: svg, png, jpg, webp ou avif. Padrão: svg.</param>
        /// <param name="cancellationToken">Token para cancelamento da execução</param>
        /// <returns>O conteúdo binário do avatar gerado.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(FileContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAsync([Required] string estilo, [Required] string seed, string formato = "svg", CancellationToken cancellationToken = default)
        {
            try
            {
                var avatar = await _avatarServico.ObterAvatarAsync(estilo, seed, formato, opcoes: null, cancellationToken);
                return File(avatar.Conteudo, avatar.ContentType);
            }
            catch (Exception ex)
            {
                return ExceptionReturn(ex, _localizer["ErroObterAvatar"]);
            }
        }

        /// <summary>
        /// Lista os estilos de avatar disponíveis na API do DiceBear.
        /// </summary>
        /// <param name="cancellationToken">Token para cancelamento da execução</param>
        /// <returns>Lista de nomes de estilos suportados.</returns>
        [HttpGet("estilos")]
        [ProducesResponseType(typeof(IEnumerable<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<IEnumerable<string>>> GetEstilosAsync(CancellationToken cancellationToken)
        {
            try
            {
                var estilos = await _avatarServico.ObterEstilosAsync(cancellationToken);
                return Ok(estilos);
            }
            catch (Exception ex)
            {
                return ExceptionReturn(ex, _localizer["ErroObterEstilosAvatar"]);
            }
        }
    }
}
