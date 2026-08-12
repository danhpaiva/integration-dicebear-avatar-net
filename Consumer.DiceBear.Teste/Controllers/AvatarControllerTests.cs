using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Moq;
using Consumer.DiceBear.API.Controllers;
using Consumer.DiceBear.Entidades.VOs.DiceBear;
using Consumer.DiceBear.Servico.Interface;
using Consumer.DiceBear.Transversais;

namespace Consumer.DiceBear.Teste.Controllers
{
    public class AvatarControllerTests
    {
        private readonly Mock<IAvatarServico> _avatarServicoMock;
        private readonly Mock<ILogger<AvatarController>> _loggerMock;
        private readonly Mock<IStringLocalizer<Mensagens>> _localizerMock;
        private readonly AvatarController _controller;

        public AvatarControllerTests()
        {
            _avatarServicoMock = new Mock<IAvatarServico>();
            _loggerMock = new Mock<ILogger<AvatarController>>();
            _localizerMock = new Mock<IStringLocalizer<Mensagens>>();
            _localizerMock.Setup(l => l[It.IsAny<string>()])
                .Returns<string>(name => new LocalizedString(name, name));

            _controller = new AvatarController(_avatarServicoMock.Object, _loggerMock.Object, _localizerMock.Object);
        }

        [Fact]
        public async Task GetAsync_QuandoServicoRetornaAvatar_DeveRetornarFile()
        {
            var avatar = new AvatarVO { Conteudo = [1, 2, 3], ContentType = "image/svg+xml" };
            _avatarServicoMock
                .Setup(s => s.ObterAvatarAsync("lorelei", "seed", "svg", null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(avatar);

            var resultado = await _controller.GetAsync("lorelei", "seed", "svg", CancellationToken.None);

            var fileResult = Assert.IsType<FileContentResult>(resultado);
            Assert.Equal("image/svg+xml", fileResult.ContentType);
            Assert.Equal(avatar.Conteudo, fileResult.FileContents);
        }

        [Fact]
        public async Task GetAsync_QuandoServicoLancaExcecao_DeveRetornarBadRequest()
        {
            _avatarServicoMock
                .Setup(s => s.ObterAvatarAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ArgumentException("Erro simulado"));

            var resultado = await _controller.GetAsync("lorelei", "seed", "svg", CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.Equal("Erro simulado", badRequest.Value);
        }

        [Fact]
        public async Task GetEstilosAsync_QuandoServicoRetornaEstilos_DeveRetornarOk()
        {
            var estilos = new List<string> { "lorelei", "pixel-art" };
            _avatarServicoMock
                .Setup(s => s.ObterEstilosAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(estilos);

            var resultado = await _controller.GetEstilosAsync(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
            Assert.Equal(estilos, okResult.Value);
        }

        [Fact]
        public async Task GetEstilosAsync_QuandoServicoLancaExcecao_DeveRetornarBadRequest()
        {
            _avatarServicoMock
                .Setup(s => s.ObterEstilosAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Erro simulado"));

            var resultado = await _controller.GetEstilosAsync(CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado.Result);
            Assert.Equal("Erro simulado", badRequest.Value);
        }
    }
}
