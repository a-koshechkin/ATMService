# ATM Simulator

A C# console application that simulates ATM cash withdrawal operations using both greedy and dynamic programming algorithms to find optimal banknote combinations.

## 🏦 Features

- **Dual Algorithm Approach**: Implements both greedy and dynamic programming algorithms
- **Optimal Banknote Selection**: Finds the best combination of available banknotes for any withdrawal amount
- **Real-time Validation**: Checks banknote availability and quantity constraints
- **Flexible Configuration**: Easy to modify available banknotes and denominations
- **Performance Optimized**: Fast greedy algorithm with fallback to comprehensive dynamic programming

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 or later
- Visual Studio 2022 or VS Code with C# extension

### Installation

1. Clone the repository
```bash
git clone https://github.com/yourusername/ATMSimulator.git
cd ATMSimulator
```

2. Build the project
```bash
dotnet build
```

3. Run the application
```bash
dotnet run
```

## 📊 How It Works

### Algorithm Overview

The ATM Simulator uses two different approaches to find optimal banknote combinations:

1. **Greedy Algorithm** (`GetOptimalBanknoteCombinationGreedy`)
   - Starts with the highest denomination and works down
   - Very fast (O(n log n) complexity)
   - Often finds optimal solutions for typical ATM scenarios
   - Used as the primary method for performance

2. **Dynamic Programming** (`GetOptimalBanknoteCombinationDynamic`)
   - Builds a complete solution table
   - Guarantees finding the optimal combination if one exists
   - Used as fallback when greedy algorithm fails
   - More computationally intensive but comprehensive

### Key Components

- **`ATMService`**: Main service handling withdrawal logic and algorithm selection
- **`BanknoteService`**: Manages available banknotes and their quantities
- **`Banknote`**: Record representing a banknote with denomination and quantity
- **`ATMResult`**: Result wrapper for success/failure responses

## 🔧 Configuration

### Banknote Data Format
Each line in `Data/Banknotes.txt` should contain:
```
[Denomination] - [Quantity]
```

## 🏗️ Architecture

```
ATMSimulator/
├── Models/
│   ├── Banknote.cs          # Banknote data structure
│   └── ATMResult.cs         # Result wrapper
├── Services/
│   ├── ATMService.cs        # Main ATM logic
│   └── BanknoteService.cs   # Banknote management
├── Data/
│   └── Banknotes.txt        # Available banknotes
└── Program.cs               # Entry point
```

## 🧪 Testing

### Test Cases
The system handles various scenarios:
- **Valid amounts**: Normal withdrawal operations
- **Edge cases**: Very small or large amounts
- **Impossible amounts**: When no combination exists
- **Quantity constraints**: Respects available banknote quantities

### Performance Characteristics
- **Greedy Algorithm**: Typically < 1ms for most amounts
- **Dynamic Programming**: Scales with amount size, suitable for amounts up to 1 trillion
- **Memory Usage**: Optimized to avoid excessive memory consumption

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Built with .NET 8.0
- Implements classic algorithmic approaches to the coin change problem
- Designed for educational and practical ATM simulation purposes

## 📞 Support

If you have questions or suggestions, please open an issue on GitHub or contact the maintainers.

---

**Note**: This is a simulation project. For production ATM systems, additional security, validation, and error handling would be required.
