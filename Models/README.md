# Models

Each class here becomes a table. These are the same kind of classes we wrote for Entity Framework in the console.

| Class | Table | Its relations |
|---|---|---|
| `Category` | Categories | Has many products |
| `Product` | Products | Belongs to one category, has one detail, has many tags |
| `ProductDetail` | ProductDetails | Belongs to one product |
| `Tag` | Tags | Is on many products |

## Where is the foreign key?

- **One to many:** in the many side. `Product.CategoryId`.
- **One to one:** in the child. `ProductDetail.ProductId`.
- **Many to many:** in a third table, `ProductTag`. Entity Framework makes it by itself.

## Why the question mark?

`public Category? Category { get; set; }`

The question mark says: this object may be empty. It is empty until we read it with `Include`.

`ErrorViewModel.cs` came with the template. It is not a table.
