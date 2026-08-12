using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using Consumer.DiceBear.Entidades.VOs.DiceBear;
using Consumer.DiceBear.Integracoes.Interface;
using Consumer.DiceBear.Servico.Interface;
using Consumer.DiceBear.Transversais;

namespace Consumer.DiceBear.Servico.Implementacao
{
    public class AvatarServico : IAvatarServico
    {
        private static readonly Dictionary<string, string> ContentTypesPorFormato = new(StringComparer.OrdinalIgnoreCase)
        {
            ["svg"] = "image/svg+xml",
            ["png"] = "image/png",
            ["jpg"] = "image/jpeg",
            ["webp"] = "image/webp",
            ["avif"] = "image/avif",
        };

        private readonly IDiceBearApi _diceBearApi;
        private readonly IStringLocalizer<Mensagens> _localizer;

        public AvatarServico(IDiceBearApi diceBearApi, IStringLocalizer<Mensagens> localizer)
        {
            _diceBearApi = diceBearApi;
            _localizer = localizer;
        }

        public async Task<AvatarVO> ObterAvatarAsync(string estilo, string seed, string formato, IDictionary<string, string>? opcoes, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(estilo))
                throw new ArgumentException(_localizer["EstiloAvatarInvalido"]);

            if (string.IsNullOrWhiteSpace(seed))
                throw new ArgumentException(_localizer["SeedAvatarInvalido"]);

            if (!ContentTypesPorFormato.TryGetValue(formato, out var contentType))
                throw new ArgumentException(_localizer["FormatoAvatarInvalido"]);

            var resposta = await _diceBearApi.ObterAvatarAsync(estilo, seed, formato, opcoes, cancellationToken);
            if (resposta.StatusCode != StatusCodes.Status200OK)
                throw new InvalidOperationException(_localizer["ErroObterAvatar"]);

            var conteudo = await resposta.GetBytesAsync();
            return new AvatarVO { Conteudo = conteudo, ContentType = contentType };
        }

        public async Task<IEnumerable<string>> ObterEstilosAsync(CancellationToken cancellationToken = default)
        {
            var resposta = await _diceBearApi.ObterEstilosAsync(cancellationToken);
            if (resposta.StatusCode != StatusCodes.Status200OK)
                throw new InvalidOperationException(_localizer["ErroObterEstilosAvatar"]);

            var estilos = await resposta.GetJsonAsync<EstilosDiceBearVO>();
            return estilos.Styles;
        }
    }
}
