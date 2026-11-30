# ShoppingListApp – roadmap

Last updated: 2026-11-30. `[x]` = done, `[ ]` = to do.
Tags: **(known)** = you did this in CounterApp, **(NEW)** = new thing to learn.

## How we work

- You write every line yourself. Claude reviews and gives hints, not finished code.
- One step at a time. After each step the app builds and runs, and you can explain what changed and why.
- Commit after each finished step.

## Target app

```
TabBar
├── "Listy"    → ListsPage (Kind = Shopping) ─┐
└── "Przepisy" → ListsPage (Kind = Recipe)  ──┤ tap a list or recipe
                                              ▼
                     ListPage  (GoToAsync with ListId)
                     ├── CategoryCard (expand/collapse)
                     │    └── ProductCard  (✓, +/−, delete)
                     └── "Dodaj" / tap product name
                                              ▼
                     ProductEditPage  (same page for add and edit)
```

- Requirement 5 says "Zakładka z przepisami", so recipes get their **own tab**. Both tabs reuse the same page and
  view model, filtered by `Kind`.
- On the card: bought, quantity `+`/`−`, delete (required by grade 2).
- On `ProductEditPage`: name, unit, category, store, optional. Today's `MainPage` form becomes this page.

| Layer | Classes |
|---|---|
| Models (plain data, saved as JSON) | `ShoppingList`, `Product`, `Category` |
| Services | `IShoppingStorage` / `JsonShoppingStorage` (files), `ShoppingService` (singleton, grows from `ProductService`) |
| ViewModels | `ListsViewModel`, `ListViewModel`, `CategoryViewModel`, `ProductViewModel`, `ProductEditViewModel` |
| Views | `ListsPage`, `ListPage`, `ProductEditPage` + `ListCard`, `CategoryCard`, `ProductCard` |

### Models

```
ShoppingList            Product                 Category
- Id (Guid)             - Id (Guid)             - Id (Guid)
- Name                  - Name                  - Name
- Kind (Shopping |      - Unit ("szt.", "kg")   - IsPredefined
        Recipe)         - Quantity (decimal)
- Description           - IsBought
  (recipe steps)        - IsOptional   (req 4)
- Products              - Store        (req 3)
                        - CategoryId
```

- Categories are **global** (shared by all lists and recipes).
- "Import ingredients" = copy a recipe's products into a chosen list with new `Id`s and `IsBought = false`. Same
  name + unit already there → add the quantity instead of a duplicate.

### Rules

- Files, **not .txt** → JSON (`System.Text.Json`) in `FileSystem.AppDataDirectory`: `categories.json` +
  `lists/{id}.json`.
- No "ponglisz": all UI text in **Polish** (also alert buttons: "Usuń", "Anuluj"), all code in **English**.

### Grades

| Grade | What is needed |
|---|---|
| 2 (dopuszczający) | JSON files, MVVM, add product, product `ContentView` with all 5 features |
| 3 (dostateczny) | + categories (create new, some predefined), category `ContentView` that expands, every product has a category |
| 4 (dobry) | + 2 extra requirements |
| 5 (bardzo dobry) | + 4 extra requirements |
| 6 (celujący) | + all 6 extra requirements (req 6 needs req 1 or 3 first) |

## Done so far

- [x] Project setup: `.gitignore`, `CommunityToolkit.Mvvm`, folders, template leftovers removed
- [x] Code-behind version: add product form, list page, shared `ProductService` singleton in DI
- [x] Validation messages in one place (`GetStatusMessage` / `CanAdd` in the service), form clears after adding
- [x] `ProductsListViewModel`: list bound with `BindingContext` + `{Binding Products}`, `x:DataType` on the page

## Step 1: `MainViewModel` (form → MVVM)

Part A: plain properties (half-works on purpose)

- [ ] `MainViewModel` gets `ProductService` in the constructor, registered in DI, injected into `MainPage`,
  set as `BindingContext`
- [ ] Plain `{ get; set; }` properties: name, quantity (string or decimal? think about it), unit, status message
- [ ] Move the logic from `OnAddClicked` into `Add()` in the view model (uses properties, not controls)
- [ ] Bind `Entry.Text`, `Picker.SelectedItem`, status `Label.Text`; remove all `x:Name`s
- [ ] `OnAddClicked` only calls `Add()` (temporary)
- [ ] Run: adding works, but the error does not show and the form does not clear. Explain why.

