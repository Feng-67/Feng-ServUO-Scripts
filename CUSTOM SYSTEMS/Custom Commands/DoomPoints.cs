/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core (Original Author Lemke)
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 */
using Server;
using System;
using Server.Commands;
using Server.Targeting;
using System.Linq;
using Server.Mobiles;
using Server.Network;
using Server.Engines.Points;

namespace Custom.Commands
{
    public static class Doom
    {
        public static void Initialize()
        {
            CommandSystem.Register("Doom", AccessLevel.Player, new CommandEventHandler(OnCommand));
        }

        [Usage("Doom")]
        [Description("Display Doom points")]
        static void OnCommand(CommandEventArgs e)
        {
        	PlayerMobile pm = e.Mobile as PlayerMobile;

        	double gpoints = pm.PointSystems.GauntletPoints;

            const double A = 0.000863316841;
            const double B = 0.00000425531915;

            double chance = A * Math.Pow(10, B * gpoints);
            

            pm.PublicOverheadMessage(MessageType.Emote ,1153, true, "Got "+pm.PointSystems.GauntletPoints+" points!\nMy drop chance is "+(chance.ToString("p02"))+"!" );
        }
    }
}
