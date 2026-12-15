using System;
using Microsoft.Xna.Framework;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020007A5 RID: 1957
	public class PlainTagHandler : ITagHandler
	{
		// Token: 0x06003C21 RID: 15393 RVA: 0x00609EF5 File Offset: 0x006080F5
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			return new PlainTagHandler.PlainSnippet(text);
		}

		// Token: 0x020007A6 RID: 1958
		public class PlainSnippet : TextSnippet
		{
			// Token: 0x06003C23 RID: 15395 RVA: 0x00609EFD File Offset: 0x006080FD
			public PlainSnippet(string text = "") : base(text)
			{
			}

			// Token: 0x06003C24 RID: 15396 RVA: 0x00609F06 File Offset: 0x00608106
			public PlainSnippet(string text, Color color) : base(text, color)
			{
			}

			// Token: 0x06003C25 RID: 15397 RVA: 0x00609F10 File Offset: 0x00608110
			public override Color GetVisibleColor()
			{
				return this.Color;
			}
		}
	}
}
