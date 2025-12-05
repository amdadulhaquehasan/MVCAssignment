# MVCAssignment

- [x] **Task 1**: Create a Model class called Book with properties: Id (int), Title (string), and Author (string).

```c#
public int Id { get; set; }
public string Title { get; set; } = string.Empty;
public string Author { get; set; } = string.Empty;

```

- [x] **Task 2**: In the Controller (use the default HomeController), add an action method called Index that passes a list of at least 3 books to the View.

### Action Method

```c#
public IActionResult Index()
{
    return View(_book);
}
```

- [x] **Task 3**: Create a View called Index.cshtml that displays the list of books in an HTML table.

```bash
cd Views\Home\index.cshtml
```

- [x] **Task 4**: Use Razor syntax in the View to loop through the books and display their Title and Author.

### Razor Syntax

```cshtml
@foreach (var book in Model)
{
    <tr>
        <td>@book.Title</td>
        <td>@book.Author</td>
    </tr>
}
```

- [x] **Task 5**: No database is needed; hardcode the book data in the Controller.

### Static Book List 
#### Hard Code in Controller

```c#
private static readonly List<Books> _book = new()
{
    new Books { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
    new Books { Id = 2, Title = "To Kill a Mocking bird", Author = "Harper Lee" },
    new Books { Id = 3, Title = "1984", Author = "George Orwell" },
    new Books { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen" },
    new Books { Id = 5, Title = "The Catcher in the Rye", Author = "J.D Salinger" }
};
```