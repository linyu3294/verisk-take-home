## Submission Details

- Your Name: Yu Lin 
- Date Taking Test: 09/24/2025
- Start Time: 9:14 AM EST
- Finish Time:
- Any Comments You Wish to Make:

---

## How to Run

### Build
```bash
dotnet build
```

### Exercise 1 (Countdown)
```bash
# Main example
dotnet run --project Exercise1_BackwardsCounter -- 25 5
# Output: 25 20 15 10 5
```

### Exercise 2 (Multithreading)
```bash
# Process numbers
dotnet run --project Exercise2_MultiThreading -- Data/numbers.txt Data/output.txt
# Reads: 2,4,6,8 → Writes: 4,16,36,64
```

### Tests
```bash
dotnet test
```

---

## Project Structure
```
VeriskTakeHome.sln                          # Main solution file
├── Exercise1_BackwardsCounter/             # Exercise 1: Countdown program
├── Exercise2_MultiThreading/               # Exercise 2: Async file processing  
├── Exercise2_MultiThreading.Tests/         # Unit tests for Exercise 2
└── Data/                                   # Test data files
    ├── numbers.txt                         # Input: 2,4,6,8
    └── output.txt                          # Output: 4,16,36,64
```