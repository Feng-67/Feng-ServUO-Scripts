/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 * Wranglers Exchange — Legendary Pet Deed
 */

using System;
using System.Reflection;
using Server.Items;
using Server.Mobiles;

namespace Server.Engines.Points
{
	// ---- Abstract base ----
	public abstract class LegendaryPetDeed : Item
	{
		public abstract Type PetType { get; }
		public abstract string ConvertMethod { get; }

		protected LegendaryPetDeed(int itemID) : base(itemID)
		{
			LootType = LootType.Blessed;
			Weight = 1.0;
		}

		public LegendaryPetDeed(Serial serial) : base(serial) { }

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

		public override void OnDoubleClick(Mobile from)
		{
			if (!IsChildOf(from.Backpack))
			{
				from.SendLocalizedMessage(1042001);
				return;
			}

			PlayerMobile pm = from as PlayerMobile;
			if (pm == null) return;

			Type t = PetType;
			if (t == null) { pm.SendMessage("This deed has no pet assigned."); return; }

			BaseCreature bc = null;
			try { bc = Activator.CreateInstance(t) as BaseCreature; }
			catch (Exception ex) { Diagnostics.ExceptionLogging.LogException(ex); }

			if (bc == null) { pm.SendMessage("The pet could not be created."); return; }

			try
			{
				MethodInfo mi = t.GetMethod(ConvertMethod,
					BindingFlags.Public | BindingFlags.Instance);
				if (mi == null)
				{
					pm.SendMessage("The pet's conversion method could not be found.");
					bc.Delete();
					return;
				}
				mi.Invoke(bc, null);
			}
			catch (Exception ex)
			{
				Diagnostics.ExceptionLogging.LogException(ex);
				bc.Delete();
				return;
			}

			if (pm.Followers + bc.ControlSlots > pm.FollowersMax)
			{
				pm.SendLocalizedMessage(1049607);
				bc.Delete();
				return;
			}

			bc.ControlMaster = pm;
			bc.Controlled = true;
			bc.ControlOrder = OrderType.Follow;
			bc.MoveToWorld(pm.Location, pm.Map);

			pm.SendMessage(0x35, "A {0} materializes before you.", bc.Name);

			Delete();
		}
	}

	// ---------- Single-variant deeds ----------

	public class LegendaryNightmareDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(Nightmare);
		public override string ConvertMethod => "ConvertToLegendary";
		[Constructable] public LegendaryNightmareDeed() : base(0x14F0) { Name = "a legendary nightmare deed"; }
		public LegendaryNightmareDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	public class LegendaryFireSteedDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(FireSteed);
		public override string ConvertMethod => "ConvertToLegendary";
		[Constructable] public LegendaryFireSteedDeed() : base(0x14F0) { Name = "a legendary fire steed deed"; }
		public LegendaryFireSteedDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	public class LegendaryOsseinRamDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(OsseinRam);
		public override string ConvertMethod => "ConvertToLegendary";
		[Constructable] public LegendaryOsseinRamDeed() : base(0x14F0) { Name = "a legendary ossein ram deed"; }
		public LegendaryOsseinRamDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	public class LegendaryPolarBearDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(PolarBear);
		public override string ConvertMethod => "ConvertToLegendary";
		[Constructable] public LegendaryPolarBearDeed() : base(0x14F0) { Name = "a legendary polar bear deed"; }
		public LegendaryPolarBearDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	public class LegendaryShadowWyrmDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(ShadowWyrm);
		public override string ConvertMethod => "ConvertToLegendary";
		[Constructable] public LegendaryShadowWyrmDeed() : base(0x14F0) { Name = "a legendary shadow wyrm deed"; }
		public LegendaryShadowWyrmDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	public class LegendaryTsukiWolfDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(TsukiWolf);
		public override string ConvertMethod => "ConvertToLegendary";
		[Constructable] public LegendaryTsukiWolfDeed() : base(0x14F0) { Name = "a legendary tsuki wolf deed"; }
		public LegendaryTsukiWolfDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	// ---------- Kirin variants ----------

	public class LegendaryFireKirinDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(Kirin);
		public override string ConvertMethod => "ConvertToLegendaryFire";
		[Constructable] public LegendaryFireKirinDeed() : base(0x14F0) { Name = "a legendary fire ki-rin deed"; }
		public LegendaryFireKirinDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	public class LegendaryColdKirinDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(Kirin);
		public override string ConvertMethod => "ConvertToLegendaryCold";
		[Constructable] public LegendaryColdKirinDeed() : base(0x14F0) { Name = "a legendary cold ki-rin deed"; }
		public LegendaryColdKirinDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	// ---------- Phoenix variants ----------

	public class LegendaryMageryPhoenixDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(Phoenix);
		public override string ConvertMethod => "ConvertToLegendaryMagery";
		[Constructable] public LegendaryMageryPhoenixDeed() : base(0x14F0) { Name = "a legendary magery phoenix deed"; }
		public LegendaryMageryPhoenixDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	public class LegendaryMysticismPhoenixDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(Phoenix);
		public override string ConvertMethod => "ConvertToLegendaryMysticism";
		[Constructable] public LegendaryMysticismPhoenixDeed() : base(0x14F0) { Name = "a legendary mysticism phoenix deed"; }
		public LegendaryMysticismPhoenixDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}

	public class LegendarySpellweavingPhoenixDeed : LegendaryPetDeed
	{
		public override Type PetType => typeof(Phoenix);
		public override string ConvertMethod => "ConvertToLegendarySpellweaving";
		[Constructable] public LegendarySpellweavingPhoenixDeed() : base(0x14F0) { Name = "a legendary spellweaving phoenix deed"; }
		public LegendarySpellweavingPhoenixDeed(Serial serial) : base(serial) { }

		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}
}
