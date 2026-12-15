using System;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ReLogic.Graphics
{
	// Token: 0x02000021 RID: 33
	public static class DynamicSpriteFontExtensionMethods
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00004214 File Offset: 0x00002414
		public static void DrawString(this SpriteBatch spriteBatch, DynamicSpriteFont spriteFont, string text, Vector2 position, Color color)
		{
			Vector2 one = Vector2.One;
			spriteFont.InternalDraw(text, spriteBatch, position, color, 0f, Vector2.Zero, ref one, SpriteEffects.None, 0f);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004244 File Offset: 0x00002444
		public static void DrawString(this SpriteBatch spriteBatch, DynamicSpriteFont spriteFont, StringBuilder text, Vector2 position, Color color)
		{
			Vector2 one = Vector2.One;
			spriteFont.InternalDraw(text.ToString(), spriteBatch, position, color, 0f, Vector2.Zero, ref one, SpriteEffects.None, 0f);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000427C File Offset: 0x0000247C
		public static void DrawString(this SpriteBatch spriteBatch, DynamicSpriteFont spriteFont, string text, Vector2 position, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth)
		{
			Vector2 vector = default(Vector2);
			vector.X = scale;
			vector.Y = scale;
			spriteFont.InternalDraw(text, spriteBatch, position, color, rotation, origin, ref vector, effects, layerDepth);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000042B8 File Offset: 0x000024B8
		public static void DrawString(this SpriteBatch spriteBatch, DynamicSpriteFont spriteFont, StringBuilder text, Vector2 position, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth)
		{
			Vector2 vector = new Vector2(scale);
			spriteFont.InternalDraw(text.ToString(), spriteBatch, position, color, rotation, origin, ref vector, effects, layerDepth);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000042F0 File Offset: 0x000024F0
		public static void DrawString(this SpriteBatch spriteBatch, DynamicSpriteFont spriteFont, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, float layerDepth)
		{
			spriteFont.InternalDraw(text, spriteBatch, position, color, rotation, origin, ref scale, effects, layerDepth);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004314 File Offset: 0x00002514
		public static void DrawString(this SpriteBatch spriteBatch, DynamicSpriteFont spriteFont, StringBuilder text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, float layerDepth)
		{
			spriteFont.InternalDraw(text.ToString(), spriteBatch, position, color, rotation, origin, ref scale, effects, layerDepth);
		}
	}
}