Part B: notify the screen by hand

- [ ] Inherit `ObservableObject`, write the status message as a full property with `SetProperty(ref ..., value)`
- [ ] Run: the error shows now, the form still does not clear

Part C: let the toolkit write it

- [ ] `partial` class, `[ObservableProperty] public partial string Name { get; set; }` for all properties
- [ ] `[RelayCommand] private void Add()` → `Command="{Binding AddCommand}"`, delete `OnAddClicked`
- [ ] Done when `MainPage.xaml.cs` has only `InitializeComponent()` + `BindingContext`
- [ ] Fix build warning: `object sender` → `object? sender` (gone anyway once `OnAddClicked` is deleted)
- [ ] Commit

## Step 2: `ProductViewModel` + `ProductCard` (grade 2 UI)

- [ ] `ProductViewModel` (one per product): `Name`, `Unit`, `QuantityText` (string), `IsBought`,
  `FromModel()` / `ToModel()` **(known)**
- [ ] `Increment` / `Decrement` commands (+1 / −1, not below 0) **(known)**
- [ ] `QuantityText` + `decimal.TryParse(..., CultureInfo.CurrentCulture, ...)` so `0,5` works **(NEW)**
- [ ] `ProductCard` ContentView: name, unit, quantity `Entry` with `−` / `+`, `CheckBox`, delete **(known + NEW)**
- [ ] Bought look: `DataTrigger` on `IsBought` → `TextDecorations="Strikethrough"` + `Opacity="0.5"` **(NEW)**
- [ ] Delete with confirmation in Polish (`DisplayAlertAsync`) **(known)**
  (delete button inside the card: `RelativeSource AncestorType` + `CommandParameter="{Binding .}"`)
- [ ] Bought products go to the end (`ObservableCollection.Move` or rebuild with `OrderBy(p => p.IsBought)`);
  un-checking moves them back **(NEW)**
- [ ] Unit list: `szt.`, `kg`, `g`, `l`, `ml`, `opak.`
- [ ] Check `Keyboard="Numeric"` has a comma key on iPhone
- [ ] Commit

## Step 3: JSON storage (grade 2 requirement)

- [ ] `Models/ShoppingList.cs` (with `Products`); store products **inside a list** even though there is only one
  list for now, so step 5 does not rewrite storage
- [ ] `IShoppingStorage` with `LoadListsAsync()` / `SaveListAsync(ShoppingList)` **(known pattern)**
- [ ] `JsonShoppingStorage` with `JsonSerializer.SerializeAsync` / `DeserializeAsync` **(NEW)**
- [ ] First start: no file → create one default list ("Moja lista") **(known)**
- [ ] Autosave on change (`Changed` event from `ProductViewModel`) **(known)**
- [ ] Test: add, check, change amount, delete, restart the app → everything is still there
- [ ] Commit → **grade 2 done**

Reading: System.Text.Json basics, CultureInfo and number parsing.

## Step 4: categories (grade 3)

- [ ] `Models/Category.cs`, `categories.json`, predefined: Nabiał, Warzywa, Owoce, Pieczywo, Mięso, Napoje, Chemia,
  Inne **(NEW: seeding)**
- [ ] Add a new category (not empty, not a duplicate) **(known: CanExecute)**
- [ ] Product form: category `Picker`, required ("Dodaj" disabled without one) **(known)**
- [ ] `CategoryViewModel`: `Name`, `IsExpanded`, `ToggleCommand`, `Products` **(NEW)**
- [ ] Group products by `CategoryId` (LINQ `GroupBy`) **(NEW)**
- [ ] `CategoryCard` ContentView: header with name, product count, arrow; tap to expand / collapse **(NEW)**
- [ ] Inside the card: `BindableLayout` of `ProductCard`, `IsVisible="{Binding IsExpanded}"` **(NEW)**
  (`CollectionView` inside `CollectionView` scrolls badly)
