# Blazor Integration

[Previous: Async Operations](async.md) | [Up](index.md) | [Next: Business Rules](business-rules.md)

Neatoo provides MudBlazor integration through the `Neatoo.Blazor.MudNeatoo` package. A MudNeatoo component binds to one `IEntityProperty` — the property object behind a partial property — and from that single binding point gets the value, the label, the validation messages, the busy state and the read-only state. The UI is a thin binding layer over the domain model: no POCOs, no manual handlers, no duplicate validation.

## Installation

Install the MudNeatoo package alongside MudBlazor:

```bash
dotnet add package Neatoo.Blazor.MudNeatoo
dotnet add package MudBlazor
```

In `Program.cs`, register MudBlazor with `builder.Services.AddMudServices();` next to `AddNeatooServices(...)`. MudNeatoo requires MudBlazor 9.0 or later and targets .NET 9.0 and 10.0.

Add the namespaces to `_Imports.razor`:

<!-- snippet: skill-mud-usings -->
<a id='snippet-skill-mud-usings'></a>
```razor
@using Neatoo.Blazor.MudNeatoo.Components
@using Neatoo.Blazor.MudNeatoo.Validation
@using Neatoo.Blazor.MudNeatoo.Extensions
```
<sup><a href='/src/Design/Design.App/_Imports.razor#L9-L13' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-usings' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Component Overview

MudNeatoo provides typed wrappers for the common MudBlazor input components:

| Component | Wraps | Type parameter |
|-----------|-------|----------------|
| `MudNeatooTextField<T>` | `MudTextField<T>` | `string`, `int`, ... |
| `MudNeatooNumericField<T>` | `MudNumericField<T>` | `int`, `decimal`, `double` |
| `MudNeatooSelect<T>` | `MudSelect<T>` | enum or value type |
| `MudNeatooCheckBox<T>` | `MudCheckBox<T>` | `bool`, `bool?` |
| `MudNeatooSwitch<T>` | `MudSwitch<T>` | `bool` |
| `MudNeatooDatePicker` | `MudDatePicker` | (none — `DateTime?`) |
| `MudNeatooTimePicker` | `MudTimePicker` | (none — `TimeSpan?`) |
| `MudNeatooDateRangePicker` | `MudDateRangePicker` | (none — `DateRange`) |
| `MudNeatooAutocomplete<T>` | `MudAutocomplete<T>` | any |
| `MudNeatooSlider<T>` | `MudSlider<T>` | numeric |
| `MudNeatooRadioGroup<T>` | `MudRadioGroup<T>` | enum or value type |
| `NeatooValidationSummary` | `MudAlert` | (entity-level messages) |

Every input component takes an `EntityProperty` parameter typed `IEntityProperty`, which is the property type of an `EntityBase` entity. A `ValidateBase` object's properties are `IValidateProperty` only, so a value object or form model that derives from `ValidateBase` cannot be bound through these components; use the manual binding shown at the end of this page, which needs nothing beyond `IValidateProperty`.

## Basic Property Binding

Set `EntityProperty` to the property object from the entity's indexer. The component reads `DisplayName` for its label (from `[DisplayName]`, or the property name), and on change calls `IEntityProperty.SetValue(value)` — the same path the partial property setter takes, so every rule registered on the property runs with `ChangeReason.UserEdit`.

The Razor on this page is compiled: most of it is the Employee page of the repository's Design.App. That page holds its aggregate in a ViewModel, so `Vm.Employee` is the `IEmployee`.

