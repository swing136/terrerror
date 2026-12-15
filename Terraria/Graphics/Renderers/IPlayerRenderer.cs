using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004C2 RID: 1218
	public interface IPlayerRenderer
	{
		// Token: 0x06002E0C RID: 11788
		void DrawPlayers(Camera camera, IEnumerable<Player> players);

		// Token: 0x06002E0D RID: 11789
		void DrawPlayerHead(Camera camera, Player drawPlayer, Vector2 position, float alpha = 1f, float scale = 1f, Color borderColor = default(Color));

		// Token: 0x06002E0E RID: 11790
		void DrawPlayer(Camera camera, Player drawPlayer, Vector2 position, float rotation, Vector2 rotationOrigin, float shadow = 0f, float scale = 1f);

		// Token: 0x06002E0F RID: 11791
		void PrepareDrawForFrame(Player drawPlayer);
	}
}
