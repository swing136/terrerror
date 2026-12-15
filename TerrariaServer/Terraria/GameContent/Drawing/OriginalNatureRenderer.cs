using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008FB RID: 2299
	public class OriginalNatureRenderer : INatureRenderer
	{
		// Token: 0x060046CD RID: 18125 RVA: 0x006764D0 File Offset: 0x006746D0
		public void DrawNature(Texture2D texture, Vector2 position, Rectangle sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth, SideFlags seams = SideFlags.None)
		{
			Main.spriteBatch.Draw(texture, position, new Rectangle?(sourceRectangle), color, rotation, origin, scale, effects, layerDepth);
		}

		// Token: 0x060046CE RID: 18126 RVA: 0x006764FC File Offset: 0x006746FC
		public void DrawGlowmask(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth)
		{
			Main.spriteBatch.Draw(texture, position, sourceRectangle, color, rotation, origin, scale, effects, layerDepth);
		}

		// Token: 0x060046CF RID: 18127 RVA: 0x0001997E File Offset: 0x00017B7E
		public void DrawAfterAllObjects(SpriteBatchBeginner beginner)
		{
		}
	}
}
