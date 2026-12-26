/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 */
using System;
using System.Collections.Generic; // Added this to fix the List error
using Server.Accounting;
using Server.Items;
using Server.ContextMenus;

namespace Server.Mobiles 
{
    public class HireFighter : BaseHire 
    {
		private const int HireFee = 1000000;
		
		[Constructable] 
        public HireFighter()
        {
            SpeechHue = Utility.RandomDyedHue();
            

            if (Female = Utility.RandomBool()) 
            {
                Body = 0x191;
                Name = NameList.RandomName("female");
            }
            else 
            {
                Body = 0x190;
                Name = NameList.RandomName("male");
            }

            Title = "the fighter";
            HairItemID = Race.RandomHair(Female);
            HairHue = Race.RandomHairHue();
            Race.RandomFacialHair(this);

            SetStr(600, 800); 
            SetDex(200, 200);
            SetInt(200, 300);

            SetDamage(18, 28);

            SetSkill(SkillName.Tactics, 120, 120);
            SetSkill(SkillName.Swords, 120, 120);
            SetSkill(SkillName.Parry, 120, 120);
            SetSkill(SkillName.Bushido, 120, 120);
            SetSkill(SkillName.Chivalry, 120, 120);
            SetSkill(SkillName.Anatomy, 120, 120);

            Fame = 100;
            Karma = 100;
            this.ControlSlots = 4;
            this.SetHits(600);

            switch (Utility.Random(2)) 
            {
                case 0: AddItem(new Shoes(Utility.RandomNeutralHue())); break;
                case 1: AddItem(new Boots(Utility.RandomNeutralHue())); break;
            }
			
            AddItem(new Shirt());

            switch (Utility.Random(5)) 
            {
                case 0: AddItem(new Longsword()); break;
                case 1: AddItem(new Broadsword()); break;
                case 2: AddItem(new VikingSword()); break;
                case 3: AddItem(new BattleAxe()); break;
                case 4: AddItem(new TwoHandedAxe()); break;
            }

            if (FindItemOnLayer(Layer.TwoHanded) == null)
            {
                switch (Utility.Random(8))
                {
                    case 0: AddItem(new BronzeShield()); break;
                    case 1: AddItem(new HeaterShield()); break;
                    case 2: AddItem(new MetalKiteShield()); break;
                    case 3: AddItem(new MetalShield()); break;
                    case 4: AddItem(new WoodenKiteShield()); break;
                    case 5: AddItem(new WoodenShield()); break;
                    case 6: AddItem(new OrderShield()); break;
                    case 7: AddItem(new ChaosShield()); break;
                }
            }
		  
            switch(Utility.Random(5))
            {
                case 1: AddItem(new Bascinet()); break;
                case 2: AddItem(new CloseHelm()); break;
                case 3: AddItem(new NorseHelm()); break;
                case 4: AddItem(new Helmet()); break;
            }

            switch(Utility.Random(4))
            {
                case 0: // Leather
                    AddItem(new LeatherChest()); AddItem(new LeatherArms()); AddItem(new LeatherGloves()); AddItem(new LeatherGorget()); AddItem(new LeatherLegs()); break;
                case 1: // Studded Leather
                    AddItem(new StuddedChest()); AddItem(new StuddedArms()); AddItem(new StuddedGloves()); AddItem(new StuddedGorget()); AddItem(new StuddedLegs()); break;
                case 2: // Ringmail
                    AddItem(new RingmailChest()); AddItem(new RingmailArms()); AddItem(new RingmailGloves()); AddItem(new RingmailLegs()); break;
                case 3: // Chain
                    AddItem(new ChainChest()); AddItem(new ChainLegs()); break;
            }

            PackGold(0, 0);
        }

public override int PhysicalResistance { get { return 70; } }
public override int FireResistance     { get { return 70; } }
public override int ColdResistance     { get { return 70; } }
public override int PoisonResistance   { get { return 70; } }
public override int EnergyResistance   { get { return 70; } }

        public HireFighter(Serial serial) : base(serial) { }

		public override int PerDayCost()
		{
			return HireFee;
		}
				
