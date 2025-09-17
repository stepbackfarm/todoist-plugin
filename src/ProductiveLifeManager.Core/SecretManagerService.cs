using Google.Cloud.SecretManager.V1;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Core
{
    /// <summary>
    /// Service for managing secrets in Google Cloud Secret Manager.
    /// Handles secure storage and retrieval of sensitive data like API tokens.
    /// </summary>
    public class SecretManagerService
    {
        private readonly SecretManagerServiceClient _client;
        private readonly string _projectId;

        /// <summary>
        /// Initializes a new instance of the SecretManagerService.
        /// </summary>
        /// <param name="projectId">The Google Cloud Project ID where secrets are stored.</param>
        public SecretManagerService(string projectId)
        {
            _client = SecretManagerServiceClient.Create();
            _projectId = projectId;
        }

        /// <summary>
        /// Retrieves a specific version of a secret from Google Cloud Secret Manager.
        /// </summary>
        /// <param name="secretId">The unique identifier of the secret.</param>
        /// <param name="secretVersionId">The version identifier of the secret (e.g., "latest", "1", "2").</param>
        /// <returns>The secret value as a string.</returns>
        public async Task<string> AccessSecretVersionAsync(string secretId, string secretVersionId)
        {
            var secretVersionName = new SecretVersionName(_projectId, secretId, secretVersionId);
            var result = await _client.AccessSecretVersionAsync(secretVersionName);
            return result.Payload.Data.ToStringUtf8();
        }

        /// <summary>
        /// Adds a new version of a secret to Google Cloud Secret Manager.
        /// </summary>
        /// <param name="secretId">The unique identifier of the secret.</param>
        /// <param name="payload">The secret value to store.</param>
        /// <returns>The created SecretVersion object containing metadata about the stored secret.</returns>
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
