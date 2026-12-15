using System;
using Microsoft.Xna.Framework;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020007A4 RID: 1956
	public class NameTagHandler : ITagHandler
	{
		// Token: 0x06003C1E RID: 15390 RVA: 0x00609E8F File Offset: 0x0060808F
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			return new TextSnippet("<" + text.Replace("\\[", "[").Replace("\\]", "]") + ">", baseColor);
		}

		// Token: 0x06003C1F RID: 15391 RVA: 0x00609EC5 File Offset: 0x006080C5
		public static string GenerateTag(string name)
		{
			return "[n:" + name.Replace("[", "\\[").Replace("]", "\\]") + "]";
		}
	}
}
