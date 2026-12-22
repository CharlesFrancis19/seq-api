using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Seq.Api.Client;
using Seq.Api.Model;
using Seq.Api.Model.Events;
using Seq.Api.Model.LogEvents;
using Seq.Api.Model.Signals;
using Xunit;

namespace Seq.Api.Tests
{
    public class EnumDeserializationTests
    {
        [Fact]
        public async Task ADefinedEnumNameIsDeserialized()
        {
            var signal = await GetAsync<SignalEntity>("{\"Id\":\"signal-1\",\"Grouping\":\"Explicit\"}");

            Assert.Equal("signal-1", signal.Id);
            Assert.Equal(SignalGrouping.Explicit, signal.Grouping);
        }

        [Fact]
        public async Task ADefinedIntegerEnumValueIsDeserialized()
        {
            var signal = await GetAsync<SignalEntity>("{\"Grouping\":1}");

            Assert.Equal(SignalGrouping.Explicit, signal.Grouping);
        }

        [Fact]
        public async Task AMissingEnumPropertyIsAnError()
        {
            await Assert.ThrowsAsync<JsonSerializationException>(
                () => GetAsync<SignalEntity>("{\"Id\":\"signal-1\"}"));
        }

        [Fact]
        public async Task AnUndefinedIntegerEnumValueIsAnError()
        {
            await Assert.ThrowsAsync<JsonSerializationException>(
                () => GetAsync<SignalEntity>("{\"Grouping\":999}"));
        }

        [Fact]
        public async Task AnUndefinedNumericStringEnumValueIsAnError()
        {
            await Assert.ThrowsAsync<JsonSerializationException>(
                () => GetAsync<SignalEntity>("{\"Grouping\":\"999\"}"));
        }

        [Fact]
        public async Task AnUndefinedEnumNameIsAnError()
        {
            await Assert.ThrowsAsync<JsonSerializationException>(
                () => GetAsync<SignalEntity>("{\"Grouping\":\"Bogus\"}"));
        }

        [Fact]
        public async Task AMissingNullableEnumPropertyIsNotAnError()
        {
            var result = await GetAsync<EventInputResultPart>("{}");

            Assert.Null(result.MinimumLevelAccepted);
        }

        [Fact]
        public async Task ADefinedNullableEnumValueIsDeserialized()
        {
            var result = await GetAsync<EventInputResultPart>("{\"MinimumLevelAccepted\":\"Verbose\"}");

            Assert.Equal(LogEventLevel.Verbose, result.MinimumLevelAccepted);
        }

        [Fact]
        public async Task AnUndefinedNullableIntegerEnumValueIsAnError()
        {
            await Assert.ThrowsAsync<JsonSerializationException>(
                () => GetAsync<EventInputResultPart>("{\"MinimumLevelAccepted\":999}"));
        }

        static async Task<T> GetAsync<T>(string payload)
        {
            using var client = new SeqApiClient(
                "https://test.example.com",
                createHttpMessageHandler: _ => new StubHandler(payload));

            var holder = new SignalEntity
            {
                Links = new LinkCollection { ["Self"] = new Link("api/entity") }
            };

            return await client.GetAsync<T>(holder, "Self");
        }

        class StubHandler : HttpMessageHandler
        {
            readonly string _payload;

            public StubHandler(string payload) => _payload = payload;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(_payload, Encoding.UTF8, "application/json")
                });
            }
        }
    }
}
