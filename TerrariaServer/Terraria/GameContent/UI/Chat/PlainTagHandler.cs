using System;
using Microsoft.Xna.Framework;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020006C7 RID: 1735
	public class PlainTagHandler : ITagHandler
	{
		// Token: 0x06003C74 RID: 15476 RVA: 0x00620F51 File Offset: 0x0061F151
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			return new PlainTagHandler.PlainSnippet(text);
		}

		// Token: 0x020006C8 RID: 1736
		public class PlainSnippet : TextSnippet
		{
			// Token: 0x06003C76 RID: 15478 RVA: 0x00620F59 File Offset: 0x0061F159
			public PlainSnippet(string text = "") : base(text)
			{
			}

			// Token: 0x06003C77 RID: 15479 RVA: 0x00620F62 File Offset: 0x0061F162
			public PlainSnippet(string text, Color color) : base(text, color)
			{
			}

			// Token: 0x06003C78 RID: 15480 RVA: 0x00620F6C File Offset: 0x0061F16C
			public override Color GetVisibleColor()
			{
				return this.Color;
			}
		}
	}
}
