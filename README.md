# NeoCalc

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![OutSystems ODC](https://img.shields.io/badge/OutSystems-ODC-EA1D2C)](https://www.outsystems.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.txt)

**NeoCalc** is an [OutSystems Developer Cloud (ODC)](https://www.outsystems.com/) External Library that brings dynamic expression evaluation to OutSystems applications.

It wraps the [NCalc](https://github.com/ncalc/ncalc) expression evaluator and exposes a simple OutSystems-friendly API for:

- Evaluating mathematical and logical expressions at runtime
- Validating expressions before execution
- Supplying typed parameters from OutSystems
- Returning evaluation results as Text
- Handling invalid expressions without forcing consumers to deal directly with the underlying .NET library

NeoCalc is useful when application rules, formulas, conditions, scores, calculations, or other expressions need to be defined dynamically instead of being hard-coded into application logic.

---

## Features

- 🧮 **Dynamic expression evaluation** using NCalc
- ✅ **Expression validation** before execution
- 🔢 **Typed parameters** for Text, Integer, Decimal, Boolean, and Date Time values
- 🔌 **Designed for OutSystems ODC** using the External Libraries SDK
- 🛡️ **Error-safe API** with success flags and error messages
- 🧪 **Unit-tested core evaluation**
- 📄 **MIT licensed**

---

## Requirements

The current project targets:

- **.NET 10.0**
- **OutSystems.ExternalLibraries.SDK 1.5.0**
- **NCalcSync 7.0.0**

To build the project locally, install a compatible [.NET SDK](https://dotnet.microsoft.com/download).

---

## Exposed OutSystems Actions

NeoCalc exposes two actions through its `INeoCalc` interface.

### `Evaluate`

Evaluates an expression and returns its result as Text.

| Parameter | Direction | Type | Description |
|---|---|---|---|
| `Expression` | Input | Text | Expression to evaluate |
| `Parameters` | Input | List of `Parameter` | Optional values used by the expression |
| `Result` | Output | Text | Evaluation result converted to Text |
| `Success` | Output | Boolean | `True` when the expression was evaluated successfully |
| `ErrorMessage` | Output | Text | Error details when validation or evaluation fails |

### `IsValid`

Checks whether an expression can be parsed successfully.

| Parameter | Direction | Type | Description |
|---|---|---|---|
| `Expression` | Input | Text | Expression to validate |
| `Parameters` | Input | List of `Parameter` | Optional values associated with the expression |
| `IsValid` | Output | Boolean | `True` when the expression is valid |
| `ErrorMessage` | Output | Text | Validation error details, when applicable |

---

## Parameter Structure

Expressions can receive values through the `Parameter` structure.

| Field | Type | Description |
|---|---|---|
| `Name` | Text | Parameter name used by the expression |
| `Type` | Text | Parameter type |
| `TextValue` | Text | Value used when `Type = "TEXT"` |
| `LongIntegerValue` | Long Integer | Value used when `Type = "INTEGER"` |
| `DoubleValue` | Decimal | Value used when `Type = "DECIMAL"` |
| `BooleanValue` | Boolean | Value used when `Type = "BOOLEAN"` |
| `DateTimeValue` | Date Time | Value used when `Type = "DATETIME"` |

### Supported parameter types

The `Type` field currently accepts these values:

```text
TEXT
INTEGER
DECIMAL
BOOLEAN
DATETIME
```

> **Important:** Type matching is currently case-sensitive. Use the uppercase values shown above.

---

## Usage Examples

NeoCalc uses NCalc expression syntax.

### Simple calculation

Expression:

```text
2 + 2
```

Result:

```text
4
```

---

### Calculation with parameters

Suppose you provide these parameters:

| Name | Type | Value |
|---|---|---|
| `Price` | `DECIMAL` | `12.50` |
| `Quantity` | `INTEGER` | `4` |

Expression:

```text
[Price] * [Quantity]
```

Result:

```text
50
```

---

### Logical expression

Parameters:

| Name | Type | Value |
|---|---|---|
| `Age` | `INTEGER` | `21` |

Expression:

```text
[Age] >= 18
```

Result:

```text
True
```

---

### Conditional expression

Parameters:

| Name | Type | Value |
|---|---|---|
| `Score` | `INTEGER` | `85` |

Expression:

```text
if([Score] >= 70, 'Approved', 'Rejected')
```

Result:

```text
Approved
```

For the full expression language, operators, and functions supported by the evaluator, refer to the [NCalc documentation](https://github.com/ncalc/ncalc).

---

## Typical ODC Flow

A common way to use NeoCalc in an OutSystems application is:

1. Store or receive an expression, for example:

   ```text
   [Subtotal] * (1 - [Discount])
   ```

2. Create a `Parameter` list:

   ```text
   Subtotal → DECIMAL → 100
   Discount → DECIMAL → 0.15
   ```

3. Call `IsValid` if the expression is user-configurable.

4. If valid, call `Evaluate`.

5. Check `Success`.

6. Use `Result` or handle `ErrorMessage`.

For the example above, the evaluated result would be:

```text
85
```

---

## Why NeoCalc?

In many applications, formulas and business rules change more frequently than the application itself.

Without a runtime expression evaluator, logic such as:

```text
Total = Quantity * UnitPrice * (1 - Discount)
```

normally has to be implemented directly in application flows.

With NeoCalc, the same rule can be represented as data:

```text
[Quantity] * [UnitPrice] * (1 - [Discount])
```

This can enable scenarios such as:

- Configurable pricing formulas
- Scoring engines
- Eligibility rules
- Dynamic calculations
- User-defined formulas
- Configurable thresholds
- Decision tables backed by expressions
- Business rules maintained outside application flows

> Dynamic rules are powerful, but expressions should still be governed and tested appropriately when they affect important business decisions.

---

## Error Handling

`Evaluate` does not propagate normal expression errors to the OutSystems consumer.

Instead, it returns:

```text
Success = False
ErrorMessage = <error description>
```

When the expression is evaluated successfully:

```text
Success = True
ErrorMessage = ""
```

`IsValid` follows the same approach and returns validation details through `ErrorMessage`.

---

## Build

Clone the repository:

```bash
git clone https://github.com/jpmo22/NeoCalc.git
cd NeoCalc
```

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build NeoCalc.sln
```

---

## Tests

Run the test project with:

```bash
dotnet test NeoCalc.sln
```

The repository currently includes a basic evaluation test that verifies:

```text
2 + 2 = 4
```

---

## Project Structure

```text
NeoCalc/
├── NeoCalc.sln
├── LICENSE.txt
├── NeoCalc/
│   ├── INeoCalc.cs
│   ├── NeoCalc.cs
│   ├── NeoCalc.csproj
│   ├── Structures/
│   │   └── Parameter.cs
│   └── resources/
│       ├── NCalc32.png
│       └── NeoCalcIcon512.png
└── NeoCalcTest/
    ├── NeoCalcTest.csproj
    └── Test1.cs
```

### Main components

- **`INeoCalc.cs`**  
  Defines the actions and structures exposed to OutSystems through the External Libraries SDK.

- **`NeoCalc.cs`**  
  Implements expression creation, parameter mapping, validation, and evaluation.

- **`Structures/Parameter.cs`**  
  Defines the OutSystems-compatible parameter structure.

- **`NeoCalcTest`**  
  Contains automated tests for the library.

---

## Implementation Notes

NeoCalc maps OutSystems values into NCalc parameters according to the `Type` field:

```text
TEXT      → TextValue
INTEGER   → LongIntegerValue
DECIMAL   → DoubleValue
BOOLEAN   → BooleanValue
DATETIME  → DateTimeValue
```

Unsupported `Type` values are currently ignored when building the expression.

The result returned by NCalc is converted to a string before being returned through the OutSystems action.

---

## Contributing

Contributions, suggestions, and bug reports are welcome.

A typical contribution workflow is:

1. Fork the repository
2. Create a feature branch
3. Implement your change
4. Add or update tests
5. Run the test suite
6. Open a Pull Request

When reporting an expression-related issue, include:

- The expression
- Parameter names and types
- Parameter values when relevant
- Expected result
- Actual result or error message

---

## License

NeoCalc is licensed under the **MIT License**.

See [LICENSE.txt](LICENSE.txt) for details.

---

## Acknowledgements

NeoCalc is built on top of:

- [NCalc](https://github.com/ncalc/ncalc) — expression parsing and evaluation
- [OutSystems External Libraries SDK](https://www.outsystems.com/) — integration with OutSystems Developer Cloud

---

## Author

Created and maintained by [`jpmo22`](https://github.com/jpmo22).

If NeoCalc is useful to your project, consider ⭐ starring the repository.
