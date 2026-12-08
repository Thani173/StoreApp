# StoreApp

One small store, built one block at a time in the Full-Stack Web and Mobile bootcamp (Code Academy).

**The shared goal:** by the end of the week this is one secure store system with products, categories and users. Every user has an account and sees his own records.

| Block | Day | What is added | Tag |
|---|---|---|---|
| 1 | Monday | ASP.NET Core MVC, dependency injection, CRUD, all three relations | `block-1-mvc` |
| 2 | Tuesday | Users: authentication and authorization | coming |
| 3 | Wednesday | The same store as a Web API | coming |
| 4 | Thursday | The API with a token, and the deliverable | coming |

We never start a new project. Each day adds one block on top of the day before.

## Run it

You need the .NET 10 SDK and SQL Server LocalDB (it comes with Visual Studio).

```
git clone https://github.com/123usef/mod-bootcamp-storeapp.git
cd mod-bootcamp-storeapp
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Then open the address that `dotnet run` prints, and go to **Categories** or **Products** in the top bar.

The Migrations folder is not in the repository on purpose. You create it yourself with the first command, the same way we did in class.

If your SQL Server has another name, change `DefaultConnection` in `appsettings.json`.

## Block 1: the map of the project

| Folder or file | Stop in the lecture | What lives there |
|---|---|---|
| `Program.cs` | C · Dependency injection | The start of the application. The DbContext is registered here as a service |
| `appsettings.json` | C · Dependency injection | The connection string, outside the code |
| `Data/ApplicationDbContext.cs` | C and E | The bridge to the database, and the three relations in Fluent API |
| `Models/` | C and E | Category, Product, ProductDetail, Tag. Each class is a table |
| `Controllers/CategoriesController.cs` | D · CRUD | Read, create, update, delete on one model. No Include |
| `Controllers/ProductsController.cs` | E · Relations | The same jobs with relations: Include, dropdown, checkboxes |
| `Views/Categories/` | D · CRUD | The list, the create form, the edit form |
| `Views/Products/` | E · Relations | The list, the details page, the create form |

Every folder has its own short README with more detail.

## Stop A: what MVC is

MVC cuts a web application into three parts. The controller is the only door.

```mermaid
flowchart LR
    U((User)) --> C((Controller))
    C --> M((Model))
    M --> C
    C --> V((View))
    V --> U
```

- **Model:** the data and its rules. Our classes and the database.
- **View:** what the user sees. A `.cshtml` file.
- **Controller:** takes the request, asks the model, chooses the view.

## Stop B: the closed request cycle

One request leaves the browser and comes back to the browser.

```mermaid
flowchart LR
    B((1 Browser)) --> R((2 Routing))
    R --> C1((3 Controller))
    C1 --> M((4 Model))
    M --> C2((5 Controller))
    C2 --> V((6 View))
    V --> B
```

The address `/Categories/Edit/5` means: controller `Categories`, action `Edit`, id `5`.

## Stop C: dependency injection in three steps

In the console we wrote `new ApplicationDbContext()` ourselves. On the web we do not create it. We ask for it.

1. **The constructor.** `ApplicationDbContext` receives its options from outside and passes them to `base(options)`. See `Data/ApplicationDbContext.cs`.
2. **Register.** `builder.Services.AddDbContext<ApplicationDbContext>(...)` in `Program.cs`.
3. **Use.** The controller asks for the context in its constructor and keeps it in `_context`. See any controller.

```mermaid
flowchart LR
    A((Request)) --> B((Framework))
    B --> C((Constructor asks))
    C --> D((Services build it))
    D --> E((Inject))
    E --> F((Action uses it))
    F --> G((Request ends, context closed))
```

The framework creates one context for each request, and closes it when the request ends.

## Stop D: CRUD on one model

| Job | Address | Kind | Entity Framework | Then |
|---|---|---|---|---|
| Read | `/Categories` | GET | `ToList()` | `View(list)` |
| Create, form | `/Categories/Create` | GET | nothing | `View()` |
| Create, save | `/Categories/Create` | POST | `Add`, `SaveChanges` | Redirect to Index |
| Update, form | `/Categories/Edit/2` | GET | `Find(id)` | `View(category)` |
| Update, save | `/Categories/Edit` | POST | `Update`, `SaveChanges` | Redirect to Index |
| Delete | `/Categories/Delete/2` | POST | `Find`, `Remove`, `SaveChanges` | Redirect to Index |

## Stop E: the three relations

```mermaid
erDiagram
    Category ||--o{ Product : "has many"
    Product ||--o| ProductDetail : "has one"
    Product }o--o{ Tag : "has many"
```

| | One to many | One to one | Many to many |
|---|---|---|---|
| Example | Category and Product | Product and ProductDetail | Product and Tag |
| Foreign key | In Products | In ProductDetails, and unique | In the third table ProductTag |
| In the form | A dropdown, sends one number | An extra box, we tie the object | Checkboxes, send an array |
| To read | `Include(p => p.Category)` | `Include(p => p.Detail)` | `Include(p => p.Tags)` |
| On delete | The children are deleted | The child is deleted | Only the links are deleted |

## Stop F: what comes next

Anyone who opens the address can add, edit and delete. In block 2 every user gets an account.

- **Authentication:** who are you?
- **Authorization:** what are you allowed to do?

## Try it yourself — completed

1. **Category Phone:** `Category` now has a nullable `Phone` property. It appears in the Categories list and in both Create and Edit forms. See `Models/Category.cs` and `Views/Categories/`.
2. **Product Edit:** the Products list has an Edit link. The Edit form sends the product `Id` in a hidden input. The POST action updates the name, price, and category while keeping the existing Detail and Tags relations. See `Controllers/ProductsController.cs` and `Views/Products/Edit.cshtml`.
3. **Delete a category with products:** the existing Delete action removes the category. Because `Product.CategoryId` is a required foreign key and the one-to-many relationship uses EF Core's default cascade-delete behavior, the products belonging to that category are deleted too. Product details and Product-Tag join rows are also removed through their configured relationships; Tag records themselves remain. Test this only with sample data because the delete is permanent.

For step-by-step instructions in Arabic, including the migration sequence and how to observe the cascade delete, see `SUBMISSION_GUIDE_AR.md`.
