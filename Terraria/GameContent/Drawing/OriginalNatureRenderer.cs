using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008D1 RID: 2257
	public class OriginalNatureRenderer : INatureRenderer
	{
		// Token: 0x060045E1 RID: 17889 RVA: 0x00657E40 File Offset: 0x00656040
		public void DrawNature(Texture2D texture, Vector2 position, Rectangle sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth, SideFlags seams = SideFlags.None)
		{
			Main.spriteBatch.Draw(texture, position, new Rectangle?(sourceRectangle), color, rotation, origin, scale, effects, layerDepth);
		}

		// Token: 0x060045E2 RID: 17890 RVA: 0x00657E6C File Offset: 0x0065606C
		public void DrawGlowmask(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth)
		{
			Main.spriteBatch.Draw(texture, position, sourceRectangle, color, rotation, origin, scale, effects, layerDepth);
		}

		// Token: 0x060045E3 RID: 17891 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void DrawAfterAllObjects(SpriteBatchBeginner beginner)
		{
		}
	}
}
