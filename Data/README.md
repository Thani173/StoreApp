# Data

`ApplicationDbContext.cs` is the bridge between our classes and SQL Server.

## What changed from the console application

| | Console | Here |
|---|---|---|
| The connection string | Inside the class, in `OnConfiguring` | In `appsettings.json` |
| Who creates the context | We wrote `new ApplicationDbContext()` | The framework, from `Program.cs` |
| Who closes it | We wrote `using` | The framework, when the request ends |

The constructor is step 1 of dependency injection. It says: whoever creates me must give me my options.

```csharp
public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
{
}
```

## Inside OnModelCreating

- The three relations in Fluent API: `HasOne` with `WithMany`, `HasOne` with `WithOne`, `HasMany` with `WithMany`.
- The price is stored with three decimal places.
- Three tags are added as seed data, so the create form has something to tick.
