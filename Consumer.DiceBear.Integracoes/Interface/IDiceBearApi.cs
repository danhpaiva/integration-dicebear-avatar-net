using Flurl.Http;

namespace Consumer.DiceBear.Integracoes.Interface;

public interface IDiceBearApi
{
    Task<IFlurlResponse> ObterAvatarAsync(string estilo, string seed, string formato, IDictionary<string, string>? opcoes, CancellationToken cancellationToken);

    Task<IFlurlResponse> ObterEstilosAsync(CancellationToken cancellationToken);
}
