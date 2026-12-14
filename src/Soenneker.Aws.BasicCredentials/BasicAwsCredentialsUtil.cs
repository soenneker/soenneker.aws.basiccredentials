using Amazon.Runtime;
using Microsoft.Extensions.Configuration;
using Soenneker.Aws.BasicCredentials.Abstract;
using Soenneker.Extensions.Configuration;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Aws.BasicCredentials;

/// <inheritdoc cref="IBasicAwsCredentialsUtil"/>
public sealed class BasicAwsCredentialsUtil : IBasicAwsCredentialsUtil
{
    private readonly AsyncSingleton<BasicAWSCredentials> _client;
    private readonly IConfiguration _configuration;

    public BasicAwsCredentialsUtil(IConfiguration configuration)
    {
        _configuration = configuration;
        _client = new AsyncSingleton<BasicAWSCredentials>(this,
            static (state, _) => new ValueTask<BasicAWSCredentials>(((BasicAwsCredentialsUtil)state).CreateCredentials()));
    }

    private BasicAWSCredentials CreateCredentials()
    {
        var accessKey = _configuration.GetStringStrict("Aws:AccessKey");
        var secretKey = _configuration.GetStringStrict("Aws:SecretKey");

        return new BasicAWSCredentials(accessKey, secretKey);
    }

    public BasicAWSCredentials GetSync(CancellationToken cancellationToken = default)
    {
        return _client.GetSync(cancellationToken);
    }

    public ValueTask<BasicAWSCredentials> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    /// <summary>
    /// Releases resources used by the current instance.
    /// </summary>
    public void Dispose()
    {
        _client.Dispose();
    }

    /// <summary>
    /// Asynchronously releases resources used by the current instance.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}