using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008D0 RID: 2256
	public interface INatureRenderer
	{
		// Token: 0x060045DE RID: 17886
		void DrawNature(Texture2D texture, Vector2 position, Rectangle sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth, SideFlags seams = SideFlags.None);

		// Token: 0x060045DF RID: 17887
		void DrawGlowmask(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth);

		// Token: 0x060045E0 RID: 17888
		void DrawAfterAllObjects(SpriteBatchBeginner beginner);
	}
}
