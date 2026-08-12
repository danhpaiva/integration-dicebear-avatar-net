using Consumer.DiceBear.Entidades.VOs.DiceBear;

namespace Consumer.DiceBear.Servico.Interface
{
    public interface IAvatarServico
    {
        Task<AvatarVO> ObterAvatarAsync(string estilo, string seed, string formato, IDictionary<string, string>? opcoes, CancellationToken cancellationToken = default);

        Task<IEnumerable<string>> ObterEstilosAsync(CancellationToken cancellationToken = default);
    }
}
