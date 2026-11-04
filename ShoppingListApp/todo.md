# ShoppingListApp – roadmap

Last updated: 2026-11-04. `[x]` = done, `[ ]` = to do.
Tags: **(known)** = you already did this in CounterApp, **(NEW)** = new thing to learn.

## What you already know from CounterApp

- MVVM with CommunityToolkit.Mvvm: `ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`, `CanExecute`,
  `NotifyCanExecuteChangedFor`, `partial void OnXChanged`
- `ObservableCollection` + `CollectionView` + `DataTemplate`, `x:DataType` (compiled bindings)
- `ContentView` as a card (`CounterCard`) that uses the item's `BindingContext`
- `RelativeSource AncestorType` + `CommandParameter="{Binding .}"` (Delete button inside a list item)
- Model ↔ ViewModel mapping (`ToModel()` / `FromModel()`)
- Storage behind an interface (`ICounterStorage`), files in `FileSystem.AppDataDirectory`, `SemaphoreSlim` lock
- Dependency injection in `MauiProgram.cs`, loading data in `OnAppearing`
- Autosave through a `Changed` event from the item view model
- Text input as `string` + `TryParse`, `DisplayAlertAsync` confirmation, `DataTrigger`, value converters, `OnIdiom`,
  `SwipeView`, styles in `App.xaml` / `Styles.xaml`

## What is new in this project

- **Nested data**: lists → categories → products (CounterApp had one flat list)
- **JSON** with `System.Text.Json` instead of XML (good to learn, and it makes export/import easy)
- **Shell navigation**: `TabBar`, `Routing.RegisterRoute`, `GoToAsync` with parameters, `IQueryAttributable`
  (you skipped this in CounterApp, Step C)
- **New controls**: `CheckBox`, `Picker`, `Editor` (multi-line text for recipe steps)
- **Expand / collapse** a category (`IsExpanded` + `IsVisible` or a nested `BindableLayout`)
- **Sorting and filtering** with LINQ (`OrderBy`, `ThenBy`, `Where`), keeping an `ObservableCollection` in order
- **Decimal numbers** with Polish culture (`0,5 kg`): `decimal.TryParse` + `CultureInfo`
- **Text decorations / looks**: `TextDecorations="Strikethrough"`, `Opacity`
- **Platform features**: `Share.Default.RequestAsync(ShareFileRequest)` for export,
  `FilePicker.Default.PickAsync(PickOptions)` for import
- **Seeding** default data on first start (categories, 2 recipes)
- Optional: `BindableProperty` on a `ContentView` (a "real" reusable control with its own properties)

## Design decisions (decide before coding)

### Your idea: many lists + recipes as a kind of list

Good idea, and it covers requirement 5 (recipes tab) almost for free.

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

- One `ShoppingList` class for both. `Kind = Recipe` means: show `Description` (steps), hide the "bought" checkbox.
- Categories are **global** (shared by all lists and recipes), so a recipe ingredient keeps its category when it is
  copied into a shopping list.
- "Import ingredients" = copy a recipe's products into a chosen shopping list with new `Id`s and `IsBought = false`.
  If the list already has the same name + unit, add the quantity instead of making a duplicate.
- Build the model with lists from the start, even if the first UI shows only one list. Adding lists later means
  rewriting storage and view models.

### Storage

- Requirement: files, **not .txt**. Use JSON (`System.Text.Json`).
- Recommended layout in `FileSystem.AppDataDirectory`:
  - `categories.json`
  - `lists/{id}.json` (one file per list or recipe), so export just shares that one file
- Same interface pattern as CounterApp: `IShoppingStorage` + `JsonShoppingStorage`.

### Language (no "ponglisz")

- All UI text in **Polish**, including buttons in alerts (`"Usuń"`, `"Anuluj"`, not `"Cancel"`).
- Code (classes, properties, files) stays in **English**. Do not mix the two in one place (no `ProduktViewModel`).
- Optional: keep all UI text in one place (`Resources/Strings` .resx or a static `Texts` class).

### Grades

| Grade | What is needed |
|---|---|
| 2 (dopuszczający) | JSON files, MVVM, add product, product `ContentView` with all 5 features |
| 3 (dostateczny) | + categories (create new, some predefined), category `ContentView` that expands, every product has a category |
| 4 (dobry) | + 2 of the extra requirements |
| 5 (bardzo dobry) | + 4 of the extra requirements |
| 6 (celujący) | + all 6 extra requirements (req 6 needs req 1 or 3 first) |

