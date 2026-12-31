/*
 * UO Wildlands Custom Script
 * Derived from ServUO Core
 * Compiled & Modified by: [Feng / UO Wildlands Team]
 * Licensed under the GNU General Public License v3.0 (GPL-3.0)
 * Wranglers Exchange — Reward gump
 */

using Server.Gumps;
using Server.Items;
using Server.Mobiles;

namespace Server.Engines.Points
{
    public class WranglersExchangeRewardGump : BaseRewardGump
    {
        public WranglersExchangeRewardGump(Mobile owner, PlayerMobile user)
            : base(owner, user, WranglersExchangeRewards.Rewards, 1042672) // "Choose a reward" — swap for a custom cliloc if you add one
        {
        }

        public override double GetPoints(Mobile m)
        {
            return PointsSystem.WranglersExchange.GetPoints(m);
        }

        public override void RemovePoints(double points)
        {
            PointsSystem.WranglersExchange.DeductPoints(User, points);
        }
    }
}
