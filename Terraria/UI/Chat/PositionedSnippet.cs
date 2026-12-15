using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI.Chat
{
	// Token: 0x020002A3 RID: 675
	public struct PositionedSnippet
	{
		// Token: 0x060022B5 RID: 8885 RVA: 0x00549BA0 File Offset: 0x00547DA0
		public PositionedSnippet(TextSnippet snippet, int origIndex, int line, Vector2 position, Vector2 size)
		{
			this.Snippet = snippet;
			this.OrigIndex = origIndex;
			this.Line = line;
			this.Position = position;
			this.Size = size;
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x00549BC7 File Offset: 0x00547DC7
		public void Scale(float scale)
		{
			this.Position *= scale;
			this.Size *= scale;
		}

		// Token: 0x04001CC6 RID: 7366
		public readonly TextSnippet Snippet;

		// Token: 0x04001CC7 RID: 7367
		public readonly int OrigIndex;

		// Token: 0x04001CC8 RID: 7368
		public readonly int Line;

		// Token: 0x04001CC9 RID: 7369
		public Vector2 Position;

		// Token: 0x04001CCA RID: 7370
		public Vector2 Size;
	}
}
