/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 * Wranglers Exchange — Reward list
 */

using System.Collections.Generic;
using Server.Items;
using Server.Mobiles;

namespace Server.Engines.Points
{
    public static class WranglersExchangeRewards
    {
        public static List<CollectionItem> Rewards { get; set; }

        public static void Initialize()
        {
            Rewards = new List<CollectionItem>();

            // Single-variant pets
            Rewards.Add(new CollectionItem(typeof(LegendaryNightmareDeed), 0x14F0, "Legendary Nightmare", 0, 20000));
            Rewards.Add(new CollectionItem(typeof(LegendaryFireSteedDeed), 0x14F0, "Legendary Fire Steed", 0, 20000));
            Rewards.Add(new CollectionItem(typeof(LegendaryOsseinRamDeed), 0x14F0, "Legendary Ossein Ram", 0, 20000));
            Rewards.Add(new CollectionItem(typeof(LegendaryPolarBearDeed), 0x14F0, "Legendary Polar Bear", 0, 20000));
            Rewards.Add(new CollectionItem(typeof(LegendaryShadowWyrmDeed), 0x14F0, "Legendary Shadow Wyrm", 0, 20000));
            Rewards.Add(new CollectionItem(typeof(LegendaryTsukiWolfDeed), 0x14F0, "Legendary Tsuki Wolf", 0, 20000));

            // Kirin variants
            Rewards.Add(new CollectionItem(typeof(LegendaryFireKirinDeed), 0x14F0, "Legendary Fire Ki-Rin", 0, 20000));
            Rewards.Add(new CollectionItem(typeof(LegendaryColdKirinDeed), 0x14F0, "Legendary Cold Ki-Rin", 0, 20000));

            // Phoenix variants
            Rewards.Add(new CollectionItem(typeof(LegendaryMageryPhoenixDeed), 0x14F0, "Legendary Magery Phoenix", 0, 20000));
            Rewards.Add(new CollectionItem(typeof(LegendaryMysticismPhoenixDeed), 0x14F0, "Legendary Mysticism Phoenix", 0, 20000));
            Rewards.Add(new CollectionItem(typeof(LegendarySpellweavingPhoenixDeed), 0x14F0, "Legendary Spellweaving Phoenix", 0, 20000));
        }
    }
}
