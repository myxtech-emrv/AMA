# MultiValueDictionary Technical Interview Solution

## Overview
This solution implements a generic `MultiValueDictionary<K, V>` in C# that allows each key to be associated with multiple distinct values. The implementation is robust, fully tested, and designed to meet common requirements for multi-value data structures.

## Approach & Design
### Interface
The solution starts with the `IMultiValueDictionary<K, V>` interface, which defines all required operations:
- Add, Remove, RemoveAll
- Get values by key
- Enumerate keys and values
- Flatten to key-value pairs
- Check for existence (key, key-value, key-values)
- Properties for emptiness and count

### Implementation
The `MultiValueDictionary<K, V>` class uses an internal `Dictionary<K, HashSet<V>>`:
- **Add**: Adds a value to a key, ensuring values are distinct (via `HashSet<V>`).
- **Remove**: Removes a value from a key; removes the key if no values remain.
- **RemoveAll**: Removes all values for a key.
- **Get**: Returns all values for a key, or an empty collection if the key does not exist.
- **Keys/Values**: Enumerates all keys and all values.
- **Flatten**: Returns all key-value pairs.
- **Contains**: Checks for key, key-value, or key-values existence.
- **IsEmpty/Count**: Indicates if the dictionary is empty and the number of keys.
- **Enumerator**: Supports enumeration over all key-value sets.

### Error Handling
- All methods are safe for non-existent keys/values (e.g., `Get` returns empty, `Remove` does nothing).
- No exceptions are thrown for missing keys/values, making the API robust and predictable.

## Testing
All functionality is covered by comprehensive xUnit tests in `MultiValueDictionaryTests.cs`:
- Adding, removing, and retrieving values
- Edge cases: non-existent keys/values
- Properties and enumeration
- Ensures no exceptions for invalid operations

## Usage Example
See `Program.cs` for usage:
```csharp
var multiValueDictionary = new MultiValueDictionary<int, string>();
multiValueDictionary.Add(1, "car");
multiValueDictionary.Add(1, "bus");
var vehicles = multiValueDictionary.Get(1); // ["car", "bus"]
```

## Why This Approach?
- **Efficiency**: Uses `Dictionary` and `HashSet` for fast lookups and uniqueness.
- **Safety**: Handles all edge cases gracefully.
- **Extensibility**: Generic design supports any key/value types.
- **Test Coverage**: All behaviors and edge cases are validated by automated tests.

## How to Run
1. Build the solution.
2. Run tests with `dotnet test Ama.Test.csproj`.
3. Use `MultiValueDictionary` in your code as shown in `Program.cs`.

## Conclusion
This solution demonstrates a clean, efficient, and fully tested approach to implementing a multi-value dictionary in C#. It is ready for production use and extensible for further requirements.
