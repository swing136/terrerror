using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI.Chat
{
	// Token: 0x02000258 RID: 600
	public struct PositionedSnippet
	{
		// Token: 0x06001F39 RID: 7993 RVA: 0x005236F2 File Offset: 0x005218F2
		public PositionedSnippet(TextSnippet snippet, int origIndex, int line, Vector2 position, Vector2 size)
		{
			this.Snippet = snippet;
			this.OrigIndex = origIndex;
			this.Line = line;
			this.Position = position;
			this.Size = size;
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x00523719 File Offset: 0x00521919
		public void Scale(float scale)
		{
			this.Position *= scale;
			this.Size *= scale;
		}

		// Token: 0x04001A84 RID: 6788
		public readonly TextSnippet Snippet;

		// Token: 0x04001A85 RID: 6789
		public readonly int OrigIndex;

		// Token: 0x04001A86 RID: 6790
		public readonly int Line;

		// Token: 0x04001A87 RID: 6791
		public Vector2 Position;

		// Token: 0x04001A88 RID: 6792
		public Vector2 Size;
	}
}
