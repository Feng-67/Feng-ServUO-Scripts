/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 */
using System;
using Server.Targeting;
using Server.Mobiles;

namespace Server.Items
{
	public class TransmogPotion : Item
	{
		[Constructable]
		public TransmogPotion() : base(0xA1E9) // Bottle graphic
		{
			Name = "a Transmogrification Potion";
			Hue = 1645; // Deep red
			LootType = LootType.Blessed;
		}

		// An item is equipable if it has a valid equipment layer.
		private static bool IsEquipable(Item item)
		{
			return item != null && item.Layer != Layer.Invalid;
		}

		public override void OnDoubleClick(Mobile from)
		{
			if (!IsChildOf(from.Backpack))
			{
				from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
				return;
			}

			from.SendMessage(0x22, "Target the equipable item whose appearance you want to change.");
			from.Target = new InternalTarget(this);
		}

		private class InternalTarget : Target
		{
			private Item m_Potion;

			public InternalTarget(Item potion) : base(1, false, TargetFlags.None)
			{
				m_Potion = potion;
			}

			protected override void OnTarget(Mobile from, object targeted)
			{
				if (targeted is Item targetItem)
				{
					if (!IsEquipable(targetItem))
					{
						from.SendMessage(0x22, "Only equipable items can be transmogrified. That item cannot be worn or wielded.");
						return;
					}

					if (!targetItem.IsChildOf(from.Backpack) && targetItem.Parent != from)
					{
						from.SendMessage(0x22, "That item must be in your backpack or equipped to be transmogrified.");
						return;
					}

					from.SendMessage(0x22, "Now target the equipable item whose appearance you want to copy.");
					from.Target = new VisualTarget(m_Potion, targetItem);
				}
				else
				{
					from.SendMessage(0x22, "You can only transmogrify an item.");
				}
			}
		}

		private class VisualTarget : Target
		{
			private Item m_Potion;
			private Item m_StatItem;

			public VisualTarget(Item potion, Item statItem) : base(1, false, TargetFlags.None)
			{
				m_Potion = potion;
				m_StatItem = statItem;
			}

			protected override void OnTarget(Mobile from, object targeted)
			{
				if (targeted is Item visualItem)
				{
					if (!IsEquipable(visualItem))
					{
						from.SendMessage(0x22, "Only equipable items can be copied. That item cannot be worn or wielded.");
						return;
					}

					if (m_StatItem == visualItem)
					{
						from.SendMessage(0x22, "You cannot copy an item's appearance onto itself. Choose a different item.");
						return;
					}

					bool statIsTwoHanded = (m_StatItem is BaseWeapon && ((BaseWeapon)m_StatItem).Layer == Layer.TwoHanded);
					bool visualIsTwoHanded = (visualItem is BaseWeapon && ((BaseWeapon)visualItem).Layer == Layer.TwoHanded);

					if (statIsTwoHanded != visualIsTwoHanded)
					{
						from.SendMessage(0x22, "A one-handed item cannot copy a two-handed item's appearance, or vice versa. Choose an item that matches.");
						return;
					}

					m_StatItem.ItemID = visualItem.ItemID;

					from.FixedParticles(0x373A, 10, 15, 5012, EffectLayer.Waist);
					from.PlaySound(0x210);
					from.SendMessage(0x22, "Your item's appearance has been successfully transformed!");

					m_Potion.Delete();
				}
				else
				{
					from.SendMessage(0x22, "You can only copy the appearance of an item.");
				}
			}
		}

		public TransmogPotion(Serial serial) : base(serial) { }
		public override void Serialize(GenericWriter writer) { base.Serialize(writer); writer.Write(0); }
		public override void Deserialize(GenericReader reader) { base.Deserialize(reader); reader.ReadInt(); }
	}
}
