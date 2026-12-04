**Free Skills for ServUO**  
   
    
   
  A core mechanic that lets **19 skills** grow without counting toward a character's skill cap. Players can increase these skills alongside a full 720-point build, and the server presents them to the client as "0 base" so they never eat into the total shown on the skills menu.  
   
 This is part of ServUO's stock skill system (in `Skills.cs`), not a custom script — but it's a rule worth documenting because it quietly affects skill gain, soulstones, NPC training, and the client display.  
Note that in testing, on ServUO 58 dropping gold on an NPC to train in skills crashed the server and this is due to incompatible clilocs, not from the Free Skills system. The solution is to enforce a client version of 7.0.103.0. Or use an older version of the game data files.  
  
---  
**The Skills**  
   
    
   
  The following skills are free:  
  
|  |  |  |  
| - | - | - |  
|   |    |    |  
|   |    |    |  
| **Crafting & Gathering** |  **Utility** |  **Support** |  
| Alchemy |  Begging |  Arms Lore |  
| Cartography |  Camping |  Detect Hidden |  
| Cooking |  Fishing |  Forensics |  
| Inscribe |  Herding |  Item ID |  
| Lumberjacking |  Hiding |  Taste ID |  
| Mining |  Lockpicking |  Tracking |  
|   |  Remove Trap |    |  
  
   
   
   
    
   
    
   
  That's 19 in total. Everything else — combat skills, magery, taming, blacksmithing, tailoring, the crafting skills tied to BODs, and so on — counts normally.  
  
---  
**What "Free" Actually Means**  
   
    
   
  A free skill is treated as if it doesn't exist when the game tallies up a character's total skill points. The practical effects:  
- **No cap cost** — a grandmaster fisher with 100 fishing still shows 0 skill points spent, so a player can GM every free skill *and* still use the full 720-point cap on real skills.  
- **Always gains** — free skills can still go up when the player's total is at cap. There's no "you must drop something else first" message.  
- **No atrophy** — gaining a free skill never forces another skill downward, even at full cap.  
- **Client displays 0 base** — the skills packet sends a base of 0 for these skills, so the skills menu and skill tracker don't count them. The player still sees their real value in the skill list.  
- **Soulstones absorb for free** — storing or retrieving a free skill from a soulstone never requires the player to free up cap space.  
- **NPC training ignores cap** — when a NPC teaches a free skill (via the standard teaching system), it doesn't check whether the player has room under the cap.  
  
---  
**How It Works**  
   
    
   
  Every skill-related code path that needs to know "does this count?" checks that set. That means:  
- **Skill gain** skips the atrophy roll for free skills and lets them gain unconditionally.  
- **Skill serialization** leaves them out of the saved `Total`.  
- **Skill packets** send `0` for the base value so the client ignores them.  
- **Soulstone transfer** treats the required-cap amount as zero.  
- **NPC teaching** skips the "you don't have enough free points" check.  
   
    
   
  Because every consumer reads from the same set, adding or removing a skill from it takes effect everywhere at once — no per-system changes needed.  
  
---  
