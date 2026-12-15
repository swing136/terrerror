using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x0200062F RID: 1583
	public class PotionOfReturnHelper
	{
		// Token: 0x060034D4 RID: 13524 RVA: 0x005E0360 File Offset: 0x005DE560
		public static bool TryGetGateHitbox(Player player, out Rectangle homeHitbox)
		{
			homeHitbox = Rectangle.Empty;
			if (player.PotionOfReturnHomePosition == null)
			{
				return false;
			}
			Vector2 value = new Vector2(0f, -21f);
			Vector2 center = player.PotionOfReturnHomePosition.Value + value;
			homeHitbox = Utils.CenteredRectangle(center, new Vector2(24f, 40f));
			return true;
		}
	}
}