<!-- snippet: skill-mud-text-field -->
<a id='snippet-skill-mud-text-field'></a>
```razor
<MudNeatooTextField T="string" EntityProperty="@Vm.Employee[nameof(IEmployee.FirstName)]" Variant="Variant.Outlined" Class="mb-3" />
<MudNeatooTextField T="string" EntityProperty="@Vm.Employee[nameof(IEmployee.LastName)]" Variant="Variant.Outlined" Class="mb-3" />
<MudNeatooTextField T="string" EntityProperty="@Vm.Employee[nameof(IEmployee.Email)]" Variant="Variant.Outlined" Class="mb-3" />
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L34-L38' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-text-field' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Text and numeric fields are `Immediate="false"`: they commit when the field loses focus, so a rule behind them — including an async rule that calls the server through a `[Remote, Execute]` command — runs once per committed value, not once per keystroke.

What the component binds to is the property object's metadata. The same members are what you read when you bind by hand:

<!-- snippet: skill-property-metadata -->
<a id='snippet-skill-property-metadata'></a>
```cs
[TestMethod]
public void Indexer_ExposesPropertyMetadata()
{
    var entity = _factory.Create();

    // Each partial property is backed by its own property object
    var nameProperty = entity["Name"];

    entity.Name = "";  // Name is required
    Assert.IsFalse(nameProperty.IsValid);
    Assert.IsTrue(nameProperty.PropertyMessages.Count > 0);
    Assert.IsFalse(nameProperty.IsBusy);
    Assert.IsFalse(nameProperty.IsReadOnly);

    // The object aggregates every property's messages
    Assert.IsTrue(entity.PropertyMessages.Any(m => m.Property.Name == "Name"));

    entity.Name = "Set";
    Assert.IsTrue(nameProperty.IsValid);
    Assert.AreEqual(0, nameProperty.PropertyMessages.Count);

    // Strongly typed access by casting
    var typed = (Neatoo.IValidateProperty<string?>)nameProperty;
    Assert.AreEqual("Set", typed.Value);
}
```
<sup><a href='/src/Design/Design.Tests/PropertyTests/PropertyBasicsTests.cs#L83-L109' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-property-metadata' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Validation Display

A MudNeatoo component shows the property's `PropertyMessages` under the input. Each rule stores its messages on the trigger property under the rule's stable id, so a message disappears when the rule that produced it passes. Nothing is wired in the page; the component subscribes to the property object's `PropertyChanged` and re-renders when `PropertyMessages` or `IsValid` change.

When a property has async rules, `IsValid` is final only after they finish. Before reading validity in code — a test, or a UI event handler such as a button's click handler — `await entity.WaitForTasks()`. A change made through a MudNeatoo input is waited for like any other write, whether or not the input's own change has been awaited. The component does not need to wait, because it re-renders when the rule completes. A `NeatooPropertyChanged` handler must not await it; see [Awaiting inside a NeatooPropertyChanged handler](#awaiting-inside-a-neatoopropertychanged-handler).

## Validation Summary

`NeatooValidationSummary` renders every message in the aggregate in one `MudAlert`. It subscribes to the root's `NeatooPropertyChanged`, which carries changes from every descendant, so a child's broken rule reaches the summary too.

<!-- snippet: skill-mud-validation-summary -->
<a id='snippet-skill-mud-validation-summary'></a>
```razor
<NeatooValidationSummary Entity="@Vm.Employee" ShowHeader="false" Dense="true" Class="mb-4" />
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L30-L32' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-validation-summary' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Parameters: `Entity` (required, `IValidateMetaProperties`), `ShowHeader`, `HeaderText`, `Dense`, `IncludePropertyNames`, `Variant`, `Elevation`, `Class`. The entity's `PropertyMessages` is the collection it displays: `IsValid` aggregates the object and every descendant, `IsSelfValid` is the object alone, and a child's messages are visible on the parent:

<!-- snippet: skill-is-valid-vs-self-valid -->
<a id='snippet-skill-is-valid-vs-self-valid'></a>
```cs
[TestMethod]
public async Task InvalidChild_MakesParentInvalid_ButNotSelfInvalid()
{
    var parent = _scope.GetRequiredService<IValidationStateDemoFactory>().Create();
    parent.RequiredField = "set";
    parent.Child!.RequiredField = "set";
    await parent.WaitForTasks();
    Assert.IsTrue(parent.IsValid);

    // Break the child only
    parent.Child.RequiredField = "";
    await parent.WaitForTasks();

    Assert.IsTrue(parent.IsSelfValid, "The parent's own rules pass");
    Assert.IsFalse(parent.IsValid, "IsValid aggregates the child");
    Assert.IsFalse(parent.Child.IsValid);
    Assert.IsTrue(parent.PropertyMessages.Count > 0, "The child's message reaches the parent");
}
```
<sup><a href='/src/Design/Design.Tests/PropertyTests/ValidationStateTests.cs#L31-L50' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-is-valid-vs-self-valid' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Form Integration

Nothing wraps MudNeatoo components: no `MudForm` validation, and no `EditForm` with `DataAnnotationsValidator`. The annotations validator knows nothing about `AddValidation`, class-based rules or `PropertyMessages`, and the summary and each input already show the entity's own messages. A form is the summary, the inputs and a Save button.

Bind the Save button to `IsSavable` — `(IsModified || IsNew) && IsValid && !IsBusy`, with no save in flight — so it is enabled for a new entity and disabled while async rules run, while the entity is invalid, and while a save is in flight. The Employee page reads it through its ViewModel's `CanSave`:

