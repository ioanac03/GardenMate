using Microsoft.AspNetCore.Hosting;
using Moq;
using SP2026.Business.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.UnitTests.UnitTests.Services
{
    public class FileServiceTests
    {
        private readonly Mock<IWebHostEnvironment> _webHostEnvironmentMock = new();
        private readonly FileService _sut;

        public FileServiceTests()
        {
            _sut = new FileService(_webHostEnvironmentMock.Object);
        }
    }
}
