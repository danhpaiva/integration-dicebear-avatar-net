using Flurl.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using Moq;
using Consumer.DiceBear.Entidades.VOs.DiceBear;
using Consumer.DiceBear.Integracoes.Interface;
using Consumer.DiceBear.Servico.Implementacao;
using Consumer.DiceBear.Transversais;

namespace Consumer.DiceBear.Teste.Servicos
{
    public class AvatarServicoTests
    {
        private readonly Mock<IDiceBearApi> _diceBearApiMock;
        private readonly Mock<IStringLocalizer<Mensagens>> _localizerMock;
        private readonly AvatarServico _servico;

        public AvatarServicoTests()
        {
            _diceBearApiMock = new Mock<IDiceBearApi>();
            _localizerMock = new Mock<IStringLocalizer<Mensagens>>();
            _localizerMock.Setup(l => l[It.IsAny<string>()])
                .Returns<string>(name => new LocalizedString(name, name));

            _servico = new AvatarServico(_diceBearApiMock.Object, _localizerMock.Object);
        }

        [Fact]
        public async Task ObterAvatarAsync_ComEstiloVazio_DeveLancarArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _servico.ObterAvatarAsync("", "seed", "svg", null));
        }

        [Fact]
        public async Task ObterAvatarAsync_ComSeedVazio_DeveLancarArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _servico.ObterAvatarAsync("lorelei", "", "svg", null));
        }

        [Fact]
        public async Task ObterAvatarAsync_ComFormatoInvalido_DeveLancarArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _servico.ObterAvatarAsync("lorelei", "seed", "gif", null));
        }

        [Fact]
        public async Task ObterAvatarAsync_QuandoDiceBearApiRetorna200_DeveRetornarAvatarVO()
        {
            var conteudo = new byte[] { 1, 2, 3 };

            var flurlResponseMock = new Mock<IFlurlResponse>();
            flurlResponseMock.Setup(r => r.StatusCode).Returns(StatusCodes.Status200OK);
            flurlResponseMock.Setup(r => r.GetBytesAsync()).ReturnsAsync(conteudo);

            _diceBearApiMock
                .Setup(d => d.ObterAvatarAsync("lorelei", "seed", "svg", null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(flurlResponseMock.Object);

            var resultado = await _servico.ObterAvatarAsync("lorelei", "seed", "svg", null);

            Assert.Equal(conteudo, resultado.Conteudo);
            Assert.Equal("image/svg+xml", resultado.ContentType);
        }

        [Fact]
        public async Task ObterAvatarAsync_QuandoDiceBearApiRetornaNaoOk_DeveLancarInvalidOperationException()
        {
            var flurlResponseMock = new Mock<IFlurlResponse>();
            flurlResponseMock.Setup(r => r.StatusCode).Returns(StatusCodes.Status404NotFound);

            _diceBearApiMock
                .Setup(d => d.ObterAvatarAsync("lorelei", "seed", "svg", null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(flurlResponseMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _servico.ObterAvatarAsync("lorelei", "seed", "svg", null));
        }

        [Fact]
        public async Task ObterEstilosAsync_QuandoDiceBearApiRetorna200_DeveRetornarEstilos()
        {
            var estilos = new EstilosDiceBearVO { Styles = ["lorelei", "pixel-art"] };

            var flurlResponseMock = new Mock<IFlurlResponse>();
            flurlResponseMock.Setup(r => r.StatusCode).Returns(StatusCodes.Status200OK);
            flurlResponseMock.Setup(r => r.GetJsonAsync<EstilosDiceBearVO>()).ReturnsAsync(estilos);

            _diceBearApiMock
                .Setup(d => d.ObterEstilosAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(flurlResponseMock.Object);

            var resultado = await _servico.ObterEstilosAsync();

            Assert.Equal(estilos.Styles, resultado);
        }

        [Fact]
        public async Task ObterEstilosAsync_QuandoDiceBearApiRetornaNaoOk_DeveLancarInvalidOperationException()
        {
            var flurlResponseMock = new Mock<IFlurlResponse>();
            flurlResponseMock.Setup(r => r.StatusCode).Returns(StatusCodes.Status500InternalServerError);

            _diceBearApiMock
                .Setup(d => d.ObterEstilosAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(flurlResponseMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _servico.ObterEstilosAsync());
        }
    }
}
