# Release Notes

## Current Version

**Neatoo 0.39.0** (2026-11-29)

---

## Highlights

New features, breaking changes, and significant bug fixes.

> **0.32.0 does not exist** and **0.33.0 was never released on its own.** The list-state work was
> numbered 0.32.0 in development and renumbered to 0.34.0 when 0.33.0 merged ahead of it; 0.33.0 was
> then never tagged, so both changesets shipped together in 0.34.0. A `—` date means the version has
> a release note but no package of its own.

| Version | Date | Type | Summary |
|---------|------|------|---------|
| [0.39.0](v0.39.0.md) | 2026-11-29 | **Breaking** | `Neatoo.Rules.RuleProxy` removed: a public class nothing in Neatoo used |
| [0.38.0](v0.38.0.md) | 2026-11-26 | **Breaking** | Generated getters and the library compile clean with nullable on: no CS8603 from a non-nullable reference partial; `Save()` returns `Task<IEntityBase?>` |
| [0.37.1](v0.37.1.md) | 2026-11-26 | Fix | A second `Save()` while the first is in flight is refused, and `IsSavable` is false for the length of a save: a double-click no longer sends two inserts |
| [0.37.0](v0.37.0.md) | 2026-11-25 | **Breaking** | One record of async work: `WaitForTasks()` awaits tasks and no longer freezes a single-threaded page; every write is tracked, whoever makes it; a rule that throws surfaces once and the object recovers |
| [0.36.1](v0.36.1.md) | 2026-11-24 | Fix | A deserialized entity or list handled each property change twice per level: rules ran 2, 4, 8 times up a fetched aggregate |
| [0.36.0](v0.36.0.md) | 2026-11-24 | Feature + Fix | Generated awaitable `Set{Name}`; NEATOO011 flags a rule or verb that assigns; rules trigger on meta state (NEATOO012 guards `IsBusy`); MudNeatoo `Setter` |
| [0.35.0](v0.35.0.md) | 2026-09-29 | Feature + Fix | Custom `EntityProperty<T>` subclasses survive the client round trip: `IsSelfModified` preserved, `ApplyPropertyInfo` is `virtual` |
| [0.34.0](v0.34.0.md) | 2026-09-04 | **Breaking** | `EntityListBase` state machinery: a save carrying deletions no longer swallows the next edit's notification; `list[i] = x` deletes the displaced row instead of orphaning it |
| [0.33.0](v0.33.0.md) | — | **Breaking** | `IsChild` flag removed; root-versus-child is declared in the type system alone. Shipped inside 0.34.0 |
| [0.31.0](v0.31.0.md) | 2026-08-21 | **Breaking** | `IsNew` decoupled from `IsModified` — a created entity is savable but not modified |
| [0.30.2](v0.30.2.md) | 2026-05-24 | Bug Fix + Dependency | `AreSame<P>` uses value equality for reference types — equal-content string writes no longer flip `IsModified`; RemoteFactory 1.6.1 |
| [0.30.1](v0.30.1.md) | 2026-04-14 | Bug Fix | MudNeatooTextField no longer forwards `null` `UserAttributes`; fixes MudBlazor `ArgumentNullException` on init |
| [0.30.0](v0.30.0.md) | 2026-04-13 | Feature | MudNeatooTextField `UserAttributes` escape hatch for native HTML attributes |
| [0.29.0](v0.29.0.md) | 2026-04-13 | Feature + Fix | MudNeatooTextField `Sizing`/`MaxLines`; MudNeatooNumericField no longer clamps to 0 when Min/Max/Step unset |
| [0.28.1](v0.28.1.md) | 2026-04-12 | Bug Fix | `PropertyInfoWrapper` attribute caches thread-safe; fixes shared-wrapper Dictionary corruption under concurrent load |
| [0.28.0](v0.28.0.md) | 2026-04-08 | Feature | `Logger` is now `ILogger<T>` for consumer logging |
| [0.27.0](v0.27.0.md) | 2026-04-06 | Feature | Field-level authorization via `MarkReadOnly()` |
| [0.26.2](v0.26.2.md) | 2026-04-05 | Patch | `Disabled` parameter on all MudNeatoo input components; previously threw `InvalidOperationException` |
| [0.26.1](v0.26.1.md) | 2026-04-04 | Bug Fix | Hash-based rule IDs fix inheritance collision |
| [0.26.0](v0.26.0.md) | 2026-04-04 | Feature | Opt-in trace logging for serialization and factory lifecycle via `[LoggerMessage]` |
| [0.25.0](v0.25.0.md) | 2026-03-29 | **Breaking** | `LazyLoad<T>` renamed to `EntityLazyLoad<T>`, now inheriting RemoteFactory's `LazyLoad<T>` |
| [0.24.0](v0.24.0.md) | 2026-03-23 | Feature | Private setter support in source generator; SetPrivateValue on IValidateProperty |
| [0.23.2](v0.23.2.md) | 2026-03-21 | Patch | Migrate converters to NeatooReferenceResolver.Current API |
| [0.23.1](v0.23.1.md) | 2026-03-21 | Patch | RemoteFactory 0.23.1; shared reference handling, factory fetch NRE fix |
| [0.23.0](v0.23.0.md) | 2026-03-15 | **Breaking** | Revert LazyLoad.Value auto-trigger; Value is passive read; GetAwaiter removed |
| [0.22.0](v0.22.0.md) | 2026-03-14 | **Breaking** | LazyLoad unified into PropertyManager; partial properties, look-through subclasses, no reflection |
| [0.21.0](v0.21.0.md) | 2026-03-13 | Feature | LazyLoad.Value auto-triggers load (reverted in 0.23.0); WaitForTasks awaits LazyLoad children |
| [0.20.1](v0.20.1.md) | 2026-03-13 | Bug Fix | WaitForTasks crash with LazyLoad remote fetch |
| [0.20.0](v0.20.0.md) | 2026-03-12 | Feature | Nullable LazyLoad support |
| [0.19.0](v0.19.0.md) | 2026-03-08 | Dependency | RemoteFactory 0.21.0; [Remote] methods must be internal |
| [0.18.0](v0.18.0.md) | 2026-03-07 | Feature | IL trimming support for Blazor WASM consumers |
| [0.17.0](v0.17.0.md) | 2026-03-07 | **Breaking** | IEntityRoot interface; LazyLoad state propagation fix |
| [0.16.0](v0.16.0.md) | 2026-03-06 | Bug Fix | LazyLoad properties survive client-server serialization |
| [0.15.1](v0.15.1.md) | 2026-03-03 | Bug Fix | IsValid/IsSavable stale during RunRules() in factory operations |
| [0.15.0](v0.15.0.md) | 2026-03-02 | Dependency | RemoteFactory updated to 0.16.1 |
| [0.14.2](v0.14.2.md) | 2026-03-02 | Bug Fix | DI version pinning for net10.0 WASM consumers |
| [0.14.1](v0.14.1.md) | 2026-03-02 | Bug Fix | Blazor WASM publish fix for DI version mismatch |
| [0.14.0](v0.14.0.md) | 2026-03-01 | Dependency | KnockOff and RemoteFactory re-versioned to 0.x.x |
| [0.13.0](v0.13.0.md) | 2026-03-01 | Bug Fix | Stale meta property caches after ResumeAllActions() |
| [0.12.0](v0.12.0.md) | 2026-02-26 | Bug Fix | Dictionary properties survive JSON bridge round-trip |
| [0.11.0](v0.11.0.md) | 2026-01-18 | Feature | LazyLoad&lt;T&gt; wrapper type for async lazy loading |
| [0.10.0](v0.10.0.md) | 2026-01-16 | Feature | Source-generated property backing fields, lazy loading |
| [0.9.3](v0.9.3.md) | 2026-01-13 | Dependency | RemoteFactory 10.9.0; fixes `Save()` failing in `NeatooFactory.Logical` mode |
| [0.8.0](v0.8.0.md) | 2026-01-11 | Feature | `Save(CancellationToken)` on `IEntityBase` |
| [0.7.1](v0.7.1.md) | 2026-01-11 | Patch | List IsValid/IsBusy/IsModified caching optimization |
| [0.7.0](v0.7.0.md) | 2026-01-11 | Feature | Stable rule identification via source generation |
| [0.6.3](v0.6.3.md) | 2026-01-10 | Patch | Generator unit test infrastructure |
| [0.6.2](v0.6.2.md) | 2026-01-10 | Patch | Parameterless constructor for EntityBaseServices<T> (unit testing) |
| [0.6.1](v0.6.1.md) | 2026-01-09 | Patch | KnockOff 10.12.0 upgrade, Moq removed from test projects |
| [0.6.0](v0.6.0.md) | 2026-01-05 | Feature | RemoteFactory upgrade to 10.5.0 with CancellationToken support |
| [0.5.0](v0.5.0.md) | 2026-01-04 | Feature | CancellationToken support for async operations |
| [0.4.0](v0.4.0.md) | 2026-01-04 | Feature | Collapse Base layer - simplified inheritance hierarchy |
| [0.3.0](v0.3.0.md) | 2026-01-03 | Feature | Root property, ContainingList, Delete/Remove consistency |
| [0.2.0](v0.2.0.md) | 2026-01-02 | Feature | Stubbable public interfaces |
| [0.1.1](v0.1.1.md) | 2026-01-01 | Feature | Record support for Value Objects |

