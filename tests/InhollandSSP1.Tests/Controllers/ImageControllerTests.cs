using FluentAssertions;
using InhollandSSP1.Api.Controllers;
using InhollandSSP1.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace InhollandSSP1.Tests.Controllers;

public class ImageControllerTests
{
    private readonly Mock<IImageService> _mockImageService;
    private readonly ImageController _controller;

    public ImageControllerTests()
    {
        _mockImageService = new Mock<IImageService>();
        _controller = new ImageController(_mockImageService.Object);
    }

    [Fact]
    public async Task Get_WithValidImage_ReturnsFileResult()
    {
        // Arrange
        var imageBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 }; // JPEG header

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(imageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<FileContentResult>();
        var fileResult = (FileContentResult)result;
        fileResult.FileContents.Should().Equal(imageBytes);
        fileResult.ContentType.Should().Be("image/jpeg");
    }

    [Fact]
    public async Task Get_WithEmptyImageBytes_ReturnsFileResult()
    {
        // Arrange
        var imageBytes = new byte[] { };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(imageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<FileContentResult>();
        var fileResult = (FileContentResult)result;
        fileResult.FileContents.Should().BeEmpty();
        fileResult.ContentType.Should().Be("image/jpeg");
    }

    [Fact]
    public async Task Get_WithLargeImageBytes_ReturnsFileResult()
    {
        // Arrange
        var imageBytes = new byte[1024 * 1024]; // 1 MB
        for (int i = 0; i < imageBytes.Length; i++)
        {
            imageBytes[i] = (byte)(i % 256);
        }

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(imageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<FileContentResult>();
        var fileResult = (FileContentResult)result;
        fileResult.FileContents.Should().HaveCount(1024 * 1024);
    }

    [Fact]
    public async Task Get_WithSmallImageBytes_ReturnsFileResult()
    {
        // Arrange
        var imageBytes = new byte[] { 0xFF, 0xD8 }; // Just 2 bytes

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(imageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<FileContentResult>();
        var fileResult = (FileContentResult)result;
        fileResult.FileContents.Should().HaveCount(2);
    }

    [Fact]
    public async Task Get_WithDifferentImageData_ReturnsCorrectData()
    {
        // Arrange
        var imageBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47 }; // PNG header

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(imageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        var fileResult = (FileContentResult)result;
        fileResult.FileContents[0].Should().Be(0x89);
        fileResult.FileContents[1].Should().Be(0x50);
        fileResult.FileContents[2].Should().Be(0x4E);
        fileResult.FileContents[3].Should().Be(0x47);
    }

    [Fact]
    public async Task Get_WithServiceException_ThrowsException()
    {
        // Arrange
        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ThrowsAsync(new HttpRequestException("Service unavailable"));

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => _controller.Get());
    }

    [Fact]
    public async Task Get_CallsServiceOnce()
    {
        // Arrange
        var imageBytes = new byte[] { 0xFF, 0xD8 };
        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(imageBytes);

        // Act
        await _controller.Get();

        // Assert
        _mockImageService.Verify(s => s.GetImageAsync(), Times.Once);
    }

    [Fact]
    public async Task Get_ContentTypeIsJpeg()
    {
        // Arrange
        var imageBytes = new byte[] { 0xFF, 0xD8 };
        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(imageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        var fileResult = (FileContentResult)result;
        fileResult.ContentType.Should().Be("image/jpeg");
    }

    [Fact]
    public async Task Get_WithNullImageBytes_ThrowsArgumentNullException()
    {
        // Arrange
        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync((byte[])null!);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _controller.Get());
    }

    [Fact]
    public async Task Get_WithOperationCanceledException_ThrowsException()
    {
        // Arrange
        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ThrowsAsync(new OperationCanceledException());

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _controller.Get());
    }
}
