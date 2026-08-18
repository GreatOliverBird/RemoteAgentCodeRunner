# 🤖 RemoteAgentCodeRunner

> 💻 Execute terminal commands and monitor system information remotely via Telegram!

## 📋 Overview

RemoteAgentCodeRunner is a powerful remote agent that runs on your machine and lets you control it through a Telegram bot. Built with C# and .NET 9, it provides a seamless bridge between your Telegram chat and your terminal.

## ✨ Features

- 🆔 **Unique Machine Identification** - Persistent UUID for each installation
- 📊 **System Information Gathering**:
  - 🖥 Machine name
  - 💿 OS name and version
- ⚡ **Remote Command Execution** - Run terminal commands from Telegram
- 🤖 **Telegram Bot Integration** - Control your machine from anywhere
- 🔒 **User Authentication** - Only authorized users can access
- 🌐 **Proxy Support** - Works with VPN/proxy services
- 💾 **Persistent Configuration** - Settings saved locally

## 🚀 Getting Started

### Prerequisites

- ✅ .NET 9.0 SDK or later
- ✅ Telegram account
- ✅ A Telegram bot token (from @BotFather)
- ✅ Your Telegram user ID (from @userinfobot)

### Installation

```bash
# Clone the repository
git clone git@github.com:GreatOliverBird/RemoteAgentCodeRunner.git
cd RemoteAgentCodeRunner

# Build the project
dotnet build

# Run the agent
dotnet run
