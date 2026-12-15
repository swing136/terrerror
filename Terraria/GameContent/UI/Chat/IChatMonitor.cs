using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x02000797 RID: 1943
	public interface IChatMonitor
	{
		// Token: 0x06003BE5 RID: 15333
		void NewText(string newText, byte R = 255, byte G = 255, byte B = 255);

		// Token: 0x06003BE6 RID: 15334
		void NewTextMultiline(string text, bool force = false, Color c = default(Color), int WidthLimit = -1);

		// Token: 0x06003BE7 RID: 15335
		void DrawChat(bool drawingPlayerChat);

		// Token: 0x06003BE8 RID: 15336
		void Clear();

		// Token: 0x06003BE9 RID: 15337
		void Update();

		// Token: 0x06003BEA RID: 15338
		void Offset(int linesOffset);

		// Token: 0x06003BEB RID: 15339
		void ResetOffset();
	}
}
