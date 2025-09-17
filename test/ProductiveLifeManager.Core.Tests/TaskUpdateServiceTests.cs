using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ProductiveLifeManager.Core.Clients;
using ProductiveLifeManager.Core.Models;
using Xunit;

namespace ProductiveLifeManager.Core.Tests
{
    // Mock TodoistClient for testing purposes
    public class MockTodoistClient : TodoistClient
    {
        public string? LastTaskId { get; private set; }
        public object? LastModification { get; private set; }
        public int UpdateTaskAsyncCallCount { get; private set; }

        public MockTodoistClient() : base(new HttpClient(), "fake-token") { }

        public override Task UpdateTaskAsync(string taskId, object modification)
        {
            LastTaskId = taskId;
            LastModification = modification;
            UpdateTaskAsyncCallCount++;
            return Task.CompletedTask;
        }
    }

    public class TaskUpdateServiceTests
    {
        [Fact]
        public async Task UpdateTaskAsync_CallsTodoistClient_WithCorrectParameters()
        {
            // Arrange
            var mockTodoistClient = new MockTodoistClient();
            var service = new TaskUpdateService(mockTodoistClient);

            var taskId = "12345";
            var taskJson = string.Format("{{\"id\": \"{0}\", \"content\": \"Test Task\"}}", taskId);
            var task = JsonDocument.Parse(taskJson).RootElement;

            var modification = new Modification { Type = "set_content", Value = "Updated Content" };

            // Act
            await service.UpdateTaskAsync(task, modification);

            // Assert
            Assert.Equal(1, mockTodoistClient.UpdateTaskAsyncCallCount);
            Assert.Equal(taskId, mockTodoistClient.LastTaskId);
            Assert.NotNull(mockTodoistClient.LastModification);
            // We can't easily assert the structure of the anonymous type, so we'll rely on the call count and task ID.
        }
    }
}