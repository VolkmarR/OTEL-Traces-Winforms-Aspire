using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OTEL_Traces.Database;
using OTEL_Traces.OpenTelemetry;

// ReSharper disable LocalizableElement

namespace OTEL_Traces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            using (var _ = Tracing.TelemetrySource.StartActivity())
            {
                InitializeComponent();
            }
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            var query = new Query();
            if (!int.TryParse(CountInput.Text, out var userCount))
            {
                MessageBox.Show("Invalid count");
                return;
            }

            // Start a new activity. The query component will automatically create a child activity for each query when an activity is active.
            using (var _ = Tracing.TelemetrySource.StartActivity())
            {
                for (var i = 0; i < userCount; i++)
                    query.Execute($"Select * from Users where Id = {i}");
            }

            MessageBox.Show("OK");
        }
    }
}