# POrigins Server

<p align="center">
  <a href="https://github.com/OpenCoreMMO/OpenCoreMMO">
    <img src="https://img.shields.io/badge/Based%20on-OpenCoreMO-blue?style=for-the-badge&logo=github" alt="OpenCoreMO"/>
  </a>
  <a href="#">
    <img src="https://img.shields.io/badge/.NET-9.0-purple?style=for-the-badge&logo=dotnet" alt=".NET 9.0"/>
  </a>
  <a href="#">
    <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp" alt="C#"/>
  </a>
  <a href="LICENSE">
    <img src="https://img.shields.io/badge/License-GPL--3.0-red?style=for-the-badge" alt="License"/>
  </a>
</p>

## Description

A robust server base for a themed online RPG, drawing deep inspiration from Tibia mechanics and gameplay. Developed entirely in C#, it features a proprietary engine tailored for high performance and flexibility. The system faithfully replicates all core features currently available in Tibia.

## Architecture

### Project Structure

```
src/
├── ApplicationServer/           # Main server application
│   └── PoriginsServer.Server/   # Primary server implementation
├── NetworkingServer/            # Network communication layer
│   ├── PoriginsServer.Networking/        # Core networking
│   ├── PoriginsServer.Networking.Packets/ # Packet definitions
│   └── PoriginsServer.Networking.Handlers/ # Packet handlers
├── Database/                    # Data persistence layer
│   └── PoriginsServer.Data/     # Entity Framework models
└── Standalone/                  # Standalone utilities

data/                           # Game content and scripts
├── scripts/                    # LuaJIT game scripts
├── world/                      # World map data
└── XML/                       # Configuration files
```

## Development Setup

### Prerequisites

- **.NET 9.0 SDK**
- **Visual Studio 2022** or **JetBrains Rider**
- **PostgreSQL** or **SQLite**

### Building

```bash
# Restore NuGet packages
dotnet restore src/POrigins.sln

# Build the solution
dotnet build src/POrigins.sln --configuration Release

# Run the server
dotnet run --project src/Standalone
```
## Credits

### Core Foundation
- **[OpenCoreMO](https://github.com/OpenCoreMMO/OpenCoreMMO)** by [Caio Vidal](https://github.com/caiovidal) - The robust foundation that powers this server

### System Implementation References
- **[Canary](https://github.com/opentibiabr/canary)** - Reference implementation for systems not available in OpenCoreMO
- **[ForgottenServer](https://github.com/otland/forgottenserver)** - Additional system implementations and features

### Customization
- **Pokedashpota** by **Pota** - Original themed customization

## License

This project is licensed under the **GNU General Public License v3.0** - see the [LICENSE](LICENSE) file for details.