<!-- snippet: docs-mud-save-button -->
<a id='snippet-docs-mud-save-button'></a>
```razor
<MudButton Variant="Variant.Filled"
           Color="Color.Primary"
           Disabled="@(!Vm.CanSave)"
           OnClick="SaveAsync"
           Class="mr-2">
    Save
</MudButton>
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L90-L98' title='Snippet source file'>snippet source</a> | <a href='#snippet-docs-mud-save-button' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The save handler is the ViewModel's. It awaits `WaitForTasks()`, checks `IsSavable`, and keeps the instance `Save()` returns. The wait and the check are for a caller that is not behind the bound button; see [A click while a rule is running](#a-click-while-a-rule-is-running).

<!-- snippet: docs-mud-viewmodel-save -->
<a id='snippet-docs-mud-viewmodel-save'></a>
```cs
public bool CanSave => Employee?.IsSavable ?? false;

public async Task Save()
{
    if (Employee is null)
    {
        return;
    }

    await Employee.WaitForTasks();

    if (!Employee.IsSavable)
    {
        return;
    }

    Employee = (IEmployee?)await Employee.Save();
    IsEditing = false;
}
```
<sup><a href='/src/Design/Design.App/ViewModels/EmployeeEditViewModel.cs#L79-L99' title='Snippet source file'>snippet source</a> | <a href='#snippet-docs-mud-viewmodel-save' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`Save()` returns a new instance, so the page's `SaveAsync` calls the ViewModel and then moves its own subscription to that instance. The page code is under [StateHasChanged Integration](#statehaschanged-integration).

A `[Create]` runs paused, so a freshly created entity reports `IsValid == true` until a rule runs: an empty required field has not been validated yet. Running the rules to *validate* a returned object is right here, and it is the developer's choice, made in the `[Create]` — the framework never makes it: a `[Create]` that must not hand back an unvalidated form calls `RunRules()` before returning, so the empty required fields show their messages and `IsSavable` is false until they are filled. A choice made for that operation, never a step every operation ends with. After that, every committed field runs its own rules.

<!-- snippet: skill-run-rules-after-create -->
<a id='snippet-skill-run-rules-after-create'></a>
```cs
[TestMethod]
public async Task Address_InvalidAddressType_IsInvalid()
{
    // Address.Create(street, city, state, zip, type) - the overload
    // AddressList documents as the RIGHT way to copy across aggregates,
    // which nothing called.
    var address = _addressFactory.Create("1 Main St", "Springfield", "IL", "62701", "Vacation");
    await address.WaitForTasks();

    // Factory operations run paused, so no rule has evaluated this data yet -
    // the object reports valid until something asks. This is why a factory
    // method that must not produce invalid objects calls RunRules() itself.
    Assert.IsTrue(address.IsValid, "Rules have not run yet - the factory op was paused");

    await address.RunRules();
    Assert.IsFalse(address.IsValid, "Address type must be Home, Work, or Other");

    // A live edit runs rules automatically
    address.AddressType = "Work";
    await address.WaitForTasks();
    Assert.IsTrue(address.IsValid);
}
```
<sup><a href='/src/Design/Design.Tests/AggregateTests/AggregateCoverageGapTests.cs#L206-L229' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-run-rules-after-create' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Busy State Handling

While an async rule runs, the property's `IsBusy` is true, the entity's `IsBusy` is true, and `IsSavable` is false. The property object's `IsBusy` is per field: it is true while that property has a write or an async rule in flight, so one slow lookup disables one input, not the form. The component disables its input while `IsBusy`; it also accepts a `Disabled` parameter, OR'd with `IsBusy`. The grade select under [Select, Checkbox, Date, Numeric and Autocomplete](#select-checkbox-date-numeric-and-autocomplete) passes one, bound to a fact of the entity: an inactive employee's grade is frozen. You cannot force a field enabled while a rule is running.

<!-- snippet: skill-is-busy -->
<a id='snippet-skill-is-busy'></a>
```cs
[TestMethod]
public async Task AsyncRule_SetsIsBusyUntilItCompletes()
{
    var entity = _scope.GetRequiredService<IBusyStateDemoFactory>().Create();

    entity.Name = "Test";  // triggers the async action rule

    Assert.IsTrue(entity.IsBusy, "The async rule is still running");

    await entity.WaitForTasks();

    Assert.IsFalse(entity.IsBusy);
    Assert.AreEqual("Processed: Test", entity.ComputedValue);
}
```
<sup><a href='/src/Design/Design.Tests/PropertyTests/ValidationStateTests.cs#L52-L67' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-is-busy' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### A click while a rule is running

A Save button bound to `IsSavable` is disabled while an async rule anywhere in the aggregate is running, so a save cannot start with rules in flight. The page needs nothing for this: no debounce, no overlay, no busy flag of its own.

One sequence looks like a race and is not. Text and numeric fields commit on blur. When a user types in a field that has an async rule and clicks Save without leaving the field, the click blurs the field, the rule starts, and the button disables. With a `MudButton` that click is not delivered to the handler, on WebAssembly or on Blazor Server. The user clicks Save again when the rule finishes. That is the expected behaviour, not something to design around.

The handler still awaits `WaitForTasks()` and checks `IsSavable` because it has callers that are not behind the bound button. A test calls it directly. A plain `<button disabled>` on Blazor Server can deliver a click that was sent before the disabled state reached the browser. In both cases the wait lets the rule finish, and the handler saves if the entity is then savable.

## Read-Only Properties

`ReadOnly` is not a parameter you pass: every MudNeatoo input hard-binds it to `EntityProperty.IsReadOnly`, so read-only state is owned by the domain model. There are two sources. A `private set` partial property is read-only on every instance — the recipe for a derived value written by an `AddActionAsync` rule:

<!-- snippet: skill-private-set-property -->
<a id='snippet-skill-private-set-property'></a>
```cs
/// <summary>
/// Demonstrates: Private setter properties with computed values via rules.
/// </summary>
[Factory]
internal partial class PrivateSetPropertyDemo : EntityBase<PrivateSetPropertyDemo>, IPrivateSetPropertyDemo
{
    // Writable properties - external consumers can set these
    public partial int Quantity { get; set; }
    public partial decimal UnitPrice { get; set; }

