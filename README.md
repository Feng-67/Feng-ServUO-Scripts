# Custom ServUO — Publish 58

> A collection of custom scripts, systems, items, and content for **ServUO Publish 58**. Everything is drop-in ready and documented below.

---

## Table of Contents

- [Compatibility](#compatibility)
- [Corpse Retrieval System](#-corpse-retrieval-system)
- [MyStats Dashboard](#-mystats-dashboard)
- [Free Skills](#-free-skills)
- [Mercenaries](#-mercenaries)
- [Pets & Taming](#-pets--taming)
- [Townhouse System](#-townhouse-system)
- [Virtual Storage System](#-virtual-storage-system)
- [Custom Items](#-custom-items)
- [Commands Quick Reference](#-commands-quick-reference)

---

## Compatibility

- Built and tested for **ServUO Publish 58**.
- **Recommended client version: 7.0.103.0** — older/newer clients can hit incompatible clilocs that crash the server when training skills via NPC gold hand-in.

---

## 🪦 Corpse Retrieval System

A death-recovery framework that teleports ghosts to a retrieval stone, then lets them pull their corpse from anywhere in the world for a gold fee.

| Feature | Detail |
|---|---|
| **Auto teleport prompt** | Dead players logging in are offered a teleport to the stone |
| **Reopen prompt** | `[Rez` (or `[rezstone`) while dead |
| **Location** | (3471, 2601, 10) in Trammel |
| **Resurrection** | Ghosts near or double-clicking the stone are offered a rez |
| **Retrieval** | Double-click stone → confirm 15,000 GP fee → corpse teleported & re-equipped |
| **Fee source** | Backpack → Bank → Bank Box (sequential fallback) |
| **Gold on corpse** | **Destroyed** recursively (nested bags included) before move |
| **Cancellation** | No fee or gold destruction unless payment is confirmed |

**Files:** `CorpseRetrievalStone.cs`, `DeathTeleportCommand.cs`, `DeathTeleportGump.cs`

> The standalone **Undertaker's Staff** and **Corpse Retrieval Stone** items (see [Custom Items](#-custom-items)) offer similar on-map retrieval from anywhere.

---

## 📊 MyStats Dashboard

`[mystats` — a single-window character dashboard for all players.

- **Attributes** — Str/Dex/Int + current/max HP, Stamina, Mana
- **Resistances** — Physical, Fire, Cold, Poison, Energy (colour-coded)
- **Combat** — HCI, DCI, DI, SSI (with caps), swing speed, bandage speed, regen, stat bonuses, followers, weight
- **Magic** — SDI, LRC, LMC, FC, FCR
- **Misc** — Luck, Fame, Karma, Tithing, total account gold
- **Skills** — only invested skills shown (free 20.0 skills hidden unless gear pushes them higher)
- **Refresh button** re-reads everything live

---

## 🆓 Free Skills

**19 skills** grow without counting toward the 720-point cap. Stock ServUO behaviour (`Skills.cs`), but documented here because it affects gain, soulstones, NPC training, and the client display.

| Category | Skills |
|---|---|
| **Crafting & Gathering** | Alchemy, Cartography, Cooking, Inscribe, Lumberjacking, Mining |
| **Utility** | Begging, Camping, Fishing, Herding, Hiding, Lockpicking, Remove Trap |
| **Support** | Arms Lore, Detect Hidden, Forensics, Item ID, Taste ID, Tracking |

**What "free" means:** no cap cost, always gains, no atrophy, client shows base 0, soulstones absorb for free, NPC training ignores cap.

---

## ⚔️ Mercenaries

Enhanced hireables (based on Jhelom Duelling Pit hireables) labelled **Legendary** on their tooltip. Hired from bank gold via context menu or saying `hire`.

| Class | Title | Primary Skills (120) |
|---|---|---|
| `HireFighter` | Legendary Swordsman | Swords, Tactics, Parry, Bushido, Chivalry, Anatomy |
| `HireMage` | Legendary Mage | Magery, EvalInt, Meditation, MagicResist, Wrestling, Inscribe |
| `HirePaladin` | Legendary Paladin | Swords, Tactics, Parry, Chivalry, Anatomy |
| `HireRangerArcher` | Legendary Archer | Archery, Tactics, Anatomy, MagicResist, Chivalry |

- **Cost:** 1,000,000 GP from bank · **4 control slots**
- **Death override:** never drops corpse/gear/ghost — leaves map for 60s, returns fully healed (adjustable)
- **Passive regen:** +20 HP/Stam/Mana every 2s
- **Smart kiting:** ranged/spellcasters back away from melee
- **Auto-ammo:** collects nearby arrows/bolts every 5s
- **Bonded on hire** — recallable, tradeable, shrinkable
- **Restart-safe** recovery timers

---

## 🐾 Pets & Taming

### Custom Pets — Three Tiers

| Tier | Count | Taming Required |
|---|---|---|
| **Companions** | 6 dog breeds (blessed statuettes) | None (statuette-granted) |
| **Legendary** | 8 rare wild variants | ~120 |
| **Named** | 17 unique prestige creatures | 108–120 |

**Companions:** Alaskan Malamute, Great Dane, Newfoundland, Rottweiler, Russian Terrier, Saint Bernard — identical combat profile, cosmetic choice, blessed statuettes.

**Legendary variants** (10% spawn chance, tunable to 5%): TsukiWolf, ShadowWyrm, Polar Bear, Phoenix, OsseinRam, Nightmare, Kirin, FireSteed. Each has a unique hue, gold "Legendary" tag, boosted stats, reduced control slots, and a signature ability.

> ⚠️ Legendary variants live inside the base creature class — you must spawn these versions instead of stock ServUO creatures.

**Named pets:** Black Unicorn, Bone Cat, Capybara, Dread Hound, Ancient Hound, Dread Steed, Dread Wolf, Frost Mite Mount, Juvenile Manticore, Juvenile Umbrascale, Kuraku Dread, Moldering Ursine, Moon Tail, Rainbow Unicorn, Shadow Spider, Skeletal Horse, Uber Turkey.

### Pet Training (Animal Lore)

Using **Animal Lore** on a pet opens a full dashboard instead of the old lore window.

- **Begin Animal Training** / **View Options**
- Categories: Stats, Resists, Magic Skill Caps, Combat Skill Caps, Magical Abilities, Special Abilities, Special Moves, Area Effects
- **Planning Mode** — map a build before spending points
- **Control slot growth** with warning
- Full save compatibility

### Shrink System

- **Bottle of Shrinking** — stackable, target a pet → shrunken-pet item
- **Pet Leash** — same, limited charges (100) · **Blessed**
- Restore by double-clicking the shrunken item
- `[SSToggle` (Admin) toggles shard-wide
- Blocked in combat, polymorphed, summoned, or carrying items; no unshrinking mounts in dungeons

---

## 🏠 Townhouse System

Converts any static building into a player-purchasable home via a single sign controller that owns its region, access lists, lockdowns/secures, and sale state.

**GM Setup:** `[add TownHouseController` → set immovable → **Set Bounds** → set Price/Locks/Z-Range → **Apply Settings** → **Cycle State** to `Purchasable`.

**Access hierarchy:** `Owner → Co-Owner → Friend → Everyone else` (Banned blocked entirely).

| Action | Minimum Access |
|---|---|
| Lockdown Item / Secure Container | Friend |
| Release Item | Co-Owner |
| Transfer / Abandon / Sell | Owner |

- **Purchase:** from bank via `Banker.Withdraw`; no deed item
- **Player sale:** owner lists price → buyer pays → seller receives via bank/backpack/world cascade
- **Ownership cap:** 3 (configurable)
- **Region priority 60** (outranks town/guard regions)
- **`[TownHouses`** — global index gump with Go/Open/Evict per property
- **Persistence:** `WorldLoad` rebuild scans all items for controllers

> Four core files must be patched for addon deeds inside townhouses: `BaseAddonDeed.cs`, `Mannequin.cs`, `Steward.cs`, `DaviesLocker.cs`.

**Config (`TownHouseSystem.cs`):** `UseAccountOwnership`, `HighlightStep`, `HighlightDuration`, `MaxOwnedHouses`.

---

## 📦 Virtual Storage System

Specialized chests that accept a curated whitelist, store virtually (type + count only), and offer a paged withdraw UI.

| Chest Type | Accepts |
|---|---|
| **Reagent** | Standard, Necro/rare reagents, Bottle |
| **Log** | Logs, boards, fletching/crafting items |
| **Miner** | Ores, ingots, granite, sand, scales |
| **Tailor** | Leather, hides, gems, pelts, cloth, bandages |
| **Food** | Meats, bakery, produce, chocolatiering, High Seas fish, rare seasonings |
| **Mondain** | Gems, ML harvesting, Peerless reagents |
| **Stygian Abyss** | Imbuing ingredients, essences, monster drops |
| **High Seas** | Black powder, cannonballs, grapeshot, matches |
| **Scroll** / **Dye** / **Refinements** | School-sorted scrolls / dyes / refinements |

- Deposit single item or whole container (recursive)
- Withdraw up to 100 at a time via gump
- **Must be locked down/secured** (works in Townhouses too)
- Smart sorting (boards before logs, ingots before granite, scrolls by school → circle)
- Persists across restarts
- Rejects non-whitelist items: *"That item does not belong in this stockpile."*

---

## 🎁 Custom Items

### Travel & Teleportation
| Item | Function |
|---|---|
| **Champion Monolith** | Lists all Champion Spawns, highlights active, instant teleport (also in Star Room) |
| **Vase of Virtue** | Gump teleport to Trammel/Felucca/Tokuno shrines (also in Star Room) |
| **Cities Atlas** | 100 charges, Blessed, pre-loaded city runes across Trammel/Felucca/Tokuno |
| **Runic Atlas Exceptional** | 100 charges, Blessed, blank for custom runes |
| **Mark Runestone** | Blessed; marks current location (25 GP from bank per rune) |

### Equipment Enhancement
| Item | Function |
|---|---|
| **Transmog Potion** | Change ItemID of a stat item to a visual target; same handedness required; Blessed |
| **Clothing Bless Deed** | Permanently Bless a clothing item (not Arcane/Prized/already blessed/insured) |
| **Powder of Fortification** | +durability up to 255; 10 charges; not on Brittle |
| **Scroll of Antique to Prized** | Removes Antique durability decay; single use |
| **Scroll of Decurse** | Removes Cursed → Regular; single use |
| **Weapon Strap** | Back-slot, holds 10 melee weapons, 50% weight reduction, Blessed, weapons protected on death |
| **Lord Morphius' Epaulettes** | Cloak-slot SSI, premium item |

### Consumables & Utility
| Item | Function |
|---|---|
| **Hangover Cure** | Instantly sober; 20 uses; artifact |
| **Break Paralysis Potion** | Removes Paralyzed/Frozen; stackable; hue 2543 |
| **Elixir of Rebirth** | Resurrect a pet without Veterinary |
| **Pet Leash** | Shrink pets to backpack items; Blessed; 100 charges |
| **Davy Jones' Iron Poker** | Blessed 1H; delete corpses in water from a boat (2-tile range) |
| **Lockpicking Chest** | Adaptive lock level to player skill; auto-relocks; portable |
| **Portable Trash Barrel** | Movable; must be locked down in a house; 3-minute destruction |
| **Custom Dyes** | Vet reward tubs, CUB dyes (5 charges), Tokuno pigments (50), pet dyes, hair dyes |

### Progression & Rewards
| Item | Function |
|---|---|
| **Power Scroll Book** | Auto-accepts Power Scrolls; categorizes by skill/potency; withdraw via gump |
| **Champion Power Scroll** | Pick from 50+ skills; delivers 120 cap scroll instantly; hue 33 |
| **Stat Scroll** | Available via Ultima Store |
| **Stat Boost Roses** | Rose of Int/Dex/Trinsic; 10 petals each; +5 stat for 5 min (non-stacking) |
| **Large BOD Deed Box** | Splits Large BOD into Small components; tracks unique ID to prevent exploit; 100% banking value |
| **Sovereign Purchase** | Buy Heritage Sovereigns from Banker at 1,000 GP each (limit 999) |

### Decoration & Housing
| Item | Function |
|---|---|
| **Mannequin** | House decoration; full equipment display; swap equipped items; custom description (44 chars); stat compare; re-deedable |
| **Interior Decorator** | Lock Down / Secure / Release from Architect NPC |

### Vendors
| Item | Function |
|---|---|
| **Cleanup Vendor** | Central New Haven; imbuing base ingredients (100 for 1000 CUB), Scroll of Alacrity picker |
| **Companion Mounts** | 6 dog breeds; 3-slot trainable to 5; 100 taming; Healing |
| **Undertaker's Staff** | Blessed; retrieves corpse items anywhere on same map; 100 charges (10K each); destroys corpse gold |
| **Corpse Retrieval Stone** | New Haven ghost service; 15K/retrieval; all maps; destroys corpse gold |

---

## ⌨️ Commands Quick Reference

| Command | Access | Purpose |
|---|---|---|
| `[mystats` | All players | Open stats dashboard |
| `[Rez` / `[rezstone` | Dead players | Reopen corpse-retrieval teleport prompt |
| `[TownHouses` | GMs | Townhouse global index (Go/Open/Evict) |
| `[SSToggle` | Admin | Toggle pet shrink system shard-wide |
| `[PetTrainTest <creature>` | GMs | Spawn a fully tamed test pet |
| `[add PetTrainingGate` | GMs | Pet fills training bar on walk-through |
| `[add PetBondRemoveGate` | GMs | Pet bonds on walk-through |
| `[add PowerScrollGiver` | GMs | Double-click for all pet-training +20 scrolls |
| `hire` (speech) | Players | Hire nearby mercenary from bank |
| `[add HireFighter/HireMage/HirePaladin/HireRangerArcher` | GMs | Spawn mercenaries |

---

*Drop the scripts into your ServUO custom folder, compile, and you're ready to go. Each system is self-contained — pick and choose what you need.*