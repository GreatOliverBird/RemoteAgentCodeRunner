# RemoteAgentCodeRunner

A remote agent console application that runs on target machines to provide system information and execute terminal commands remotely.

## Overview

RemoteAgentCodeRunner is a lightweight agent that:
- Generates a unique identifier (UUID) for each machine
- Collects and displays system information
- Executes terminal commands on the host machine
- Persists configuration across restarts

## Features

- **Unique Machine Identification**: Each installation gets a persistent UUID
- **System Information Gathering**: 
  - Machine name
  - OS name and version
- **Command Execution**: Run terminal commands and capture output
- **Cross-Platform**: Works on Windows, Linux, and macOS
- **Persistent Configuration**: UUID and settings are saved locally

## Requirements

- .NET 9.0 SDK or later
- Supported Operating Systems:
  - Windows 10/11
  - Linux (most distributions)
  - macOS 10.15+

## Installation

### From Source

1. Clone the repository:
```bash
git clone git@github.com:GreatOliverBird/RemoteAgentCodeRunner.git
cd RemoteAgentCodeRunner