Recommended order for the extras: 4 → 1 → 3 → 6 → 5 → 2 (easiest first, export last because the file format is final
by then).

## Stage 0: project setup

- [X] Fill in `.gitignore` for `.idea/` (it shows as untracked), first commit
- [ ] Install `CommunityToolkit.Mvvm` **(known)**
- [ ] Folders: `Models/`, `ViewModels/`, `Views/`, `Services/`, `Converters/` **(known)**
- [ ] Remove template leftovers (`dotnet_bot.png`, the click counter in `MainPage`)
- [ ] `ApplicationTitle` → `Lista zakupów`, set `ApplicationId` and signing like in CounterApp **(known)**

## Grade 2: one list, products (dopuszczający)

Step 1: models and storage

- [ ] `Models/Product.cs`, `Models/ShoppingList.cs` (plain data, see the table above) **(known)**
- [ ] `IShoppingStorage` with `LoadListsAsync()` / `SaveListAsync(ShoppingList)` **(known pattern)**
- [ ] `JsonShoppingStorage` with `JsonSerializer.SerializeAsync` / `DeserializeAsync` **(NEW)**
- [ ] First start: no file → create one default list (for example "Moja lista") **(known)**
- [ ] Register in `MauiProgram.cs` **(known)**

Step 2: view models

- [ ] `ProductViewModel`: `Name`, `Unit`, `QuantityText` (string), `IsBought`, `ToModel()` / `FromModel()` **(known)**
- [ ] `Increment` / `Decrement` commands (+1 / −1, not below 0) **(known)**
- [ ] `QuantityText` + `decimal.TryParse(..., CultureInfo.CurrentCulture, ...)` so `0,5` works **(NEW)**
- [ ] `Changed` event → autosave **(known)**
- [ ] `ListViewModel`: `Products`, form fields `NewProductName`, `NewProductUnit`, `AddProductCommand`,
  `DeleteProductCommand` with confirmation **(known)**

Step 3: `ProductCard` ContentView

- [ ] Name, unit, quantity `Entry` with `−` / `+` buttons **(known)**
- [ ] `CheckBox` bound to `IsBought` **(NEW)**
- [ ] Bought look: `DataTrigger` on `IsBought` → `TextDecorations="Strikethrough"` + `Opacity="0.5"` **(NEW + known)**
- [ ] Delete button or swipe **(known)**
- [ ] Unit chosen from a `Picker` (`szt.`, `kg`, `g`, `l`, `ml`, `opak.`) **(NEW)**
- [ ] Keyboard: check `Keyboard="Numeric"` on iPhone has a comma key; if not, use the default keyboard as in
  CounterApp

Step 4: bought products go to the end

- [ ] When `IsBought` changes, move the product to the end (`ObservableCollection.Move`) or rebuild the list sorted with
  `OrderBy(p => p.IsBought)` **(NEW)**
- [ ] Un-checking puts it back with the not-bought products
- [ ] Test: add, check, change amount, delete, restart the app → everything is still there
- [ ] Commit + push

Reading: System.Text.Json basics, CheckBox, Picker, TextDecorations, CultureInfo and number parsing.

## Grade 3: categories (dostateczny)

- [ ] `Models/Category.cs`, `categories.json`, predefined: Nabiał, Warzywa, Owoce, Pieczywo, Mięso, Napoje, Chemia,
  Inne **(NEW: seeding)**
- [ ] Add a new category (name must not be empty or a duplicate) **(known: CanExecute)**
- [ ] Product form: category `Picker` (required, so "Dodaj" is disabled without one) **(NEW + known)**
- [ ] `CategoryViewModel`: `Name`, `IsExpanded`, `ToggleCommand`, `Products` of this category **(NEW)**
- [ ] Build the groups in `ListViewModel`: products grouped by `CategoryId` (LINQ `GroupBy`) **(NEW)**
- [ ] `CategoryCard` ContentView: header with name, product count and an arrow; tapping it expands / collapses **(NEW)**
- [ ] Inside the card: `BindableLayout` of `ProductCard` with `IsVisible="{Binding IsExpanded}"` **(NEW)**
  (a `CollectionView` inside a `CollectionView` scrolls badly, so use `BindableLayout` inside)
- [ ] "Bought go to the end" now works **per category**
- [ ] Deleting a category: either not allowed when it has products, or move them to "Inne"
- [ ] Test + commit

Reading: CollectionView grouping vs BindableLayout, LINQ GroupBy, TapGestureRecognizer.