    // Private-set property - only settable from within the entity
    // The interface exposes only `get;` - consumers see this as read-only
    // MudNeatoo components automatically bind ReadOnly="true"
    public partial decimal ComputedTotal { get; private set; }

    public PrivateSetPropertyDemo(IEntityBaseServices<PrivateSetPropertyDemo> services) : base(services)
    {
        // Rule: when Quantity or UnitPrice changes, recompute Total
        // The rule awaits the generated SetComputedTotal, which writes through
        // SetPrivateValue and returns once the write's own cascade has settled
        RuleManager.AddActionAsync(
            async t => await t.SetComputedTotal(t.Quantity * t.UnitPrice),
            t => t.Quantity,
            t => t.UnitPrice);
    }

    [Create]
    public void Create() { }
}
```
<sup><a href='/src/Design/Design.Domain/PropertySystem/PropertyBasics.cs#L167-L197' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-private-set-property' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`IValidateProperty.MarkReadOnly()` locks one property on one instance, permanently. The entity calls it during `[Fetch]` from a server-side permission service, so the same field is editable for one user and read-only for another, and the component renders accordingly without configuration:

<!-- snippet: skill-mark-read-only -->
<a id='snippet-skill-mark-read-only'></a>
```cs
[Remote]
[Fetch]
internal void Fetch(int id, [Service] IFieldLevelAuthRepository repository, [Service] ISalaryPermission permission)
{
    var data = repository.GetById(id);
    Name = data.Name;
    Salary = data.Salary;
    Department = data.Department;

    // Field-level authorization: lock down Salary if user lacks permission
    if (!permission.CanEditSalary)
    {
        this["Salary"].MarkReadOnly();
    }
}
```
<sup><a href='/src/Design/Design.Domain/PropertySystem/FieldLevelAuthorization.cs#L58-L74' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mark-read-only' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Read-only components stay visually enabled but reject edits. View/edit mode switching is therefore a Razor conditional between MudNeatoo inputs and plain `MudText`, not a `ReadOnly` toggle.

## Select, Checkbox, Date, Numeric and Autocomplete

Every input binds the same way; only the wrapped component changes. Each one commits through `SetValue`, so rules run and `PropertyMessages` display without any handler code.

A select's options are `MudSelectItem` children, each a value of the property's type; selecting one assigns it. Here the property is a `record` value object:

<!-- snippet: skill-mud-select -->
<a id='snippet-skill-mud-select'></a>
```razor
@* A record bound through MudNeatoo: the options are values, and
   selecting one assigns it. Disabled binds a business fact as it
   is - an inactive employee's grade is frozen - with no
   condition of the page's own. T is the record type: Razor-generated code
   cannot carry a nullable annotation. *@
<MudNeatooSelect T="PayGrade"
                 EntityProperty="@Vm.Employee[nameof(IEmployee.Grade)]"
                 Disabled="@(!Vm.Employee.IsActive)"
                 Class="mb-3">
    @foreach (var grade in Vm.Grades)
    {
        <MudSelectItem T="PayGrade" Value="@grade">@grade.Code</MudSelectItem>
    }
</MudNeatooSelect>
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L60-L75' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-select' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A checkbox binds a `bool` property:

<!-- snippet: skill-mud-checkbox -->
<a id='snippet-skill-mud-checkbox'></a>
```razor
<MudNeatooCheckBox T="bool" EntityProperty="@Vm.Employee[nameof(IEmployee.IsActive)]" Label="Active" Class="mb-3" />
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L56-L58' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-checkbox' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A date picker binds a `DateTime?` property. `MudNeatooTimePicker` binds `TimeSpan?` and `MudNeatooDateRangePicker` binds `DateRange`.

<!-- snippet: skill-mud-date-picker -->
<a id='snippet-skill-mud-date-picker'></a>
```razor
<MudNeatooDatePicker EntityProperty="@Vm.Employee[nameof(IEmployee.HireDate)]"
                     MaxDate="@DateTime.Today"
                     DateFormat="yyyy-MM-dd"
                     Editable="true"
                     Class="mb-3" />
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L40-L46' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-date-picker' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A numeric field:

<!-- snippet: skill-mud-numeric-field -->
<a id='snippet-skill-mud-numeric-field'></a>
```razor
<MudNeatooNumericField T="decimal"
                       EntityProperty="@Vm.Employee[nameof(IEmployee.Salary)]"
                       Adornment="Adornment.Start"
                       AdornmentText="$"
                       Class="mb-3" />
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L48-L54' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-numeric-field' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`MudNeatooAutocomplete<T>` binds the same way and takes a `SearchFunc` that supplies the candidates.

Range and format constraints are validation attributes on the property, not component parameters: the component displays what the rule reports.

<!-- snippet: skill-validation-attributes -->
<a id='snippet-skill-validation-attributes'></a>
```cs
[Required(ErrorMessage = "Product name is required")]
[StringLength(100)]
public partial string? ProductName { get; set; }

[Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10000")]
public partial int Quantity { get; set; }

[Range(0.01, 1000000, ErrorMessage = "Unit price must be positive")]
public partial decimal UnitPrice { get; set; }
```
<sup><a href='/src/Design/Design.Domain/Aggregates/OrderAggregate/OrderItem.cs#L32-L42' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-validation-attributes' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Change Tracking in Forms

The components do not bind `IsModified`; the page does, for two different purposes. The Save button binds `IsSavable`. An unsaved-changes prompt binds `IsModified`, which answers "would discarding this lose work?" — and is deliberately false for a freshly created entity, so the prompt stays quiet until the user edits something while the Save button is already enabled through `IsNew`:

<!-- snippet: skill-create-is-new-not-modified -->
<a id='snippet-skill-create-is-new-not-modified'></a>
```cs
[TestMethod]
public void Create_SetsIsModifiedFalse_ButStillSavable()
{
    // Arrange & Act
    var entity = _factory.Create();

    // Assert - IsNew and IsModified answer different questions. A created
    // entity needs inserting (IsNew), but holds no user work (not modified),
    // so unsaved-changes guards stay quiet on it. Savability comes from the
    // IsNew term. A [Create] that IS the user's work opts in with
    // MarkModified() in its body.
    Assert.IsTrue(entity.IsNew, "New entity should have IsNew=true");
    Assert.IsFalse(entity.IsModified, "New entity holds no user work");
    Assert.IsTrue(entity.IsSavable, "...but it is savable, so the Insert can happen");
}
```
<sup><a href='/src/Design/Design.Tests/BaseClassTests/EntityBaseTests.cs#L43-L59' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-create-is-new-not-modified' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A fetched entity is a clean baseline; the first edit marks the property and the entity modified, and the state cascades from children to the root:

<!-- snippet: skill-fetch-then-modify -->
<a id='snippet-skill-fetch-then-modify'></a>
```cs
[TestMethod]
public async Task Fetch_ThenModify_IsModified()
{
    // Arrange
    var entity = await _factory.Fetch(1);

    // Act
    entity.Name = "Changed";

    // Assert
    Assert.IsTrue(entity.IsModified, "Entity should be modified after change");
    Assert.IsTrue(entity["Name"].IsModified, "Name property should be modified");
}
```
<sup><a href='/src/Design/Design.Tests/PropertyTests/StatePropertyTests.cs#L74-L88' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-fetch-then-modify' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

<!-- snippet: skill-is-savable -->
<a id='snippet-skill-is-savable'></a>
```cs
[TestMethod]
public async Task FetchedEntity_NotSavableWhenUnmodified()
{
    // Arrange
    var entity = await _factory.Fetch(1);

    // Assert
    Assert.IsFalse(entity.IsNew);
    Assert.IsFalse(entity.IsModified);
    Assert.IsFalse(entity.IsSavable, "Unmodified fetched entity should not be savable");
}

[TestMethod]
public async Task FetchedEntity_IsSavableWhenModified()
{
    // Arrange
    var entity = await _factory.Fetch(1);

    // Act
    entity.Name = "Updated Name";

    // Assert
    Assert.IsFalse(entity.IsNew);
    Assert.IsTrue(entity.IsModified);
    Assert.IsTrue(entity.IsValid);
    Assert.IsTrue(entity.IsSavable, "Modified valid entity should be savable");
}
```
<sup><a href='/src/Design/Design.Tests/FactoryTests/SaveTests.cs#L69-L97' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-is-savable' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Customizing Component Appearance

Each component forwards a curated set of its wrapped MudBlazor component's parameters — `Variant`, `Margin`, `HelperText`, `Adornment`, `AdornmentText`, `Class`, `Lines`, and others — not every parameter (`MudNeatooTextField` has no `Mask` or `Label`, for example: the label is `DisplayName`). `ReadOnly` and `Disabled` are never forwarded as-is (see above). A parameter that is not forwarded means manual binding for that field. The text fields under [Basic Property Binding](#basic-property-binding) pass `Variant` and `Class`.

`MudNeatooTextField` also forwards `UserAttributes` (`Dictionary<string, object>`), which MudBlazor spreads onto the native `<input>`/`<textarea>` — the escape hatch for `spellcheck`, inline `style` and other attributes with no typed parameter. The notes field passes it, with the multi-line parameters:

<!-- snippet: skill-mud-multiline -->
<a id='snippet-skill-mud-multiline'></a>
```razor
@* A textarea that grows with its content up to 20 lines, with the
   browser's spellcheck - an HTML attribute MudBlazor has no
   parameter for, passed through UserAttributes. *@
<MudNeatooTextField T="string"
                    EntityProperty="@Vm.Employee[nameof(IEmployee.Notes)]"
                    Lines="4"
                    Sizing="InputSizing.Auto"
                    MaxLines="20"
                    UserAttributes="@(new() { ["spellcheck"] = "true" })"
                    Class="mb-3" />
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L77-L88' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-multiline' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Property Extensions

`Neatoo.Blazor.MudNeatoo.Extensions.EntityPropertyExtensions` adapts an `IEntityProperty` to a standard MudBlazor input's validation surface for the manual-binding case: `GetErrorText()` joins the property's messages into one string, `HasErrors()` is true when any message exists, and `GetValidationFunc<T>()` returns a `Func<T, IEnumerable<string>>` suitable for a `MudTextField.Validation` parameter. They read `PropertyMessages`; they do not run rules.

## Two-Way Binding

MudNeatoo components use Blazor's two-way binding, but against the property object, so a change flows through the whole Neatoo pipeline:

1. User commits a value (blur for text and numeric fields; change for the others)
2. Component calls `IEntityProperty.SetValue(value)` with `ChangeReason.UserEdit`. The property reports the write to its entity, which registers it in its running tasks and passes it up through `Parent`, so `WaitForTasks()` on the entity or the root waits for it
3. The property and the entity are marked modified; `PropertyChanged` fires on both
4. RuleManager runs the rules whose trigger is this property (sync first, then async; the property is `IsBusy` meanwhile)
5. Each rule stores its messages on the trigger property under its id
6. `IsValid`, `IsModified`, `IsBusy`, `IsSavable` recalculate and cascade to the aggregate root
7. The property object raises `PropertyChanged` for its metadata; the component re-renders

## StateHasChanged Integration

Blazor does not observe `INotifyPropertyChanged` on its own. A MudNeatoo component subscribes to its property object's `PropertyChanged` in `OnInitialized` and calls `InvokeAsync(StateHasChanged)` when `PropertyMessages`, `IsValid`, `IsBusy` or `IsReadOnly` change (most also on `Value`; `MudNeatooTextField` leaves the value display to MudBlazor's own binding). Components unsubscribe in `Dispose`.

Anything else on the page that shows entity state — a `MudText` bound to `@order.TotalAmount`, the Save button's `Disabled` — re-renders only because the page subscribes to the entity's `PropertyChanged` (for `IsSavable`, `IsValid`, `IsBusy`, `IsModified` and its own properties) and calls `StateHasChanged`; a view-only page with no form has to subscribe itself. A derived value therefore lives in the domain as a rule-written `private set` property, which raises the event the page needs; computing it in a `PropertyChanged` handler in the page is business logic in the UI.

The Employee page shows the Save button and the view-mode text, so it subscribes to the employee's own `PropertyChanged`, and it moves the subscription when Save or Cancel leaves the ViewModel holding a new instance:

