---

# Townhouse System

The Townhouse system lets GMs convert any static building in the world into a player-purchasable home. Each property is controlled by a single sign item that owns its region, access lists, lockdown/secures, and sale state.

> **New to the system?** Start with `TownHouse_README.txt` in the package for the quick GM setup walkthrough. This page covers how it works under the hood and how to extend it.

---

## Contents

- [Installation](#installation)
- [GM Setup](#gm-setup)
- [Player Features](#player-features)
- [The Access Model](#the-access-model)
- [Architecture](#architecture)
- [Key Methods](#key-methods)
- [Configuration](#configuration)
- [Common Tasks](#common-tasks)
- [Gotchas & Behaviour Notes](#gotchas--behaviour-notes)

---

## Installation

Drop three files into the same folder — for example `Scripts/Custom Commands/Townhouses/`:

| File | Contains |
|------|----------|
| `TownHouseController.cs` | Enums, utilities, `TownHouseRegion`, GM bound targets, and the controller item itself |
| `TownHouseSignGump.cs` | Player-facing sign gump, all targets (lockdown, secure, transfer, list management) |
| `TownHouseSystem.cs` | Static registry, `TownHouseConfig`, `[TownHouses` command, GM index gump |

Four additional core files must be patched so addon deeds can be placed inside townhouse regions:

- `BaseAddonDeed.cs`
- `Mannequin.cs`
- `Steward.cs`
- `DaviesLocker.cs`

Without these patches, players get *"You can only place this in a house that you own"* when using deeds inside a townhouse.

> The patch files are modified ServUO core files. Copy and paste these files into ServUO, replacing the original files.

---

## GM Setup

The short version — full details are in `TownHouse_README.txt`.

1. `[add TownHouseController` to place the sign
2. Set it immovable (`set movable false` or `[props`) so it survives a restart
3. Double-click the sign → **Set Bounds** → target two opposite corners
4. Optionally **Highlight Bounds** to verify the region (auto-deletes after 30s)
5. Set **Price**, **Locks**, and **Z-Range** → **Apply Settings**
6. **Cycle State** to `Purchasable`
7. Optionally set **Wipe Policy** (default `LeaveAsIs`)

Once complete, single-clicking the sign shows `For Sale: N gp`.

### Managing existing townhouses

`[TownHouses` opens the Global Index Gump, listing every registered townhouse with its map, coordinates, state, and owner. Each row has three actions:

| Action | Effect |
|--------|--------|
| **Go** | Teleports you to the sign |
| **Open** | Opens the sign gump for that property |
| **Evict** | Clears the owner, resets to `Purchasable`, wipes all access lists. Items stay in place but immovable. |

---

## Player Features

### Purchasing

When a property is `Purchasable` and unowned, double-clicking the sign lets a player buy it. Gold is drawn from their bank via `Banker.Withdraw`. There is no deed item — ownership is assigned directly to the controller.

Purchase is blocked if:

- The sign has no bounds set
- The property already has an owner
- State is not `Purchasable`
- The buyer is at the townhouse ownership cap (default **3**)
- The buyer lacks the gold in bank

On success, `TownHouseState` flips to `Transferable` and `TownHouseSystem.OnPurchased` fires.

### Item security

Available to Friends and above from the sign gump:

| Action | Effect | Minimum access |
|--------|--------|----------------|
| **Lockdown Item** | Sets `Movable = false`, adds to `Lockdowns` | Friend |
| **Secure Container** | Sets `Movable = false` and `IsSecure = true`, adds to `Secures` | Friend |
| **Release Item** | Returns item to movable/accessible | **Co-Owner** |

Secured items show `Secured` in their tooltip and are blocked at the region level — see [The Access Model](#the-access-model).

### Player-to-player sale

The owner can list their property for sale at any price. Any player can then buy it directly from the sign; the gold is deposited to the seller's bank via `GiveSaleProceeds`, which cascades through bank deposit → bank box check → backpack → world drop.

### Transfer and abandon

- **Transfer** (only while state is `Transferable`) — targets another player and hands over full ownership. All access lists are cleared.
- **Abandon** — clears ownership immediately and resets to `Purchasable`. Equivalent to a GM eviction.

---

## The Access Model

Access is hierarchical. `TownHouseController.IsFriend()` is the single gate used by the region for entry and by the gump for item actions.

```
Owner  →  Co-Owner  →  Friend  →  Everyone else
```

| Level | Can do |
|-------|--------|
| **Owner** | Everything. Add/remove Co-Owners, sell, transfer, abandon, toggle public/private |
| **Co-Owner** | Add/remove Friends and Bans, release lockdowns/secures |
| **Friend** | Enter a private house, lockdown items, secure containers, open secured items |
| **Banned** | Blocked from the region entirely, regardless of public/private |
| **Everyone else** | Can only enter if the house is set to Public |

Lists are mutually exclusive in one direction: adding someone as a Co-Owner or Banning them removes them from the Friends list. See [Gotchas](#gotchas--behaviour-notes) for the exception.

### Account vs character ownership

`TownHouseConfig.UseAccountOwnership` (default `false`) controls this:

- `false` — ownership is per-character
- `true` — `SameAccount()` is consulted in `IsOwner` and `IsCoOwner`, so **every character on the owner's account becomes a Co-Owner**

Note that this only affects `IsOwner` and `IsCoOwner`. The `Friends` list is always matched by exact `Mobile` reference, so friends don't inherit across an account.

---

## Architecture

### The controller is the property

Everything hangs off the `TownHouseController` item. There's no XML, no external region file, no separate deed. Delete the sign and the property ceases to exist; move it and the region follows via `OnMapChange`.

State held on the controller:

| Group | Fields |
|-------|--------|
| Geometry | `Rect`, `MinZ`, `MaxZ`, `RegionName`, `RegionPriority` |
| Economy | `PurchasePrice`, `OwnerSaleActive`, `OwnerSalePrice`, `State`, `WipePolicy` |
| Ownership | `Owner`, `CoOwners`, `Friends`, `Bans` |
| Items | `LockdownLimit`, `Lockdowns`, `Secures`, `IsPublic` |

### Region priority

`TownHouseRegion` is created with `RegionPriority = 60`.

This is deliberate and worth preserving: `GuardedRegion` and `TownRegion` both sit at priority 50, so a townhouse placed inside a city needs to outrank them in order for its `OnMoveInto` ban checks and `OnDoubleClick` secured-container checks to be consulted at all.

The deserializer also clamps any stored priority below 60 back up to 60, so old saves are corrected automatically.

### What the region overrides

| Override | Behaviour |
|----------|-----------|
| `OnMoveInto` | Staff always pass. Unowned properties allow entry. Bans always block. Private properties block non-friends. |
| `OnDoubleClick` | Blocks non-friends from opening anything in `Secures` |
| `GetLogoutDelay` | Returns `TimeSpan.Zero` — instant logout inside the region |

### Registry and lifecycle

`TownHouseSystem` is a static registry backed by a `List<TownHouseController>`.

- The constructor registers the controller
- `OnAfterSpawn` re-registers and ensures the region exists
- `OnDelete` unregisters and removes the region
- `EventSink.WorldLoad` triggers `Rebuild()`, which scans `World.Items` for controllers — the authoritative rebuild after a restart

`Rebuild()` is what makes the system resilient: even if registration is missed during deserialization, the world load pass catches everything.

---

## Key Methods

All on `TownHouseController`.

### Transactions

| Method | Notes |
|--------|-------|
| `TryPurchase(Mobile)` | GM-set price, bank withdrawal, cap check |
| `TryPurchaseFromOwner(Mobile)` | Player-set price, pays seller, refunds buyer if payout fails |
| `TryBeginSale(Mobile, int)` | Owner-only, price must be > 0 |
| `TryCancelSale(Mobile)` | Owner or GM |
| `TryTransfer(Mobile, Mobile)` | Requires `Transferable` state, cap check on recipient |
| `TryAbandon(Mobile)` | Owner or GM, calls `EvictOwner()` |
| `EvictOwner()` | The canonical reset — used by both abandon and GM evict |

### Items

| Method | Minimum access |
|--------|----------------|
| `TryLockdown(Mobile, Item)` | Friend, under lockdown limit, item must be inside bounds |
| `TrySecure(Mobile, Item)` | Friend, item must be inside bounds |
| `TryRelease(Mobile, Item)` | Co-Owner |

All three verify `IsInside(item.Location, item.Map)` first, which requires the item to be on the same map as the sign and inside the 3D bounds.

### Access lists

`TryAddFriend`, `TryAddCoOwner`, `TryBan`, `TryRemoveFriend`, `TryRemoveCoOwner`, `TryUnban` — each enforces its own permission level and list exclusivity.

### GM

| Method | Effect |
|--------|--------|
| `SetBounds(rect, minZ, maxZ, name)` | Rebuilds the region |
| `ApplySettings(price, lockLimit, minZ, maxZ)` | Rebuilds the region |
| `CycleState()` | Toggles `Purchasable` ↔ `Transferable` |
| `ToggleWipePolicy()` | Toggles `LeaveAsIs` ↔ `WipeItemsInBounds` |
| `ShowHighlight(mobile, duration)` | Places temporary boundary markers |

---

## Configuration

`TownHouseConfig` in `TownHouseSystem.cs` is a plain static class — there's no `.cfg` file, so changes require a recompile.

```csharp
public static bool UseAccountOwnership = false;
public static int HighlightStep = 2;
public static TimeSpan HighlightDuration = TimeSpan.FromSeconds(30);
public static int MaxOwnedHouses = 3;
```

| Setting | Effect |
|---------|--------|
| `UseAccountOwnership` | Per-account instead of per-character ownership |
| `HighlightStep` | Tile spacing for `ShowHighlight` — higher is cheaper but sparser |
| `HighlightDuration` | How long boundary markers persist |
| `MaxOwnedHouses` | Ownership cap, enforced on purchase, transfer, and player sale |

Per-property values (price, lockdown limit, Z-range) are set through the GM panel on the sign gump and serialized on the controller.

---

## Common Tasks

### Change the default price or lockdown limit for new properties

Edit the constructor in `TownHouseController.cs`:

```csharp
PurchasePrice = 250000;
LockdownLimit = 1500;
```

Existing properties keep their serialized values.

### Raise or remove the ownership cap

Change `MaxOwnedHouses` in `TownHouseConfig`. The check appears in three places — `TryPurchase`, `TryTransfer`, and `TryPurchaseFromOwner` — all reading from the same constant, so one edit is enough.

### Add a new access list

You'd need to: add the `List<Mobile>` field, serialize/deserialize it, add an `Is*` helper, add `TryAdd*`/`TryRemove*` methods with exclusivity rules, add a `PAGE_*` constant and `BuildList` case in the sign gump, and decide whether the region's `OnMoveInto` should consult it.

### Change what happens on purchase

`TownHouseSystem.Initialize()` wires an example handler:

```csharp
OnPurchased += (house, player) =>
{
    player.PlaySound(0x5A7);
    player.SendMessage("The property deed has been registered in your name.");
};
```

Add your own subscriptions alongside it. `OnEvicted` is available as a second hook.

### Add a new item type that can be secured

`TrySecure` accepts any `Item` — the gating is `IsInside`, not type. If you want to restrict or expand what's securable, add a type check there. The `VirtualStorageChest` mentioned in the ITEMS doc works because it's a container, not because of any special-casing.

---

## Gotchas & Behaviour Notes

These are things worth knowing before you debug something that looks like a bug.

### The release button is visible to Friends but requires Co-Owner

The sign gump shows **Release Item** whenever `IsFriend(from)` is true, but `TryRelease` requires Co-Owner or above. A Friend clicking it gets *"You must be at least a Co-Owner to release items."* Consider gating the button on `IsCoOwner` if this causes confusion.

### `TryAddFriend` does not clear bans

The packaged README states that adding a player to any list removes them from all others, with the example *"adding a banned player as a Friend removes them from the ban list."*

In the current code that's only true in one direction:

| Method | Clears |
|--------|--------|
| `TryAddCoOwner` | Friends, Bans ✓ |
| `TryBan` | Friends, CoOwners ✓ |
| `TryAddFriend` | **Nothing** ✗ |

So a banned player added as a Friend stays on the ban list and remains blocked by `OnMoveInto`, since `IsBanned` is checked before `IsFriend`. Either add `Bans.Remove(target)` to `TryAddFriend`, or update the README.

### Lockdowns never set `IsLockedDown`

`TryLockdown` sets `Movable = false` and adds to the `Lockdowns` list, but leaves `IsLockedDown = false`. This is intentional — the comment in `EvictOwner` explains the reasoning, and the effect is that the engine never treats the item as belonging to a house owner. `TryRelease` clears the flag anyway for safety.

The visible consequence: on eviction, items stay physically immovable until the next owner re-locks or releases them.

### Highlight tiles can survive a restart

`TownHouseHighlightTile` self-deletes via `Timer.DelayCall`, but the timer isn't restored on deserialize. If the server goes down within the 30-second window, the markers persist as permanent world items.

If you see stray `boundary marker` items, they're from an interrupted highlight. `[remove` or `[delete` works.

### `Rentable` is vestigial

`TownHouseState` includes a `Rentable` value, but `CycleState()` only toggles between `Purchasable` and `Transferable`. Rent-related fields (`RentPrice`, `RentDays`, `RentPaidUntil`) were removed in serialization version 3 and are read-and-discarded for older saves. Don't build on `Rentable` without implementing the rest.

### Version-0 saves get different defaults

The deserializer's `version < 1` fallback branch sets `LockdownLimit = 125` and `RegionPriority = 50`, which don't match the constructor's values. Only relevant if you're loading very old data — the priority is clamped to 60 on the `version >= 1` path.

### Bounds and Z-range

`SetBounds` doesn't validate that the rectangle is sane or that `minZ < maxZ`. A property with inverted Z values will silently have no usable interior — `In3DRange` will never match. Use **Highlight Bounds** to confirm before opening a property for sale.

---

## Related Pages

- `TownHouse_README.txt` — packaged quick-start guide
- *Resource Storage Chests* — the containers most commonly secured inside townhouses

---