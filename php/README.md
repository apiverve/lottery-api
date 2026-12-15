# Lottery Numbers API - PHP Package

Lottery Numbers fetches winning lottery numbers, bonus balls, draw dates, and jackpot amounts for major games. Specify Powerball, Mega Millions, EuroMillions, or Lotto Max to receive draw results with prize totals, and on paid plans the next draw's estimate and number frequency statistics from the last 100 draws.

## Installation

Install via Composer:

```bash
composer require apiverve/lottery
```

## Getting Started

Get your API key at [APIVerve](https://apiverve.com)

### Basic Usage

```php
<?php

require_once 'vendor/autoload.php';

use APIVerve\Lottery\Client;

// Initialize the client
$client = new Client('YOUR_API_KEY');

// Make a request
$response = $client->execute([
    'numbers' => 'powerball',
    'date' => '2024-01-15',
    'stats' => true
]);

// Print the response
print_r($response);
```


### Error Handling

```php
use APIVerve\Lottery\Client;
use APIVerve\Lottery\Exceptions\APIException;
use APIVerve\Lottery\Exceptions\ValidationException;

try {
    $response = $client->execute(['numbers' => 'powerball', 'date' => '2024-01-15', 'stats' => true]);
    print_r($response['data']);
} catch (ValidationException $e) {
    echo "Validation error: " . implode(', ', $e->getErrors());
} catch (APIException $e) {
    echo "API error: " . $e->getMessage();
    echo "Status code: " . $e->getStatusCode();
}
```

### Debug Mode

```php
// Enable debug logging
$client = new Client(
    apiKey: 'YOUR_API_KEY',
    debug: true
);
```

## Example Response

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

## Requirements

- PHP 7.4 or higher
- Guzzle HTTP client

## Documentation

For more information, visit the [API Documentation](https://docs.apiverve.com/ref/lottery?utm_source=packagist&utm_medium=referral&utm_content=readme).

## Support

- Website: [https://apiverve.com/marketplace/lottery?utm_source=php&utm_medium=referral&utm_content=readme](https://apiverve.com/marketplace/lottery?utm_source=php&utm_medium=referral&utm_content=readme)
- Email: hello@apiverve.com

## License

This package is available under the [MIT License](LICENSE).
