# Controllers

A controller is a class that inherits from `Controller`. Each public method in it is one **action**. The address in the browser chooses the controller and the action.

| File | What to look at |
|---|---|
| `CategoriesController.cs` | Stop D. The full CRUD on one model. Start here |
| `ProductsController.cs` | Stop E. The same jobs when the model has relations |
| `HomeController.cs` | Came with the template. The first page |

## Three things to notice

**1. No `new` anywhere.** The controller asks for the context in its constructor. The framework creates it and passes it in. This is dependency injection.

```csharp
private ApplicationDbContext _context;

public CategoriesController(ApplicationDbContext context)
{
    _context = context;
}
```

**2. Create and Edit are two actions with the same name.** The first one (GET) shows the form. The second one, marked `[HttpPost]`, receives the form and saves.

**3. `Update()` is needed in Edit.** The object comes from the form, so the context has never seen it. `Update` tells the context: this row already exists, save its new values.

## In ProductsController

- `Index` uses `Include(p => p.Category)`. Without it the category name is empty.
- `Details` uses three Includes, one for each relation.
- `Create` (GET) sends the categories and the tags to the form in the `ViewBag`.
- `Create` (POST) receives the product, the `description` text, and the array `tagIds`. It ties the detail and the tags to the product, then saves one time.
