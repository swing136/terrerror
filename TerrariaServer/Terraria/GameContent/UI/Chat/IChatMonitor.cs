using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020006B9 RID: 1721
	public interface IChatMonitor
	{
		// Token: 0x06003C38 RID: 15416
		void NewText(string newText, byte R = 255, byte G = 255, byte B = 255);

		// Token: 0x06003C39 RID: 15417
		void NewTextMultiline(string text, bool force = false, Color c = default(Color), int WidthLimit = -1);

		// Token: 0x06003C3A RID: 15418
		void DrawChat(bool drawingPlayerChat);

		// Token: 0x06003C3B RID: 15419
		void Clear();

		// Token: 0x06003C3C RID: 15420
		void Update();

		// Token: 0x06003C3D RID: 15421
		void Offset(int linesOffset);

		// Token: 0x06003C3E RID: 15422
		void ResetOffset();
	}
}
