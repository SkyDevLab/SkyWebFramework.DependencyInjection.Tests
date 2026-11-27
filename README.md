# 🧪 SkyWebFramework.DependencyInjection.Tests

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![GitHub Repository](https://img.shields.io/badge/GitHub-SkyWebFramework.DependencyInjection.Tests-181717?style=flat-square&logo=github)](https://github.com/SkyDevLab/SkyWebFramework.DependencyInjection.Tests)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/SkyDevLab/SkyWebFramework.DependencyInjection.Tests/blob/main/LICENSE.txt)

Standalone xUnit test suite for [SkyWebFramework.DependencyInjection](https://github.com/SkyDevLab/SkyWebFramework.DependencyInjection).

## 📦 Prerequisites

Clone both repositories side-by-side in the same parent directory:

```bash
git clone https://github.com/SkyDevLab/SkyWebFramework.DependencyInjection.git
git clone https://github.com/SkyDevLab/SkyWebFramework.DependencyInjection.Tests.git
```

## 🚀 Running Tests

```bash
cd SkyWebFramework.DependencyInjection.Tests
dotnet test
```

## ✅ What's Tested

- Attribute-based service registration (`[Singleton]`, `[Scoped]`, `[Transient]`)
- Assembly scanning via `AddEasyServicesFromAssembly`
- Service lifetime verification across scopes
- Container validation via `ValidateEasyServices`

## 📄 License

This project is licensed under the MIT License — see [LICENSE.txt](LICENSE.txt) for details.
