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

### Exercise 3 (REST API)
```bash
# Traditional ASP.NET Core Web API (runs on localhost:5100)
dotnet run --project Exercise3_RestApi

# AWS Lambda version
dotnet run --project Exercise3_LambdaApi/src/Exercise3_LambdaApi
```

**API Endpoints:**
- `GET /api/products` - Returns all products
- `GET /api/products/{id}` - Returns a specific product  
- `POST /api/products` - Adds a new product
- `PUT /api/products/{id}` - Updates a product
- `DELETE /api/products/{id}` - Deletes a product

**AWS Deployment:**
See `terraform/` directory for Infrastructure as Code deployment to AWS Lambda + API Gateway + DynamoDB.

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
├── Exercise3_RestApi/                      # Exercise 3: Traditional ASP.NET Core Web API
├── Exercise3_LambdaApi/                    # Exercise 3: AWS Lambda version
├── terraform/                              # Infrastructure as Code for AWS deployment
└── Data/                                   # Test data files & documentation
    ├── numbers.txt                         # Input: 2,4,6,8
    ├── output.txt                          # Output: 4,16,36,64
    ├── AWS_Migration_Plan.md               # Microservices migration plan
    └── AWS_Migration_Plan.docx             # Migration plan (Word document)
```

## Technical Notes

### Solution File Structure
The `VeriskTakeHome.sln` contains automatically generated configurations:

**Project Entries** (created by `dotnet sln add`):
```
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Exercise1_BackwardsCounter", 
"Exercise1_BackwardsCounter\Exercise1_BackwardsCounter.csproj", "{GUID}"
```

**Build Configurations** (auto-generated for each project):
```
{PROJECT-GUID}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
{PROJECT-GUID}.Debug|Any CPU.Build.0 = Debug|Any CPU
{PROJECT-GUID}.Release|Any CPU.ActiveCfg = Release|Any CPU  
{PROJECT-GUID}.Release|Any CPU.Build.0 = Release|Any CPU
```

### How Files Were Created
1. **Solution**: `dotnet new sln -n VeriskTakeHome`
2. **Projects**: `dotnet new console/xunit -n ProjectName`
3. **Add to Solution**: `dotnet sln add ProjectPath.csproj` (generates GUIDs & configurations)
4. **Dependencies**: `dotnet add reference` (for test projects)

### File Generation Timeline
- `.sln` file: Created empty, populated when projects added
- Project GUIDs: Generated automatically by `dotnet sln add`
- Build configurations: Auto-created for Debug/Release on Any CPU
- `.csproj` files: Created by `dotnet new` with framework targeting

These configurations enable Visual Studio integration and solution-wide build operations.