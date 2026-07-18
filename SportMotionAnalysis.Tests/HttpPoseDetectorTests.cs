using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Moq.Protected;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Services;
using Xunit;

namespace SportMotionAnalysis.Tests;

public class HttpPoseDetectorTests
{
    private const string BaseAddress = "http://127.0.0.1:8000";

    private HttpClient CreateMockClient(Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync((HttpRequestMessage req, CancellationToken _) => responder(req));

        return new HttpClient(handlerMock.Object)
        {
            BaseAddress = new Uri(BaseAddress)
        };
    }

    private HttpPoseDetector CreateDetector(HttpClient client)
    {
        var factoryMock = new Mock<IHttpClientFactory>();
        factoryMock.Setup(f => f.CreateClient("PoseServer")).Returns(client);
        return new HttpPoseDetector(factoryMock.Object);
    }

    [Fact]
    public async Task AnalyzeFrameAsync_ReturnsValidPoseResult_WhenServerReturnsValidJson()
    {
        var json = """
        {
            "landmarks": [
                {"x":0.5,"y":0.5,"z":0.1,"visibility":0.99}
            ],
            "angles": {"knee_left":170.5},
            "score":95.0,
            "frame_stats": {"knee_left": {"angle":170.5,"velocity":1.2,"deviation":0.5}}
        }
        """;
        var client = CreateMockClient(req =>
        {
            if (req.RequestUri!.AbsolutePath == "/health")
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{}", Encoding.UTF8, "application/json")
                };
            }

            if (req.RequestUri!.AbsolutePath == "/analyze/frame")
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });
        var detector = CreateDetector(client);

        var result = await detector.AnalyzeFrameAsync(new byte[] { 1, 2, 3 });
        Assert.NotNull(result);
        Assert.True(result.PersonDetected);
        Assert.Single(result.Landmarks);
        Assert.Equal(0.5f, result.Landmarks[0].X);
        Assert.Equal(170.5f, result.JointAngles["knee_left"]);
        Assert.Equal(95.0f, result.Score);
    }

    [Fact]
    public async Task CheckHealthAsync_ReturnsTrue_WhenServerHealthy()
    {
        var client = CreateMockClient(req => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        });
        var detector = CreateDetector(client);
        var health = await detector.CheckHealthAsync();
        Assert.True(health);
        Assert.True(detector.IsConnected);
    }

    [Fact]
    public async Task GetVersionAsync_ReturnsVersion_WhenServerProvidesVersion()
    {
        var client = CreateMockClient(req => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"mediapipe_version\":\"0.10.5\"}", Encoding.UTF8, "application/json")
        });
        var detector = CreateDetector(client);
        var version = await detector.GetVersionAsync();
        Assert.Equal("0.10.5", version);
    }

    [Fact]
    public async Task StartSessionAsync_ReturnsTrue_OnSuccess()
    {
        var client = CreateMockClient(req =>
        {
            if (req.RequestUri!.AbsolutePath == "/health")
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{}", Encoding.UTF8, "application/json")
                };
            }

            if (req.RequestUri!.AbsolutePath == "/session/start")
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{}", Encoding.UTF8, "application/json")
                };
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });
        var detector = CreateDetector(client);

        await detector.CheckHealthAsync();

        var started = await detector.StartSessionAsync(1);
        Assert.True(started);
    }
}
