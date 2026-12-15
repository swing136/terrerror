using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004AF RID: 1199
	public interface IPlayerRenderer
	{
		// Token: 0x06002C92 RID: 11410
		void DrawPlayers(Camera camera, IEnumerable<Player> players);

		// Token: 0x06002C93 RID: 11411
		void DrawPlayerHead(Camera camera, Player drawPlayer, Vector2 position, float alpha = 1f, float scale = 1f, Color borderColor = default(Color));

		// Token: 0x06002C94 RID: 11412
		void DrawPlayer(Camera camera, Player drawPlayer, Vector2 position, float rotation, Vector2 rotationOrigin, float shadow = 0f, float scale = 1f);

		// Token: 0x06002C95 RID: 11413
		void PrepareDrawForFrame(Player drawPlayer);
	}
}
