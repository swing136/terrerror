using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.Map
{
	// Token: 0x02000393 RID: 915
	public class BossBagMapLayer : IMapLayer
	{
		// Token: 0x06002936 RID: 10550 RVA: 0x0055EB18 File Offset: 0x0055CD18
		public void Draw(ref MapOverlayDrawContext context, ref string text)
		{
			for (int i = 0; i < 400; i++)
			{
				WorldItem worldItem = Main.item[i];
				if (worldItem != null && worldItem.active && ItemID.Sets.BossBag[worldItem.type])
				{
					Main.instance.LoadItem(worldItem.type);
					RenderTarget2D texture;
					if (Main.ItemMapIconRenderer.RequestAndTryGet(worldItem.type, out texture) && context.Draw(texture, worldItem.Center.ToTileCoordinates().ToVector2() + new Vector2(0.5f, 0.5f), Alignment.Center).IsMouseOver)
					{
						text = worldItem.Name;
					}
				}
			}
		}
	}
}
