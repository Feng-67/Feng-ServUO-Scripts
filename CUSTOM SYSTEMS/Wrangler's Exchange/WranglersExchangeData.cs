/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 * Wranglers Exchange — Data
 */

using System;
using Server.Items;
using Server.Mobiles;
using ShrinkSystem;

namespace Server.Engines.Points
{
	public class WranglersExchangeData : PointsSystem
	{
		public override PointsType Loyalty => PointsType.WranglersExchange;
		public override TextDefinition Name => new TextDefinition("Wrangler's Exchange");
		public override bool AutoAdd => true;
		public override double MaxPoints => double.MaxValue;
		public override bool ShowOnLoyaltyGump => false;

		public static int GetPointsForShrinkItem(ShrinkItem item)
		{
			BaseCreature pet = item.ShrunkenPet;
			if (pet == null) return 5;

			double skill = pet.MinTameSkill;

			if (skill >= 110.0) return 200;
			if (skill >= 100.0) return 100;
			if (skill >= 90.0) return 50;
			if (skill >= 70.0) return 25;
			if (skill >= 50.0) return 10;
			return 5;
		}

		// Point values by MinTameSkill tier:
		//   >= 110  → 200  (reserved for future 110+ tamables)
		//   >= 100  → 100  (Fire Steed, Shadow Wyrm, Phoenix)
		//   >=  90  →  50  (Nightmare, Kirin, Tsuki Wolf, White Wyrm)
		//   >=  70  →  25  (Ossein Ram, Hell Hound)
		//   >=  50  →  10  (mid-tier)
		//   <   50  →   5  (Polar Bear, Horse, Llama)

		public override void SendMessage(PlayerMobile from, double old, double points, bool quest)
		{
			// Suppress loyalty-gump spam; BeastWrangler sends its own messages
		}
				
	}
}
