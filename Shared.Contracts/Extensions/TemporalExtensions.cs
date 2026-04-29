using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.Attributes;
using Temporalio.Client;
using Temporalio.Extensions.Hosting;
using Temporalio.Extensions.OpenTelemetry;
using Temporalio.Workflows;

namespace Shared.Contracts.Extensions;

public static class TemporalExtensions
{
    extension(IServiceCollection services)
    {
        public void RegisterTemporalWithWorkflowsAndWorkers(IConfiguration configuration)
        {
            services.AddTemporalClient(configuration);
            services.RegisterWorkflowsAndWorkers();
        }

        private void AddTemporalClient(IConfiguration configuration)
        {
            var temporalOptions = configuration.GetSection(nameof(TemporalOptions)).Get<TemporalOptions>() ?? new TemporalOptions();
            TlsOptions tlsOptions = null;
            if (temporalOptions.UseTls)
            {
                if (!File.Exists(temporalOptions.CaCertPem) || !File.Exists(temporalOptions.CaCertPem) ||
                    !File.Exists(temporalOptions.CaCertPem))
                    throw new Exception(
                        "The TLS is enabled for the Temporal, but all required certificate files are not found. Make sure the file paths for CA certificate, client certificate and client private key are correct.");

                tlsOptions = new TlsOptions
                {
                    ServerRootCACert = File.ReadAllBytes(temporalOptions.CaCertPem),
                    ClientCert = File.ReadAllBytes(temporalOptions.ClientCertPem),
                    ClientPrivateKey = File.ReadAllBytes(temporalOptions.ClientKeyPem),
                    Domain = string.IsNullOrEmpty(temporalOptions.ServerName) ? null : temporalOptions.ServerName,
                };
            }

            services.AddTemporalClient(options =>
            {
                options.TargetHost = temporalOptions.Host;
                options.Namespace = temporalOptions.Namespace;

                if (temporalOptions.UseTls)
                    options.Tls = tlsOptions;

                options.Interceptors = [new TracingInterceptor()];
            });
        }

        private void RegisterWorkflowsAndWorkers()
        {
            Assembly[] assemblies = [Assembly.GetEntryAssembly()];
            var allTemporalClassTypes = assemblies
                .SelectMany(a => a.GetTypes())
                .Where(t => t is { IsClass: true, IsAbstract: false } && t.GetCustomAttribute<TemporalTaskQueueAttribute>() != null)
                .ToArray();

            var typesByTaskQueue = allTemporalClassTypes
                .GroupBy(t => t.GetCustomAttribute<TemporalTaskQueueAttribute>()!.Name);

            foreach (var group in typesByTaskQueue)
            {
                var queueName = group.Key;
                var worker = services.AddHostedTemporalWorker(queueName);

                foreach (var type in group)
                {
                    var workflowAttribute = type.GetCustomAttribute<WorkflowAttribute>();
                    if (workflowAttribute != null)
                        worker.AddWorkflow(type);
                    else
                        worker.AddScopedActivities(type);
                }
            }
        }
    }
}