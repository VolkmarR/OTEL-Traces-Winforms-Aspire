using System;
using System.Diagnostics;
using System.Threading;
using OTEL_Traces.OpenTelemetry;

namespace OTEL_Traces.Database
{
    public class Query
    {
        public void Execute(string sql)
        {
            Activity activity = null;
            try
            {
                // Start a new activity when a currently active activity exists. 
                if (Activity.Current != null)
                    activity = Tracing.TelemetrySource.StartActivity();

                activity?.SetTag("custom.sql", sql);
                var delay = new Random().Next(80) + 20;
                activity?.SetTag("custom.execution-time", delay);
                Thread.Sleep(delay);
            }
            finally
            {
                activity?.Dispose();
            }
        }
    }
}