<!-- snippet: skill-mud-page-code -->
<a id='snippet-skill-mud-page-code'></a>
```razor
@code {
    [Parameter] public Guid? Id { get; set; }

    private IEmployee? _subscribed;

    protected override async Task OnParametersSetAsync()
    {
        if (Id is Guid id)
        {
            await Vm.Load(id);
        }
        else
        {
            Vm.New();
        }

        Resubscribe();
    }

    // The input components subscribe to their own property wrappers. The Save
    // button and the view-mode text read the employee itself, so the page
    // re-renders on the employee's own PropertyChanged: its own properties and
    // meta flags. It has no child list, so nothing else is needed.
    private void Resubscribe()
    {
        if (_subscribed is not null)
        {
            _subscribed.PropertyChanged -= OnEntityChanged;
        }

        _subscribed = Vm.Employee;

        if (_subscribed is not null)
        {
            _subscribed.PropertyChanged += OnEntityChanged;
        }
    }

    // Save and Cancel each leave the ViewModel holding a new instance.
    private async Task SaveAsync()
    {
        await Vm.Save();
        Resubscribe();
        StateHasChanged();
    }

    private async Task CancelAsync()
    {
        await Vm.CancelEdit();
        Resubscribe();
        StateHasChanged();
    }

    private void OnEntityChanged(object? sender, PropertyChangedEventArgs e) => InvokeAsync(StateHasChanged);

    public void Dispose()
    {
        if (_subscribed is not null)
        {
            _subscribed.PropertyChanged -= OnEntityChanged;
        }
    }
}
```
<sup><a href='/src/Design/Design.App/Pages/EmployeeEdit.razor#L113-L177' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-mud-page-code' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The event it subscribes to:

<!-- snippet: skill-property-changed -->
<a id='snippet-skill-property-changed'></a>
```cs
[TestMethod]
public void Property_SetTriggersPropertyChanged()
{
    // Arrange
    var entity = _factory.Create();
    var changedProperties = new List<string>();
    entity.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName!);

    // Act
    entity.Name = "Test";

    // Assert
    Assert.IsTrue(changedProperties.Contains("Name"));
}
```
<sup><a href='/src/Design/Design.Tests/PropertyTests/PropertyBasicsTests.cs#L45-L60' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-property-changed' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

For state that depends on descendants by name, subscribe to `NeatooPropertyChanged`, whose `FullPropertyName` is the dotted path from the root (`"Items.LineTotal"`); this is what `NeatooValidationSummary` uses.

<!-- snippet: skill-neatoo-property-changed -->
<a id='snippet-skill-neatoo-property-changed'></a>
```cs
[TestMethod]
public async Task NeatooPropertyChanged_CarriesFullNameAndReason()
{
    var entity = _factory.Create();
    var received = new List<Neatoo.NeatooPropertyChangedEventArgs>();
    entity.NeatooPropertyChanged += args =>
    {
        received.Add(args);
        return Task.CompletedTask;
    };

    entity.Name = "Test";
    await entity.WaitForTasks();

    var nameEvent = received.Single(e => e.PropertyName == "Name");
    Assert.AreEqual("Name", nameEvent.FullPropertyName, "A dotted path for descendants; the bare name here");
    Assert.AreEqual(Neatoo.ChangeReason.UserEdit, nameEvent.Reason, "A setter outside a factory operation is a user edit");
}
```
<sup><a href='/src/Design/Design.Tests/PropertyTests/PropertyBasicsTests.cs#L62-L81' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-neatoo-property-changed' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Awaiting inside a NeatooPropertyChanged handler

A `NeatooPropertyChanged` handler returns a `Task`, and the framework awaits every subscriber's task as part of the write that raised the event. A write is not over while any handler of it is still running. The write, with the handler inside it, is one of the running tasks of the object that was written to and of every parent up to the root.

So a `NeatooPropertyChanged` handler must not await `WaitForTasks()`, `RunRules(RunRulesFlag)` or `Save(token)` on any object the write is registered with: the object written to and everything above it. That covers the handler's own object and its parents, and it covers a child: a handler on the root that hears a child's change must not await that child's `WaitForTasks()` either. Each of these calls waits for the object's running tasks. Once the write is in flight, that wait includes the handler itself: it never completes, the object stays busy, and no exception is thrown. The order in which handlers subscribed makes no difference.

The handler in the test above does its work and returns; the test awaits `WaitForTasks()` outside it. `NeatooValidationSummary`'s handler calls `InvokeAsync(StateHasChanged)` and returns a completed task. Code that needs settled state belongs in a UI event handler, which is not part of any write: a Save button's click handler awaits `WaitForTasks()` and then reads `IsSavable`.

## Using Standard MudBlazor Components

For a control without a MudNeatoo wrapper, or a parameter that is not forwarded (a `Mask`, for example), bind the MudBlazor component to the property object by hand. Read the value, call `SetValue` from `ValueChanged`, and bind the messages, `IsBusy` and `IsReadOnly` yourself — this is what the components do internally. This pattern needs only `IValidateProperty`, so it is also how a `ValidateBase` object is bound. The block below binds an input model's property; on an entity property, `DisplayName` supplies the label.