		private static bool MakePayment(Mobile buyer, int totalCost)
		{
			Container cont;
			bool bought = false;
			bool fromBank = false;

			cont = buyer.Backpack;
			bought = buyer.AccessLevel >= AccessLevel.GameMaster;

			if (!bought && cont != null && BaseVendor.ConsumeGold(cont, totalCost))
				bought = true;

			if (!bought)
			{
				if (totalCost <= Int32.MaxValue)
				{
					if (Banker.Withdraw(buyer, totalCost))
					{
						bought = true;
						fromBank = true;
					}
				}
				else if (buyer.Account != null && AccountGold.Enabled)
				{
					if (buyer.Account.WithdrawCurrency(totalCost / AccountGold.CurrencyThreshold))
						bought = true;
				}
			}

			if (!bought)
			{
				cont = buyer.FindBankNoCreate();

				if (cont != null && BaseVendor.ConsumeGold(cont, totalCost))
				{
					bought = true;
					fromBank = true;
				}
			}

			if (bought)
			{
				buyer.PlaySound(0x32); // coins

				if (buyer.AccessLevel >= AccessLevel.GameMaster)
					buyer.SendMessage("You have not been charged for this service.");
				else if (fromBank)
					buyer.SendMessage(String.Format("{0} gold has been drawn from your bank account.", totalCost));
				else
					buyer.SendMessage(String.Format("{0} gold has been taken for the service.", totalCost));

				return true;
			}

			buyer.SendMessage("You lack sufficient funds for this service.");
			return false;
		}

		public override void GetContextMenuEntries(Mobile from, List<ContextMenuEntry> list)
		{
			if (Deleted)
				return;

			if (!Controlled)
			{
				if (CanPaperdollBeOpenedBy(from))
					list.Add(new PaperdollEntry(this));

				list.Add(new OneTimeHireEntry(from, this, HireFee));
			}
			else
			{
				base.GetContextMenuEntries(from, list);
			}
		}

		private class OneTimeHireEntry : ContextMenuEntry
		{
			private readonly Mobile _from;
			private readonly BaseHire _hire;
			private readonly int _cost;

			public OneTimeHireEntry(Mobile from, BaseHire hire, int cost)
				: base(6120, 3) // "Hire" cliloc
			{
				_from = from;
				_hire = hire;
				_cost = cost;
			}

			public override void OnClick()
			{
				if (_hire == null || _hire.Deleted || _from == null || _from.Deleted)
					return;

				if (_hire.Controlled)
				{
					_from.SendLocalizedMessage(1042495); // I have already been hired.
					return;
				}

				if (_from.Followers + _hire.ControlSlots > _from.FollowersMax)
				{
					_from.SendLocalizedMessage(1049645); // You have too many followers to hire this mercenary.
					return;
				}

				if (!MakePayment(_from, _cost))
					return; // MakePayment already sent the insufficient-funds message

				if (_hire.AddHire(_from))
				{
					_hire.HoldGold = 0;                 // no prepaid wage
					_hire.NextPay = DateTime.MaxValue;  // never due — PayTimer skips it
					_hire.SayTo(_from, "I am at thy service. The fee of 1M gold has been paid.", 0x3B2);
				}
				else
				{
					// Refund if AddHire failed after payment
					_from.BankBox?.DropItem(new Gold(_cost));
					_from.SendMessage("You cannot hire this mercenary right now. Your gold has been returned to your bank box.");
				}
			}
		}

		public override bool ClickTitle { get { return false; } }

        public override void OnDeath(Container c)
        {
            base.OnDeath(c); 

            if (this.IsBonded && c != null)
            {
                // Create a copy of the items in the corpse to avoid collection errors
                List<Item> items = new List<Item>(c.Items);
                foreach (Item item in items)
                {
                    this.EquipItem(item); 
                }
                // Delete the corpse after a tiny delay so the items are moved safely
                Timer.DelayCall(TimeSpan.FromSeconds(0.1), new TimerCallback(c.Delete));
            }
        }	

        public override void AddNameProperties(ObjectPropertyList list)
        {
            base.AddNameProperties(list);
            list.Add("<BASEFONT COLOR=#C0C0C0>Legendary Swordsman</BASEFONT>");

            if (this.IsBonded)
            {
                list.Add("<BASEFONT COLOR=#C0C0C0>[Bonded]</BASEFONT>");
            }
        }

        public override void Serialize(GenericWriter writer) 
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader) 
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
