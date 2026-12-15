using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008FA RID: 2298
	public interface INatureRenderer
	{
		// Token: 0x060046CA RID: 18122
		void DrawNature(Texture2D texture, Vector2 position, Rectangle sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth, SideFlags seams = SideFlags.None);

		// Token: 0x060046CB RID: 18123
		void DrawGlowmask(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth);

		// Token: 0x060046CC RID: 18124
		void DrawAfterAllObjects(SpriteBatchBeginner beginner);
	}
}
