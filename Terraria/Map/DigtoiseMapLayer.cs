using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.Map
{
	// Token: 0x0200039B RID: 923
	public class DigtoiseMapLayer : IMapLayer
	{
		// Token: 0x06002951 RID: 10577 RVA: 0x0055F9E0 File Offset: 0x0055DBE0
		public void Draw(ref MapOverlayDrawContext context, ref string text)
		{
			Player localPlayer = Main.LocalPlayer;
			int i = 0;
			while (i < 1000)
			{
				Projectile projectile = Main.projectile[i];
				if (projectile.active && projectile.owner == localPlayer.whoAmI && (projectile.type == 1098 || projectile.type == 1123))
				{
					Vector2 value = new Vector2(0.5f, 0f);
					Vector2 value2 = projectile.Bottom / 16f;
					if (context.Draw(TextureAssets.Extra[305].Value, value2 + value, new SpriteFrame(2, 1, (projectile.spriteDirection > 0) ? 0 : 1, 0), Alignment.Bottom).IsMouseOver)
					{
						text = Language.GetTextValue("UI.Digtoise");
						return;
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}
	}
}
