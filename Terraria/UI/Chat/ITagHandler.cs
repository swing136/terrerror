using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI.Chat
{
	// Token: 0x020002AA RID: 682
	public interface ITagHandler
	{
		// Token: 0x060022E6 RID: 8934
		TextSnippet Parse(string text, Color baseColor = default(Color), string options = null);
	}
}
