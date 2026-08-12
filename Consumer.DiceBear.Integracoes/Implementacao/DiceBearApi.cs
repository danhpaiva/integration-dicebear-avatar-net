using Flurl;
using Flurl.Http;
using Consumer.DiceBear.Integracoes.Interface;
using Consumer.DiceBear.Integracoes.Settings;

namespace Consumer.DiceBear.Integracoes.Implementation;

public class DiceBearApi(DiceBearSettings settings) : IDiceBearApi
{
    private readonly string _urlBase = settings.BaseAddress.AppendPathSegment(settings.Version);

    public async Task<IFlurlResponse> ObterAvatarAsync(string estilo, string seed, string formato, IDictionary<string, string>? opcoes, CancellationToken cancellationToken)
    {
        var request = _urlBase
            .AppendPathSegment(estilo)
            .AppendPathSegment(formato)
            .SetQueryParam("seed", seed);

        if (opcoes is not null)
        {
            foreach (var opcao in opcoes)
                request = request.AppendQueryParam(opcao.Key, opcao.Value);
        }

        return await request
            .AllowAnyHttpStatus()
            .GetAsync(cancellationToken: cancellationToken);
    }

    public async Task<IFlurlResponse> ObterEstilosAsync(CancellationToken cancellationToken)
    {
        return await _urlBase
            .AllowAnyHttpStatus()
            .GetAsync(cancellationToken: cancellationToken);
    }
}
