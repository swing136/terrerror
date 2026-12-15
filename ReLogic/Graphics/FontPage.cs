using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ReLogic.Graphics
{
	// Token: 0x0200001C RID: 28
	internal sealed class FontPage
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00003A7B File Offset: 0x00001C7B
		public FontPage(Texture2D texture, List<Rectangle> glyphs, List<Rectangle> padding, List<char> characters, List<Vector3> kerning)
		{
			this.Texture = texture;
			this.Glyphs = glyphs;
			this.Padding = padding;
			this.Characters = characters;
			this.Kerning = kerning;
		}

		// Token: 0x0400004C RID: 76
		public readonly Texture2D Texture;

		// Token: 0x0400004D RID: 77
		public readonly List<Rectangle> Glyphs;

		// Token: 0x0400004E RID: 78
		public readonly List<Rectangle> Padding;

		// Token: 0x0400004F RID: 79
		public readonly List<char> Characters;

		// Token: 0x04000050 RID: 80
		public readonly List<Vector3> Kerning;
	}
}
