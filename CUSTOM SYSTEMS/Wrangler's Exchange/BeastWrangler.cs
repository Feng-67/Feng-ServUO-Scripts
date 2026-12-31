/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 * Wranglers Exchange — Beast Wrangler NPC
 */

using Server.Items;
using Server.Mobiles;
using ShrinkSystem;

namespace Server.Engines.Points
{
	public class BeastWrangler : BaseTurnInMobile
	{
		public override int TurnInLocalization => 1152936; // "Which animal do you wish to donate?"
		public override int ClaimLocalization => 1155593; // "Claim Rewards"

		[Constructable]
		public BeastWrangler() : base("the Beast Wrangler") { }

		public override void InitBody()
		{
			base.InitBody();
			Name = NameList.RandomName("male");
			Hue = Race.RandomSkinHue();
			Body = 0x190;
			HairItemID = 0x2044;
			HairHue = 1150;
		}

		public override void InitOutfit()
		{
			SetWearable(new Cloak(), 1150);
			SetWearable(new ThighBoots());
			SetWearable(new LongPants(), 1150);
			SetWearable(new Doublet(), 1150);
			SetWearable(new FancyShirt(), 1150);
		}

		public override void GetProperties(ObjectPropertyList list)
		{
			base.GetProperties(list);
			list.Add("Legendary Pet Purchase");
		}

		public override bool IsRedeemableItem(Item item)
		{
			ShrinkItem shrink = item as ShrinkItem;
			if (shrink == null) return false;

			BaseCreature pet = shrink.ShrunkenPet;
			if (pet == null) return false;

			ILegendaryPet leg = pet as ILegendaryPet;
			if (leg != null && leg.IsLegendary) return false;

			return true;
		}

		public override void AwardPoints(PlayerMobile pm, Item item, int points)
		{
			ShrinkItem shrink = item as ShrinkItem;
			if (shrink == null) return;

			int pts = WranglersExchangeData.GetPointsForShrinkItem(shrink);
			PointsSystem.WranglersExchange.AwardPoints(pm, pts);
			pm.SendMessage(0x35, "The Beast Wrangler accepts the pet and awards you {0} points.", pts);

			BaseCreature pet = shrink.ShrunkenPet;
			if (pet != null && !pet.Deleted)
				pet.Delete();
		}

		public override void SendRewardGump(Mobile m)
		{
			if (m is PlayerMobile pm && pm.CheckAlive())
				pm.SendGump(new WranglersExchangeRewardGump(this, pm));
		}

		public BeastWrangler(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
			writer.Write(0);
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
			reader.ReadInt();
		}
	}
}