## Your extra: many lists

- [ ] `ListsPage` + `ListsViewModel`: all shopping lists ("Zakupy na poniedziałek", "Impreza") **(known pattern)**
- [ ] Add, rename, delete a list **(known)**
- [ ] Tap a list → `GoToAsync("list", new Dictionary<string, object> { ["ListId"] = id })` **(NEW)**
- [ ] `ListPage` receives the id with `IQueryAttributable` and loads that list **(NEW)**
- [ ] `Routing.RegisterRoute(nameof(ListPage), typeof(ListPage))` in `AppShell` **(NEW)**
- [ ] Register pages and view models in DI, list detail as `Transient` **(NEW: lifetimes)**
- [ ] `_loaded` flag or reload logic so going back does not duplicate data (from CounterApp Step D)

Reading: Shell navigation, passing data between pages, DI lifetimes (Singleton vs Transient).

## Extra requirements

### Req 4: optional product (easiest)

- [ ] `IsOptional` in model + view model, a switch or checkbox in the form **(known)**
- [ ] Clear look on the card: label "opcjonalny", italic, or a different color with `DataTrigger` **(known)**

### Req 1: "Lista do sklepu" view

- [ ] Toggle button on `ListPage` (or a second page) **(known: IsAddFormOpen idea)**
- [ ] Shows only `!IsBought`, no category headers, but sorted by category (`OrderBy(category).ThenBy(name)`) **(NEW)**
- [ ] Uses the **same** `ProductViewModel` objects, so checking an item updates both views
- [ ] When an item is checked, it disappears from this view (refresh the filtered collection on `Changed`) **(NEW)**

### Req 3: store per product

- [ ] `Store` on the product (`Picker` with Biedronka, Lidl, Selgros, Żabka, ... + "Dowolny") **(NEW: Picker)**
- [ ] Optional: user can add their own stores (same as categories)
- [ ] Store filter on the "Lista do sklepu" view: show only products for the chosen store

### Req 6: sorting (needs req 1 or 3)

- [ ] `Picker` with: "Kategoria", "Nazwa", "Ilość" on the shop / store view **(NEW)**
- [ ] One method `ApplySort()` with a `switch` on the chosen option, rebuilds the filtered collection
- [ ] Remember the choice (`Preferences.Default`) **(NEW, small)**

### Req 5: recipes tab (your "recipe = list" idea)

- [ ] `AppShell` → `TabBar` with two tabs: "Listy" and "Przepisy" **(NEW)**
- [ ] Recipes tab shows lists with `Kind = Recipe`, reusing `ListPage` in "recipe mode" (no checkbox, `Editor` for
  steps) **(NEW: Editor)**
- [ ] Add new recipe (name, ingredients with category and unit, steps)
- [ ] At least 2 predefined recipes on first start (for example "Naleśniki", "Spaghetti bolognese") **(NEW: seeding)**
- [ ] "Dodaj składniki do listy" → choose target list (`DisplayActionSheetAsync` or a `Picker`) → copy products, merge
  same name + unit **(NEW)**
- [ ] Optional: number of portions, quantities multiplied when importing

### Req 2: export / import

- [ ] Export: save the list as `{name}.json` in `FileSystem.CacheDirectory`, then
  `Share.Default.RequestAsync(new ShareFileRequest { Title = ..., File = new ShareFile(path) })` **(NEW)**
- [ ] Import: `FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Wybierz listę" })`, read the stream,
  deserialize **(NEW)**
- [ ] Bad file → `try/catch (JsonException)` → Polish error message, app does not crash
- [ ] Imported list gets new `Id`s; unknown categories are created (or mapped to "Inne") by **name**
- [ ] Test: export on Mac, import on iPhone (AirDrop / Files)

## Polish / final

- [ ] Look (optional Figma first, as in CounterApp): cards, colors per category, icons (MaterialIcons font)
- [ ] Check every screen for English text left in the UI
- [ ] Empty states ("Brak produktów", "Brak list")
- [ ] README with features and screenshots **(known)**
- [ ] Optional: unit tests for sorting / merging logic (the logic in view models makes this possible)

## Extra materials

- .NET MAUI docs: Shell navigation, CollectionView, CheckBox, Picker, Share, File picker
- System.Text.Json overview (serialize, deserialize, `JsonSerializerOptions { WriteIndented = true }`)
- dotnet/maui-samples
- Enterprise Application Patterns using .NET MAUI (navigation chapter now)
