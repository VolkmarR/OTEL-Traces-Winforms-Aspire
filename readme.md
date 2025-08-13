# OpenTelemetry WinForms Demo

This is a demonstration project showcasing the implementation of OpenTelemetry tracing in a Windows Forms application
using .NET Framework 4.7.2.

## Overview

This demo illustrates how to integrate OpenTelemetry tracing capabilities into legacy WinForms applications, enabling
tracing for better application debugging.

## Features

- **OpenTelemetry Integration**: Demonstrates how to set up OpenTelemetry tracing in .NET Framework 4.7.2
- **WinForms Application**: Shows tracing implementation in a traditional Windows Forms desktop application
- **Tracing**: Captures and exports traces for monitoring
- **Modern Observability**: Brings the Aspire Dashboard to legacy applications

## Prerequisites

- .NET Framework 4.7.2 or higher
- Visual Studio 2019 or later (for development)
- Docker (for running Aspire Dashboard)

## Running the Demo

1. Clone the repository

2. Start the Aspire Dashboard using Docker Compose:
   ```bash
   docker compose up -d
   ```

3. Open the Aspire Dashboard by opening http://localhost:18888/traces/ in your browser.

4. Run the Winforms Application and click on the button to create traces.

5. To stop the Aspire Dashboard:
   ```bash
   docker compose down
   ```
