using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.UI
{
	// Token: 0x02000233 RID: 563
	public interface INetDiagnosticsUI
	{
		// Token: 0x06001DFF RID: 7679
		void Reset();

		// Token: 0x06001E00 RID: 7680
		void Draw(SpriteBatch spriteBatch);

		// Token: 0x06001E01 RID: 7681
		void CountReadMessage(int messageId, int messageLength);

		// Token: 0x06001E02 RID: 7682
		void CountSentMessage(int messageId, int messageLength);

		// Token: 0x06001E03 RID: 7683
		void CountReadModuleMessage(int moduleMessageId, int messageLength);

		// Token: 0x06001E04 RID: 7684
		void CountSentModuleMessage(int moduleMessageId, int messageLength);

		// Token: 0x06001E05 RID: 7685
		void RotateSendRecvCounters();

		// Token: 0x06001E06 RID: 7686
		void GetLastSentRecvBytes(out int sent, out int recv);
	}
}