- [ ] "Bought go to the end" now works **per category**
- [ ] Deleting a category: not allowed when it has products, or move them to "Inne"
- [ ] Test + commit → **grade 3 done**

Reading: CollectionView grouping vs BindableLayout, LINQ GroupBy, TapGestureRecognizer.

## Step 5: many lists + navigation (your architecture)

- [ ] `ListsPage` + `ListsViewModel` with `ListCard`: all lists, add, rename, delete **(known pattern)**
- [ ] `TabBar` with "Listy" and "Przepisy" (recipes tab filled in step 6, req 5) **(NEW)**
- [ ] Tap a list → `GoToAsync(nameof(ListPage), new Dictionary<string, object> { ["ListId"] = id })` **(NEW)**
- [ ] `ListPage` receives the id with `IQueryAttributable` and loads that list **(NEW)**
- [ ] `Routing.RegisterRoute(nameof(ListPage), typeof(ListPage))` **(NEW)**
- [ ] Move today's form into `ProductEditPage` (used for add **and** edit) **(NEW)**
- [ ] DI lifetimes: services Singleton, detail pages + view models Transient **(NEW)**
- [ ] Going back does not duplicate data (`_loaded` flag or reload)
- [ ] Commit

Reading: Shell navigation, passing data between pages, DI lifetimes.

## Step 6: extra requirements (order: 4 → 1 → 3 → 6 → 5 → 2)

### Req 4: optional product (easiest)

- [ ] `IsOptional` in model + view model, switch or checkbox on `ProductEditPage` **(known)**
- [ ] Clear look on the card: "opcjonalny" label, italic or different color (`DataTrigger`) **(known)**

### Req 1: "Lista do sklepu" view

- [ ] Toggle on `ListPage` (or a second page)
- [ ] Only `!IsBought`, no category headers, sorted by category then name (`OrderBy` / `ThenBy`) **(NEW)**
- [ ] Uses the **same** `ProductViewModel` objects, so checking updates both views
- [ ] Checked item disappears from this view **(NEW)**

### Req 3: store per product

- [ ] `Store` on the product (`Picker`: Biedronka, Lidl, Selgros, Żabka, ... + "Dowolny")
- [ ] Optional: user can add stores (same as categories)
- [ ] Store filter on the "Lista do sklepu" view

### Req 6: sorting (needs req 1 or 3)

- [ ] `Picker`: "Kategoria", "Nazwa", "Ilość" **(NEW)**
- [ ] One `ApplySort()` method with a `switch`, rebuilds the filtered collection
- [ ] Remember the choice (`Preferences.Default`) **(NEW, small)**

### Req 5: recipes tab

- [ ] "Przepisy" tab shows lists with `Kind = Recipe`; `ListPage` in recipe mode (no checkbox, `Editor` for
  steps) **(NEW: Editor)**
- [ ] Add a new recipe (name, ingredients, steps)
- [ ] At least 2 predefined recipes on first start ("Naleśniki", "Spaghetti bolognese") **(NEW: seeding)**
- [ ] "Dodaj składniki do listy" → choose target list → copy products, merge same name + unit **(NEW)**
- [ ] Optional: portions, quantities multiplied when importing

### Req 2: export / import

- [ ] Export: `{name}.json` in `FileSystem.CacheDirectory` → `Share.Default.RequestAsync(new ShareFileRequest { ... })`
  **(NEW)**
- [ ] Import: `FilePicker.Default.PickAsync(...)`, read, deserialize **(NEW)**
- [ ] Bad file → `try/catch (JsonException)` → Polish error message, no crash
- [ ] Imported list gets new `Id`s; unknown categories created or mapped to "Inne" by **name**
- [ ] Test: export on Mac, import on iPhone

## Final polish

- [ ] Look: cards, category colors, icons
- [ ] Check every screen for English text in the UI
- [ ] Empty states ("Brak produktów", "Brak list")
- [ ] README with features and screenshots
- [ ] Optional: unit tests for sorting / merging logic

## Extra materials

- .NET MAUI docs: Shell navigation, CollectionView, CheckBox, Picker, Share, File picker
- System.Text.Json overview
- CommunityToolkit.Mvvm docs: ObservableObject, ObservableProperty, RelayCommand
- dotnet/maui-samples
