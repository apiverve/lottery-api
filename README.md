# [Lottery Numbers API](https://apiverve.com/marketplace/lottery?utm_source&#x3D;github&amp;utm_medium&#x3D;referral&amp;utm_content&#x3D;readme)

Lottery Numbers fetches winning lottery numbers, bonus balls, draw dates, and jackpot amounts for major games. Specify Powerball, Mega Millions, EuroMillions, or Lotto Max to receive draw results with prize totals, and on paid plans the next draw&#x27;s estimate and number frequency statistics from the last 100 draws.

The Lottery Numbers API provides a simple, reliable way to integrate lottery numbers functionality into your applications. Built for developers who need production-ready lottery numbers capabilities without the complexity of building from scratch.

**[View API Details →](https://apiverve.com/marketplace/lottery?utm_source&#x3D;github&amp;utm_medium&#x3D;referral&amp;utm_content&#x3D;readme)**

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![API Status](https://img.shields.io/badge/Status-Active-green.svg)](https://apiverve.com/marketplace/lottery?utm_source&#x3D;github&amp;utm_medium&#x3D;referral&amp;utm_content&#x3D;readme)
[![Method](https://img.shields.io/badge/Method-GET-blue.svg)](#)
[![Platform](https://img.shields.io/badge/Platform-Multi--Platform-orange.svg)](#installation)

**Available on:**
[![npm](https://img.shields.io/badge/npm-CB3837?style=flat&logo=npm&logoColor=white)](https://www.npmjs.com/package/@apiverve/lottery)
[![NuGet](https://img.shields.io/badge/NuGet-004880?style=flat&logo=nuget&logoColor=white)](https://www.nuget.org/packages/APIVerve.API.LotteryNumbers)
[![PyPI](https://img.shields.io/badge/PyPI-3776AB?style=flat&logo=python&logoColor=white)](https://pypi.org/project/apiverve-lottery/)
[![RubyGems](https://img.shields.io/badge/RubyGems-E9573F?style=flat&logo=rubygems&logoColor=white)](https://rubygems.org/gems/apiverve_lottery)
[![Packagist](https://img.shields.io/badge/Packagist-F28D1A?style=flat&logo=packagist&logoColor=white)](https://packagist.org/packages/apiverve/lottery)
[![Go](https://img.shields.io/badge/Go-00ADD8?style=flat&logo=go&logoColor=white)](#-go)
[![Dart](https://img.shields.io/badge/Dart-0175C2?style=flat&logo=dart&logoColor=white)](https://pub.dev/packages/apiverve_lottery)
[![JitPack](https://img.shields.io/badge/JitPack-2E7D32?style=flat&logo=android&logoColor=white)](#-android-jitpack)

---

## Quick Start

### Using JavaScript

```javascript
async function callLotteryNumbersAPI() {
    try {
        const params = new URLSearchParams({
            numbers: 'powerball'
        });

        const response = await fetch(`https://api.apiverve.com/v1/lottery?${params}`, {
            method: 'GET',
            headers: {
                'x-api-key': 'YOUR_API_KEY_HERE'
            }
        });

        const data = await response.json();
        console.log(data);
    } catch (error) {
        console.error('Error:', error);
    }
}

callLotteryNumbersAPI();
```

### Using cURL

```bash
curl -X GET "https://api.apiverve.com/v1/lottery?numbers=powerball" \
  -H "x-api-key: YOUR_API_KEY_HERE"
```

**Get your API key:** [https://apiverve.com](https://apiverve.com)

**📁 For more examples, see the [examples folder](./examples/)**

---

## Installation

Choose your preferred programming language:

### 📦 NPM (JavaScript/Node.js)

```bash
npm install @apiverve/lottery
```

[**View NPM Package →**](https://www.npmjs.com/package/@apiverve/lottery) | [**Package Code →**](./npm/)

---

### 🔷 NuGet (.NET/C#)

```bash
dotnet add package APIVerve.API.LotteryNumbers
```

[**View NuGet Package →**](https://www.nuget.org/packages/APIVerve.API.LotteryNumbers) | [**Package Code →**](./nuget/)

---

### 🐍 Python (PyPI)

```bash
pip install apiverve-lottery
```

[**View PyPI Package →**](https://pypi.org/project/apiverve-lottery/) | [**Package Code →**](./python/)

---

### 💎 Ruby (RubyGems)

```bash
gem install apiverve_lottery
```

[**View RubyGems Package →**](https://rubygems.org/gems/apiverve_lottery) | [**Package Code →**](./ruby/)

---

### 🐘 PHP (Packagist)

```bash
composer require apiverve/lottery
```

[**View Packagist Package →**](https://packagist.org/packages/apiverve/lottery) | [**Package Code →**](./php/)

---

### 🎯 Dart (pub.dev)

```bash
dart pub add apiverve_lottery
```

[**View pub.dev Package →**](https://pub.dev/packages/apiverve_lottery) | [**Package Code →**](./dart/)

---

### 🤖 Android (JitPack)

```gradle
implementation 'com.github.apiverve:lottery-api:1.0.0'
```

[**Package Code →**](./android/)

---

### 🐹 Go

```bash
go get github.com/apiverve/lottery-api/go
```

[**Package Code →**](./go/)

---

## Why Use This API?

| Feature | Benefit |
|---------|---------|
| **Multi-language SDKs** | Native packages for JavaScript, Python, C#, Go, and Android |
| **Simple Integration** | Single API key authentication, consistent response format |
| **Production Ready** | 99.9% uptime SLA, served from 24 global regions |
| **Comprehensive Docs** | Full examples, OpenAPI spec, and dedicated support |

---

## Documentation

- 🏠 **API Home:** [Lottery Numbers API](https://apiverve.com/marketplace/lottery?utm_source&#x3D;github&amp;utm_medium&#x3D;referral&amp;utm_content&#x3D;readme)
- 📚 **API Reference:** [docs.apiverve.com/ref/lottery](https://docs.apiverve.com/ref/lottery)
- 📖 **OpenAPI Spec:** [openapi.yaml](./openapi.yaml)
- 💡 **Examples:** [examples/](./examples/)

---

## What Can You Build?

The Lottery Numbers API is commonly used for:

- **Web Applications** - Add lottery numbers features to your frontend or backend
- **Mobile Apps** - Native SDKs for Android development
- **Automation** - Integrate with n8n, Zapier, or custom workflows
- **SaaS Products** - Enhance your product with lottery numbers capabilities
- **Data Pipelines** - Process and analyze data at scale

---

## API Reference

### Authentication
All requests require an API key in the header:
```
x-api-key: YOUR_API_KEY_HERE
```

Get your API key: [https://apiverve.com](https://apiverve.com)

### Response Format

Every APIVerve endpoint returns the same envelope — check `status`, then read `data`:

```json
{
  "status": "ok",
  "error": null,
  "data": { ... }
}
```

### Example Response

A real response from the Lottery Numbers API:

```json
{
  "status": "ok",
  "error": null,
  "data": {
    "drawDate": "2026-12-07",
    "jackpot": "$113 Million",
    "multiplier": 3,
    "nextDraw": {
      "cashValue": "$53 Million",
      "cashValueValue": 53000000,
      "drawDate": "2026-12-09",
      "jackpot": "$126 Million",
      "jackpotValue": 126000000,
      "jackpotFormatted": "$126 Million"
    },
    "numbers": [
      3,
      6,
      19,
      60,
      69,
      19
    ],
    "powerball": 19,
    "lotteryType": "powerball",
    "jackpotValue": 113000000,
    "jackpotFormatted": "$113 Million",
    "stats": {
      "drawsAnalyzed": 100,
      "since": "2026-04-15",
      "hotNumbers": [
        {
          "number": 44,
          "timesDrawn": 14
        },
        {
          "number": 3,
          "timesDrawn": 12
        },
        {
          "number": 4,
          "timesDrawn": 11
        },
        {
          "number": 14,
          "timesDrawn": 10
        },
        {
          "number": 16,
          "timesDrawn": 10
        }
      ],
      "coldNumbers": [
        {
          "number": 11,
          "timesDrawn": 3
        },
        {
          "number": 20,
          "timesDrawn": 3
        },
        {
          "number": 22,
          "timesDrawn": 3
        },
        {
          "number": 62,
          "timesDrawn": 3
        },
        {
          "number": 7,
          "timesDrawn": 4
        }
      ],
      "hotBonusNumbers": [
        {
          "number": 14,
          "timesDrawn": 7
        },
        {
          "number": 3,
          "timesDrawn": 6
        },
        {
          "number": 12,
          "timesDrawn": 6
        }
      ],
      "drawNumbers": [
        {
          "number": 3,
          "timesDrawn": 12,
          "drawsSinceLast": 1
        },
        {
          "number": 6,
          "timesDrawn": 6,
          "drawsSinceLast": 29
        },
        {
          "number": 19,
          "timesDrawn": 7,
          "drawsSinceLast": 19
        },
        {
          "number": 60,
          "timesDrawn": 8,
          "drawsSinceLast": 9
        },
        {
          "number": 69,
          "timesDrawn": 6,
          "drawsSinceLast": 9
        }
      ]
    }
  }
}
```

---

## Support & Community

- 🏠 **API Home**: [Lottery Numbers API](https://apiverve.com/marketplace/lottery?utm_source&#x3D;github&amp;utm_medium&#x3D;referral&amp;utm_content&#x3D;readme)
- 💬 **Support**: [https://apiverve.com/contact](https://apiverve.com/contact)
- 🐛 **Issues**: [GitHub Issues](../../issues)
- 📖 **Documentation**: [https://docs.apiverve.com](https://docs.apiverve.com)
- 🌐 **Website**: [https://apiverve.com](https://apiverve.com)

---

## Contributing

We welcome contributions! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

---

## Security

For security concerns, please review our [Security Policy](SECURITY.md).

---

## License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

---

## Acknowledgments

Built with ❤️ by [APIVerve](https://apiverve.com)

Copyright © 2026 APIVerve. All rights reserved.
