/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core and Community scripts (Original Authors Unknown)
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 */
using System; 
using Server; 


//--Magery Full Spellbook Start-----------------------------------------------------------

namespace Server.Items 
{ 
   public class FullMagerySpellbook : Spellbook
   { 

      [Constructable] 
      public FullMagerySpellbook()
      {
          
            this.Content = ulong.MaxValue; 
      } 

      public FullMagerySpellbook( Serial serial ) : base( serial ) 
      { 
      } 

      public override void Serialize( GenericWriter writer ) 
      { 
         base.Serialize( writer ); 
         writer.Write( (int) 0 ); 
      } 

      public override void Deserialize( GenericReader reader ) 
      { 
         base.Deserialize( reader ); 
         int version = reader.ReadInt(); 
      } 
   } 
}

//--Full Necromancer Spellbook Start--------------------------------------------------------

namespace Server.Items
{
	public class FullNecroSpellbook : Spellbook
	{
		public override SpellbookType SpellbookType{ get{ return SpellbookType.Necromancer; } }
		public override int BookOffset{ get{ return 100; } }
		public override int BookCount{ get{ return ((Core.SE) ? 17 : 17); } }
      
        [Constructable]
        public FullNecroSpellbook() : this((ulong)0xFFFF)
        {
            this.Content = (ulong)0xFFFF;
        }
       	[Constructable]
		public FullNecroSpellbook( ulong content ) : base( content, 0x2253 )
		{
            Layer = (Core.ML ? Layer.OneHanded : Layer.Invalid);
		}

		public FullNecroSpellbook( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
			Layer = Layer.Invalid;
		}
	}
}

//--Full Spellweaving Spellbook Start--------------------------------------------------------

namespace Server.Items
{
    public class FullSpellweavingSpellbook : Spellbook
    {
        public override SpellbookType SpellbookType { get { return SpellbookType.Arcanist; } }
        public override int BookOffset { get { return 600; } }
        public override int BookCount { get { return 16; } }

        [Constructable]
        public FullSpellweavingSpellbook() : this((ulong)0)
        {
            this.Content = (ulong)0xFFFF;
        }
        [Constructable]
        public FullSpellweavingSpellbook(ulong content) : base(content, 0x2D50)
        {
            Hue = 0x8A2;

            Layer = Layer.OneHanded;
        }

        public FullSpellweavingSpellbook(Serial serial)
            : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            Layer = Layer.Invalid;
        }
    }
}

//--Full Mystic Spell Book ((This part done by Nylo))----------------------------------------
namespace Server.Items
{
    public class FullMysticBook : Spellbook
    {
        public override SpellbookType SpellbookType { get { return SpellbookType.Mystic; } }
        public override int BookOffset { get { return 677; } }
        public override int BookCount { get { return 16; } }

        [Constructable]
        public FullMysticBook() : this((ulong)0)
        {
            this.Content = (ulong)0xFFFF;
        }
        [Constructable]
        public FullMysticBook(ulong content) : base(content, 0x2D9D)
        {
            Layer = Layer.OneHanded;
        }

        public FullMysticBook(Serial serial)
            : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            Layer = Layer.Invalid;
        }
    }
}
