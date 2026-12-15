using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI.Chat
{
	// Token: 0x02000256 RID: 598
	public interface ITagHandler
	{
		// Token: 0x06001F30 RID: 7984
		TextSnippet Parse(string text, Color baseColor = default(Color), string options = null);
	}
}