<!-- snippet: skill-input-model-manual-binding -->
<a id='snippet-skill-input-model-manual-binding'></a>
```razor
@* MudNeatoo fields take an IEntityProperty; an input model's properties are
   IValidateProperty, so the page binds the property object by hand: the value,
   then the messages, busy and read-only state the property object carries; the value commits through SetValue, as MudNeatoo does. *@
@{ var name = _model[nameof(IDemoInputModel.Name)]; }
<MudTextField T="string"
              Label="Name"
              Value="@_model.Name"
              ValueChanged="@(async (string v) => await name.SetValue(v))"
              Error="@(!name.IsValid)"
              ErrorText="@string.Join(" ", name.PropertyMessages.Select(m => m.Message))"
              Disabled="@name.IsReadOnly" />
@if (name.IsBusy)
{
    <MudProgressLinear Indeterminate="true" />
}
```
<sup><a href='/src/Design/Design.App/Pages/InputModelPage.razor#L13-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-input-model-manual-binding' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`SetValue` runs the same rules as the property setter but returns a `Task`, so the handler can await them. A `MudTextField` commits when it loses focus unless `Immediate` is set. Leave it unset on a manually bound field: a field that sets the property on every keystroke runs the rules on every keystroke.

<!-- snippet: skill-set-value -->
<a id='snippet-skill-set-value'></a>
```cs
[TestMethod]
public async Task SetValue_IsTheAwaitablePath()
{
    var entity = _factory.Create();

    // The property setter runs the same rules but returns no Task.
    // A component that needs to await the rules calls SetValue.
    await entity["Name"].SetValue("Manual Value");

    Assert.AreEqual("Manual Value", entity.Name);
    Assert.IsTrue(entity["Name"].IsValid);
}
```
<sup><a href='/src/Design/Design.Tests/PropertyTests/PropertyBasicsTests.cs#L111-L124' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-set-value' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Performance Considerations

- Rules run when a value commits. The MudNeatoo text and numeric fields already commit on blur; for a manually bound `MudTextField`, use `Immediate="false"` rather than debouncing.
- Before reading `IsValid` or saving in code, `await entity.WaitForTasks()`. `RunRules()` is a forced re-run, not the step that makes validity current.
- `PauseAllActions()` on a live entity stops rules and `PropertyChanged` for the duration of the `using` block. Nothing is queued: disposing it does not replay events or run the skipped rules, and on an entity a property set while paused is **not marked modified**, so a paused user edit on a fetched entity is silently not saved. Never use it inside a factory operation (already paused; disposing resumes early).

<!-- snippet: skill-pause-all-actions -->
<a id='snippet-skill-pause-all-actions'></a>
```cs
[TestMethod]
public void Gotcha4_PausedPropertyChanges_DoNotTriggerRules()
{
    // Arrange
    var factory = _scope.GetRequiredService<IGotcha4DemoFactory>();
    var entity = factory.Create();

    // Act - Modify properties while paused
    using (entity.PauseAllActions())
    {
        entity.Quantity = 10;
        entity.Price = 5.00m;
    }
    // ResumeAllActions() is called, but rules don't automatically run

    // Assert - Total is NOT calculated
    Assert.AreEqual(0m, entity.Total, "Total should be 0 - rules did not run while paused");
}
```
<sup><a href='/src/Design/Design.Tests/GotchaTests/CommonGotchaTests.cs#L177-L196' title='Snippet source file'>snippet source</a> | <a href='#snippet-skill-pause-all-actions' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

- Consider virtualization (`MudVirtualize`) for long lists of input components.

## Blazor WASM Project Structure

Keep EF Core out of the client by splitting data access into two projects: a **Dal** project with the repository interfaces and row types (no EF Core packages), and an **Ef** project that implements them with EF Core. The domain project references Dal only; the server references the domain, Ef and the client; the client references the domain and MudNeatoo. Nothing in the client's reference graph reaches Ef, so a `[Service]` repository parameter resolves only on the server and the domain's `[Remote]` operations and `[Remote, Execute]` commands are the only paths from the client to that code. This is the layout the Person example in the Neatoo repository uses; it is a description of one working arrangement, not a framework requirement.

```xml
<!-- Domain.csproj — repository interfaces only -->
<ItemGroup>
  <ProjectReference Include="..\Dal\Dal.csproj" />
</ItemGroup>

<!-- Ef.csproj — EF Core and the implementations -->
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" />
  <ProjectReference Include="..\Dal\Dal.csproj" />
</ItemGroup>

<!-- Server.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Client\Client.csproj" />
  <ProjectReference Include="..\Domain\Domain.csproj" />
  <ProjectReference Include="..\Ef\Ef.csproj" />
</ItemGroup>

<!-- Client.csproj -->
<ItemGroup>
  <ProjectReference Include="..\Domain\Domain.csproj" />
</ItemGroup>
```

---

**UPDATED:** 2026-11-29
