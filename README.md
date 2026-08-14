# Perfect Number Checker

A simple .NET console application that checks whether a given number is a perfect number.

## What is a Perfect Number?

A **perfect number** is a positive integer that is equal to the sum of its proper divisors (all divisors excluding the number itself).

### Examples:
- **6** is a perfect number: 1 + 2 + 3 = 6
- **28** is a perfect number: 1 + 2 + 4 + 7 + 14 = 28
- **10** is NOT a perfect number: 1 + 2 + 5 = 8 ≠ 10

## Requirements

- .NET 10 or later
- Any terminal or command prompt

## How to Run

### Using .NET CLI:
```bash
dotnet run
```

### Using Visual Studio:
1. Open the solution in Visual Studio
2. Press `Ctrl + F5` to run without debugging (or `F5` with debugging)

## Usage

1. Run the application
2. Enter a positive integer when prompted
3. The application will display whether the number is perfect or not

### Example Output:
```
Please Enter a Number to check the Perfect Number
6
6 is a perfect number.
```

```
Please Enter a Number to check the Perfect Number
10
10 is not a perfect number.
```

## How It Works

The application:
1. Accepts a number from the user input
2. Finds all proper divisors (numbers that divide evenly, excluding the number itself)
3. Calculates the sum of all divisors
4. Compares the sum with the original number
5. Displays the result

## Perfect Numbers in Mathematics

Perfect numbers are rare. The first few perfect numbers are:
- 6
- 28
- 496
- 8,128
- 33,550,336

Euclid proved that if 2^p - 1 is prime, then 2^(p-1) × (2^p - 1) is a perfect number.

## License

This project is open source and available for educational purposes.

## Author

Created as a demonstration of number theory concepts in C#.
