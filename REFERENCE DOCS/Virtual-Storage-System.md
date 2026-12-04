**Virtual Storage System for ServUO**  
A custom stockpile system for **ServUO** where players can deposit raw materials, reagents, scrolls, and other crafting supplies into specialized storage chests. Each chest only accepts a curated whitelist of item types, tracks quantities virtually (no item sprawl), and offers a paged withdraw UI.  
  
---  
**Features**  
- **Specialized chest types** — Food, Logs/Boards, Miner (ore/ingots/granite/scales/sand), Mondain's Legacy (gems/ML reagents), Reagents, Scrolls, Stygian Abyss (imbuing ingredients), and Tailoring supplies.  
- **Type whitelist per chest** — each chest only accepts items that match its allowed type list (subclasses included).  
- **Virtual storage** — items are deleted on deposit and only their type + count are tracked. No item counts on the ground, no serial bloat.  
- **Deposit a single item or a whole container** — targeting a bag or box recursively pulls every item out of it (nested containers included).  
- **Paged withdraw UI** — a clean gump with item name, count, prev/next paging, and one-click withdraw up to 100 units at a time.  
- **House-secured only** — chests must be locked down or secured to function, matching UO housing storage conventions. Also works in the custom Townhouses system.  
- **Smart sorting** — boards before logs, ingots before granite, gems grouped together, and scrolls sorted by school then by circle (magery circle 1 → 8, then necromancy, mysticism, spellweaving).  
- **Persistence** — chest contents survive server restarts by serializing type names + amounts.  
  
---  
**How It Works (Player Perspective)**  
1. Place a storage chest in your house and **lock it down or secure it**.  
2. Double-click the chest to open the **Virtual Storage Gump**.  
3. Click **ADD** and target either:  
  - a single item in your pack, or  
  - a container in your pack / on the ground (all matching contents are pulled out).  
4. To withdraw, click the **arrow button** next to any entry — up to 100 of that item is placed in your backpack.  
The chest refuses anything that doesn't match its whitelist with: *"That item does not belong in this stockpile."*  
  
---  