---

## All Releases

| Version | Date |
|---------|------|
| [0.39.0](v0.39.0.md) | 2026-11-29 |
| [0.38.0](v0.38.0.md) | 2026-11-26 |
| [0.37.1](v0.37.1.md) | 2026-11-26 |
| [0.37.0](v0.37.0.md) | 2026-11-25 |
| [0.36.1](v0.36.1.md) | 2026-11-24 |
| [0.36.0](v0.36.0.md) | 2026-11-24 |
| [0.35.0](v0.35.0.md) | 2026-09-29 |
| [0.34.0](v0.34.0.md) | 2026-09-04 |
| [0.33.0](v0.33.0.md) | — |
| [0.31.0](v0.31.0.md) | 2026-08-21 |
| [0.30.2](v0.30.2.md) | 2026-05-24 |
| [0.30.1](v0.30.1.md) | 2026-04-14 |
| [0.30.0](v0.30.0.md) | 2026-04-13 |
| [0.29.0](v0.29.0.md) | 2026-04-13 |
| [0.28.1](v0.28.1.md) | 2026-04-12 |
| [0.28.0](v0.28.0.md) | 2026-04-08 |
| [0.27.0](v0.27.0.md) | 2026-04-06 |
| [0.26.2](v0.26.2.md) | 2026-04-05 |
| [0.26.1](v0.26.1.md) | 2026-04-04 |
| [0.26.0](v0.26.0.md) | 2026-04-04 |
| [0.25.0](v0.25.0.md) | 2026-03-29 |
| [0.24.0](v0.24.0.md) | 2026-03-23 |
| [0.23.2](v0.23.2.md) | 2026-03-21 |
| [0.23.1](v0.23.1.md) | 2026-03-21 |
| [0.23.0](v0.23.0.md) | 2026-03-15 |
| [0.22.0](v0.22.0.md) | 2026-03-14 |
| [0.21.0](v0.21.0.md) | 2026-03-13 |
| [0.20.1](v0.20.1.md) | 2026-03-13 |
| [0.20.0](v0.20.0.md) | 2026-03-12 |
| [0.19.0](v0.19.0.md) | 2026-03-08 |
| [0.18.0](v0.18.0.md) | 2026-03-07 |
| [0.17.0](v0.17.0.md) | 2026-03-07 |
| [0.16.0](v0.16.0.md) | 2026-03-06 |
| [0.15.1](v0.15.1.md) | 2026-03-03 |
| [0.15.0](v0.15.0.md) | 2026-03-02 |
| [0.14.2](v0.14.2.md) | 2026-03-02 |
| [0.14.1](v0.14.1.md) | 2026-03-02 |
| [0.14.0](v0.14.0.md) | 2026-03-01 |
| [0.13.0](v0.13.0.md) | 2026-03-01 |
| [0.12.0](v0.12.0.md) | 2026-02-26 |
| [0.11.0](v0.11.0.md) | 2026-01-18 |
| [0.10.0](v0.10.0.md) | 2026-01-16 |
| [0.9.3](v0.9.3.md) | 2026-01-13 |
| [0.8.0](v0.8.0.md) | 2026-01-11 |
| [0.7.1](v0.7.1.md) | 2026-01-11 |
| [0.7.0](v0.7.0.md) | 2026-01-11 |
| [0.6.3](v0.6.3.md) | 2026-01-10 |
| [0.6.2](v0.6.2.md) | 2026-01-10 |
| [0.6.1](v0.6.1.md) | 2026-01-09 |
| [0.6.0](v0.6.0.md) | 2026-01-05 |
| [0.5.0](v0.5.0.md) | 2026-01-04 |
| [0.4.0](v0.4.0.md) | 2026-01-04 |
| [0.3.0](v0.3.0.md) | 2026-01-03 |
| [0.2.0](v0.2.0.md) | 2026-01-02 |
| [0.1.1](v0.1.1.md) | 2026-01-01 |

---

## Version Naming

| Change Type | Version Bump |
|-------------|--------------|
| Breaking changes | Major (0.x → 1.0) |
| New features | Minor (0.1 → 0.2) |
| Bug fixes | Patch (0.1.0 → 0.1.1) |

---

## Links

- [NuGet Package](https://www.nuget.org/packages/Neatoo)
- [GitHub Repository](https://github.com/NeatooDotNet/Neatoo)
