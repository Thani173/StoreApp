# Views

A view is an HTML page with a little C# inside. The file ends with `.cshtml`. In a view, `@` means: here comes C#.

MVC finds the view by name: the folder is the controller, the file is the action.

| File | Opened by | Shows |
|---|---|---|
| `Categories/Index.cshtml` | `CategoriesController.Index` | The list, with Edit and Delete beside each row |
| `Categories/Create.cshtml` | `CategoriesController.Create` | The empty form |
| `Categories/Edit.cshtml` | `CategoriesController.Edit` | The form filled, with a hidden Id |
| `Products/Index.cshtml` | `ProductsController.Index` | The list, with the category name |
| `Products/Details.cshtml` | `ProductsController.Details` | One product with its category, its detail and its tags |
| `Products/Create.cshtml` | `ProductsController.Create` | The form with a dropdown and checkboxes |
| `Shared/_Layout.cshtml` | Every page | The frame around all pages, with the top bar |

## The words to know

- `@model Category` : this view receives one Category.
- `asp-action="Create"` : send this form or link to the Create action.
- `asp-for="Name"` : this box is the property Name.
- `asp-route-id="@item.Id"` : put the id in the address.
- `asp-items="ViewBag.CategoryList"` : fill the dropdown from this list.

## One relation, one kind of input

- **One to many:** a `select` dropdown. It sends one number, `CategoryId`.
- **One to one:** a normal text box named `description`.
- **Many to many:** checkboxes that all have the name `tagIds`. They send an array.
