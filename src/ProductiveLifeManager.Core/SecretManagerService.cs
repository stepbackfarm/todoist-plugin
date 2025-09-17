using Google.Cloud.SecretManager.V1;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Core
{
    public class SecretManagerService
    {
        private readonly SecretManagerServiceClient _client;
        private readonly string _projectId;

        public SecretManagerService(string projectId)
        {
            _client = SecretManagerServiceClient.Create();
            _projectId = projectId;
        }

        public async Task<string> AccessSecretVersionAsync(string secretId, string secretVersionId)
        {
            var secretVersionName = new SecretVersionName(_projectId, secretId, secretVersionId);
            var result = await _client.AccessSecretVersionAsync(secretVersionName);
            return result.Payload.Data.ToStringUtf8();
        }

        public async Task<SecretVersion> AddSecretVersionAsync(string secretId, string payload)
        {
            var secretName = new SecretName(_projectId, secretId);
            var secretPayload = new SecretPayload
            {
                Data = Google.Protobuf.ByteString.CopyFromUtf8(payload)
            };
            var result = await _client.AddSecretVersionAsync(secretName, secretPayload);
            return result;
        }
    }
}
