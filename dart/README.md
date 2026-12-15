# Lottery Numbers API - Dart/Flutter Client

Lottery Numbers fetches winning lottery numbers, bonus balls, draw dates, and jackpot amounts for major games. Specify Powerball, Mega Millions, EuroMillions, or Lotto Max to receive draw results with prize totals, and on paid plans the next draw's estimate and number frequency statistics from the last 100 draws.

[![pub package](https://img.shields.io/pub/v/apiverve_lottery.svg)](https://pub.dev/packages/apiverve_lottery)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

This is the Dart/Flutter client for the [Lottery Numbers API](https://apiverve.com/marketplace/lottery?utm_source=dart&utm_medium=referral&utm_content=readme).

## Installation

Add this to your `pubspec.yaml`:

```yaml
dependencies:
  apiverve_lottery: ^1.2.8
```

Then run:

```bash
dart pub get
# or for Flutter
flutter pub get
```

## Usage

```dart
import 'package:apiverve_lottery/apiverve_lottery.dart';

void main() async {
  final client = LotteryClient('YOUR_API_KEY');

  try {
    final response = await client.execute({
      'numbers': 'powerball',
      'date': '2024-01-15',
      'stats': true
    });

    print('Status: ${response.status}');
    print('Data: ${response.data}');
  } catch (e) {
    print('Error: $e');
  }
}
```

## Response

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

## API Reference

- **API Home:** [Lottery Numbers API](https://apiverve.com/marketplace/lottery?utm_source=dart&utm_medium=referral&utm_content=readme)
- **Documentation:** [docs.apiverve.com/ref/lottery](https://docs.apiverve.com/ref/lottery?utm_source=dart&utm_medium=referral&utm_content=readme)

## Authentication

All requests require an API key. Get yours at [apiverve.com](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme).

## License

MIT License - see [LICENSE](LICENSE) for details.

---

Built with Dart for [APIVerve](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme)
