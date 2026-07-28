using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Moq;
using SP2026.Business.Services;
namespace SP2026.UnitTests.UnitTests.Services
{
    public class FileServiceTests
    {
        private readonly Mock<IWebHostEnvironment> _webHostEnvironmentMock = new();
        private readonly FileService _sut;
        private readonly string _tempPath;

        public FileServiceTests()
        {
            _tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            _webHostEnvironmentMock.Setup(e => e.WebRootPath).Returns(_tempPath);

            _sut = new FileService(_webHostEnvironmentMock.Object);
        }

        [Fact]
        public async Task UploadAsync_ShouldReturnFileNameWithSameExtensionAsOriginal()
        {
            var content = "ceva"u8.ToArray();
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("poza.png");
            fileMock.Setup(f => f.Length).Returns(content.Length);
            fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await _sut.UploadAsync(fileMock.Object);

            result.Should().EndWith(".png");
        }
    }
}
