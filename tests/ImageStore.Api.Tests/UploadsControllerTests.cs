using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using FluentAssertions;
using ImageStore.Api.Controllers;
using ImageStore.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ImageStore.Domain.Models;

namespace ImageStore.Api.Tests;

public class UploadsControllerTests
{
    [Fact]
    public async Task Upload_Returns_BadRequest_When_File_Is_Null()
    {
        var storage = new Mock<IFileStorageService>();
        var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<UploadsController>>();
        var controller = new UploadsController(storage.Object, logger.Object);

        var result = await controller.Upload(null!, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>().Which.Value.Should().Be("File is required");
    }

    [Fact]
    public async Task Upload_Returns_BadRequest_When_File_Too_Large()
    {
        var storage = new Mock<IFileStorageService>();
        var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<UploadsController>>();
        var controller = new UploadsController(storage.Object, logger.Object);

        var largeStream = new MemoryStream(new byte[2 * 1024 * 1024]);
        var formFile = new FormFile(largeStream, 0, largeStream.Length, "file", "big.jpg") { Headers = new HeaderDictionary(), ContentType = "image/jpeg" };

        var result = await controller.Upload(formFile, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>().Which.Value.Should().Be("File size exceeds 1MB");
    }

    [Fact]
    public async Task Upload_Returns_BadRequest_When_Invalid_Extension()
    {
        var storage = new Mock<IFileStorageService>();
        var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<UploadsController>>();
        var controller = new UploadsController(storage.Object, logger.Object);

        var stream = new MemoryStream(new byte[100]);
        var formFile = new FormFile(stream, 0, stream.Length, "file", "file.txt") { Headers = new HeaderDictionary(), ContentType = "text/plain" };

        var result = await controller.Upload(formFile, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>().Which.Value.Should().Be("Invalid file type");
    }

    [Fact]
    public async Task Upload_Calls_Storage_On_Valid_File()
    {
        var storage = new Mock<IFileStorageService>();
        storage.Setup(s => s.UploadAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("https://example.com/blob.jpg");

        var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<UploadsController>>();
        var controller = new UploadsController(storage.Object, logger.Object);

        var stream = new MemoryStream(new byte[100]);
        var formFile = new FormFile(stream, 0, stream.Length, "file", "pic.jpg") { Headers = new HeaderDictionary(), ContentType = "image/jpeg" };

        var result = await controller.Upload(formFile, CancellationToken.None);

        storage.Verify(s => s.UploadAsync(It.IsAny<Stream>(), It.IsAny<string>(), "image/jpeg", It.IsAny<CancellationToken>()), Times.Once);
        result.Should().BeOfType<CreatedResult>();
    }
}
