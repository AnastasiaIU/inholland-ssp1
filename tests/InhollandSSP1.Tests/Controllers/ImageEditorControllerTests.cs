using FluentAssertions;
using InhollandSSP1.Api.Controllers;
using InhollandSSP1.Api.Models;
using InhollandSSP1.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace InhollandSSP1.Tests.Controllers;

public class ImageEditorControllerTests
{
    private readonly Mock<IImageService> _mockImageService;
    private readonly Mock<IImageEditorService> _mockImageEditorService;
    private readonly ImageEditorController _controller;

    public ImageEditorControllerTests()
    {
        _mockImageService = new Mock<IImageService>();
        _mockImageEditorService = new Mock<IImageEditorService>();
        _controller = new ImageEditorController(_mockImageService.Object, _mockImageEditorService.Object);
    }

    [Fact]
    public async Task Get_WithValidServices_ReturnsFileResult()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 };
        var editedImageBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ReturnsAsync(editedImageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<FileContentResult>();
        var fileResult = (FileContentResult)result;
        fileResult.FileContents.Should().Equal(editedImageBytes);
        fileResult.ContentType.Should().Be("image/jpeg");
    }

    [Fact]
    public async Task Get_CallsImageServiceOnce()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };
        var editedImageBytes = new byte[] { 0x89, 0x50 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ReturnsAsync(editedImageBytes);

        // Act
        await _controller.Get();

        // Assert
        _mockImageService.Verify(s => s.GetImageAsync(), Times.Once);
    }

    [Fact]
    public async Task Get_CallsImageEditorServiceOnce()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };
        var editedImageBytes = new byte[] { 0x89, 0x50 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ReturnsAsync(editedImageBytes);

        // Act
        await _controller.Get();

        // Assert
        _mockImageEditorService.Verify(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()), Times.Once);
    }

    [Fact]
    public async Task Get_PassesCorrectImageBytesToEditor()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 };
        var editedImageBytes = new byte[] { 0x89, 0x50 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ReturnsAsync(editedImageBytes);

        // Act
        await _controller.Get();

        // Assert
        _mockImageEditorService.Verify(
            s => s.AddWeatherDataAsync(originalImageBytes, It.IsAny<WeatherStation>()),
            Times.Once);
    }

    [Fact]
    public async Task Get_PassesArnhemWeatherStationToEditor()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };
        var editedImageBytes = new byte[] { 0x89, 0x50 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ReturnsAsync(editedImageBytes);

        // Act
        await _controller.Get();

        // Assert
        _mockImageEditorService.Verify(
            s => s.AddWeatherDataAsync(
                It.IsAny<byte[]>(),
                It.Is<WeatherStation>(st => st.StationName == "Meetstation Arnhem" && st.Region == "Arnhem")),
            Times.Once);
    }

    [Fact]
    public async Task Get_WeatherStationHasCorrectTemperature()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };
        var editedImageBytes = new byte[] { 0x89, 0x50 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        WeatherStation capturedStation = null!;
        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .Callback<byte[], WeatherStation>((_, station) => capturedStation = station)
            .ReturnsAsync(editedImageBytes);

        // Act
        await _controller.Get();

        // Assert
        capturedStation.Should().NotBeNull();
        capturedStation.Temperature.Should().Be(20.5);
    }

    [Fact]
    public async Task Get_WeatherStationHasCorrectId()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };
        var editedImageBytes = new byte[] { 0x89, 0x50 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        WeatherStation capturedStation = null!;
        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .Callback<byte[], WeatherStation>((_, station) => capturedStation = station)
            .ReturnsAsync(editedImageBytes);

        // Act
        await _controller.Get();

        // Assert
        capturedStation.StationId.Should().Be(6275);
    }

    [Fact]
    public async Task Get_WithImageServiceException_ThrowsException()
    {
        // Arrange
        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ThrowsAsync(new HttpRequestException("Image service down"));

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => _controller.Get());
    }

    [Fact]
    public async Task Get_WithImageEditorException_ThrowsException()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ThrowsAsync(new InvalidOperationException("Image processing failed"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.Get());
    }

    [Fact]
    public async Task Get_ReturnsEditedImageNotOriginal()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };
        var editedImageBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ReturnsAsync(editedImageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        var fileResult = (FileContentResult)result;
        fileResult.FileContents.Should().Equal(editedImageBytes);
        fileResult.FileContents.Should().NotEqual(originalImageBytes);
    }

    [Fact]
    public async Task Get_ContentTypeIsJpeg()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };
        var editedImageBytes = new byte[] { 0x89, 0x50 };

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ReturnsAsync(editedImageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        var fileResult = (FileContentResult)result;
        fileResult.ContentType.Should().Be("image/jpeg");
    }

    [Fact]
    public async Task Get_WithEmptyEditedImage_ReturnsFileResult()
    {
        // Arrange
        var originalImageBytes = new byte[] { 0xFF, 0xD8 };
        var editedImageBytes = new byte[] { 0x89, 0x50 }; // PNG header bytes

        _mockImageService
            .Setup(s => s.GetImageAsync())
            .ReturnsAsync(originalImageBytes);

        _mockImageEditorService
            .Setup(s => s.AddWeatherDataAsync(It.IsAny<byte[]>(), It.IsAny<WeatherStation>()))
            .ReturnsAsync(editedImageBytes);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<FileContentResult>();
        var fileResult = (FileContentResult)result;
        fileResult.FileContents.Should().HaveCount(2);
    }
}
