using System;
using Microsoft.Xna.Framework;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020006C6 RID: 1734
	public class NameTagHandler : ITagHandler
	{
		// Token: 0x06003C71 RID: 15473 RVA: 0x00620EEB File Offset: 0x0061F0EB
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			return new TextSnippet("<" + text.Replace("\\[", "[").Replace("\\]", "]") + ">", baseColor);
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x00620F21 File Offset: 0x0061F121
		public static string GenerateTag(string name)
		{
			return "[n:" + name.Replace("[", "\\[").Replace("]", "\\]") + "]";
		}
	}
}
