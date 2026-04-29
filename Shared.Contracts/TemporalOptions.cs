namespace Shared.Contracts;

public class TemporalOptions
{
    private const bool RunInLocalMachine = true;

    /// <summary>
    /// The host of Temporal server to connect to.
    /// </summary>
    public string Host { get; set; } = RunInLocalMachine ? "localhost:7233" : "test-cbs-temporal-grpc.alif.tj:443";

    /// <summary>
    /// Indicates whether to use TLS to connect to Temporal server.
    /// </summary>
    public bool UseTls { get; set; }

    /// <summary>
    /// The namespace of Temporal to connect to. Temporal server can have multiple namespaces which are completely isolated from each other.
    /// </summary>
    public string Namespace { get; set; } = "default";

    /// <summary>
    /// PEM content of the CA certificate used to verify the Temporal server's certificate. Required when UseTls is true.
    /// </summary>
    public string CaCertPem { get; set; }

    /// <summary>
    /// PEM content of the client certificate presented to the Temporal server for mTLS. Required when UseTls is true.
    /// </summary>
    public string ClientCertPem { get; set; }

    /// <summary>
    /// PEM content of the client private key matching ClientCertPem. Required when UseTls is true.
    /// </summary>
    public string ClientKeyPem { get; set; }

    /// <summary>
    /// Override the TLS server name used for certificate verification.
    /// Required when the connection address (e.g. test-cbs-temporal-grpc.alif.tj) differs from the CN/SAN in the server certificate.
    /// </summary>
    public string ServerName { get; set; }
}