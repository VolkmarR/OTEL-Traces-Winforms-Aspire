using System;
using System.Diagnostics;
using System.Windows.Forms;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace OTEL_Traces.OpenTelemetry
{
    public static class Tracing
    {
        public static ActivitySource TelemetrySource;

        /// <summary>
        /// Initializes the OpenTelemetry Tracing and sends the data to Aspire.
        /// <remarks>
        /// The HttpProtobuf protocol is used because GRPC doesn't work with .NET Framework.
        /// Make sure to map the 4318 port in the docker-compose.yml file.
        /// </remarks>
        /// </summary>
        /// <param name="sourceName"></param>
        /// <returns></returns>
        public static TracerProvider Setup(string sourceName)
        {
            TelemetrySource = new ActivitySource(sourceName);

            return Sdk.CreateTracerProviderBuilder()
                .AddSource(sourceName)
                .AddOtlpExporter(o =>
                    {
                        o.Protocol = OtlpExportProtocol.HttpProtobuf;
                        o.Endpoint = new Uri("http://localhost:4318/v1/traces");
                    }
                )
                .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(Application.ProductName.Replace(' ', '-'),
                    serviceVersion: "1.0", autoGenerateServiceInstanceId: false))
                .Build();
        }
    }
}