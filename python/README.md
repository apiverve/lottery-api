Lottery Numbers API
============

Lottery Numbers fetches winning lottery numbers, bonus balls, draw dates, and jackpot amounts for major games. Specify Powerball, Mega Millions, EuroMillions, or Lotto Max to receive draw results with prize totals, and on paid plans the next draw's estimate and number frequency statistics from the last 100 draws.


[![PyPI version](https://img.shields.io/pypi/v/apiverve-lotterynumbers.svg)](https://pypi.org/project/apiverve-lotterynumbers/)

This is a Python wrapper for the [Lottery Numbers API](https://apiverve.com/marketplace/lottery?utm_source=pypi&utm_medium=referral&utm_content=readme)

---

## Installation

Using `pip`:

```bash
pip install apiverve-lotterynumbers
```

Using `pip3`:

```bash
pip3 install apiverve-lotterynumbers
```

---

## Configuration

Before using the Lottery Numbers API client, you have to setup your account and obtain your API Key.
You can get it by signing up at [https://apiverve.com](https://apiverve.com?utm_source=pypi&utm_medium=referral&utm_content=readme)

---

## Quick Start

Here's a simple example to get you started quickly:

```python
from apiverve_lotterynumbers.apiClient import LotteryAPIClient

# Initialize the client with your APIVerve API key
api = LotteryAPIClient("[YOUR_API_KEY]")

query = {
    "numbers": "powerball",
    "date": "2024-01-15",
    "stats": true
}

try:
    # Make the API call
    result = api.execute(query)

    # Print the result
    print(result)
except Exception as e:
    print(f"Error: {e}")
```

---

## Usage

The Lottery Numbers API documentation is found here: [https://docs.apiverve.com/ref/lottery](https://docs.apiverve.com/ref/lottery?utm_source=pypi&utm_medium=referral&utm_content=readme).
You can find parameters, example responses, and status codes documented here.

### Setup

```python
# Import the client module
from apiverve_lotterynumbers.apiClient import LotteryAPIClient

# Initialize the client with your APIVerve API key
api = LotteryAPIClient("[YOUR_API_KEY]")
```

---

## Perform Request

Using the API client, you can perform requests to the API.

###### Define Query

```python
query = {
    "numbers": "powerball",
    "date": "2024-01-15",
    "stats": true
}
```

###### Simple Request

```python
# Make a request to the API
result = api.execute(query)

# Print the result
print(result)
```

###### Example Response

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

## Error Handling

The API client provides comprehensive error handling through the `LotteryAPIClientError` exception. Here are some examples:

### Basic Error Handling

```python
from apiverve_lotterynumbers.apiClient import LotteryAPIClient, LotteryAPIClientError

api = LotteryAPIClient("[YOUR_API_KEY]")

query = {
    "numbers": "powerball",
    "date": "2024-01-15",
    "stats": true
}

try:
    result = api.execute(query)
    print("Success!")
    print(result)
except LotteryAPIClientError as e:
    print(f"API Error: {e.message}")
    if e.status_code:
        print(f"Status Code: {e.status_code}")
    if e.response:
        print(f"Response: {e.response}")
```

### Handling Specific Error Types

```python
from apiverve_lotterynumbers.apiClient import LotteryAPIClient, LotteryAPIClientError

api = LotteryAPIClient("[YOUR_API_KEY]")

query = {
    "numbers": "powerball",
    "date": "2024-01-15",
    "stats": true
}

try:
    result = api.execute(query)

    # Check for successful response
    if result.get('status') == 'success':
        print("Request successful!")
        print(result.get('data'))
    else:
        print(f"API returned an error: {result.get('error')}")

except LotteryAPIClientError as e:
    # Handle API client errors
    if e.status_code == 401:
        print("Unauthorized: Invalid API key")
    elif e.status_code == 429:
        print("Rate limit exceeded")
    elif e.status_code >= 500:
        print("Server error - please try again later")
    else:
        print(f"API error: {e.message}")
except Exception as e:
    # Handle unexpected errors
    print(f"Unexpected error: {str(e)}")
```

### Using Context Manager (Recommended)

The client supports the context manager protocol for automatic resource cleanup:

```python
from apiverve_lotterynumbers.apiClient import LotteryAPIClient, LotteryAPIClientError

query = {
    "numbers": "powerball",
    "date": "2024-01-15",
    "stats": true
}

# Using context manager ensures proper cleanup
with LotteryAPIClient("[YOUR_API_KEY]") as api:
    try:
        result = api.execute(query)
        print(result)
    except LotteryAPIClientError as e:
        print(f"Error: {e.message}")
# Session is automatically closed here
```

---

## Advanced Features

### Debug Mode

Enable debug logging to see detailed request and response information:

```python
from apiverve_lotterynumbers.apiClient import LotteryAPIClient

# Enable debug mode
api = LotteryAPIClient("[YOUR_API_KEY]", debug=True)

query = {
    "numbers": "powerball",
    "date": "2024-01-15",
    "stats": true
}

# Debug information will be printed to console
result = api.execute(query)
```

### Manual Session Management

If you need to manually manage the session lifecycle:

```python
from apiverve_lotterynumbers.apiClient import LotteryAPIClient

api = LotteryAPIClient("[YOUR_API_KEY]")

query = {
    "numbers": "powerball",
    "date": "2024-01-15",
    "stats": true
}

try:
    result = api.execute(query)
    print(result)
finally:
    # Manually close the session when done
    api.close()
```

---

## Customer Support

Need any assistance? [Get in touch with Customer Support](https://apiverve.com/contact?utm_source=pypi&utm_medium=referral&utm_content=readme).

---

## Updates
Stay up to date by following [@apiverveHQ](https://twitter.com/apiverveHQ) on Twitter.

---

## Legal

All usage of the APIVerve website, API, and services is subject to the [APIVerve Terms of Service](https://apiverve.com/terms?utm_source=pypi&utm_medium=referral&utm_content=readme) and all legal documents and agreements.

---

## License
Licensed under the MIT License (MIT)

Copyright (&copy;) 2026 APIVerve, and EvlarSoft LLC

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
