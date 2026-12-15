using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x02000779 RID: 1913
	public class PotionOfReturnHelper
	{
		// Token: 0x06003F4A RID: 16202 RVA: 0x006347E8 File Offset: 0x006329E8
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
