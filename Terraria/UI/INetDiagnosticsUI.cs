using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.UI
{
	// Token: 0x02000274 RID: 628
	public interface INetDiagnosticsUI
	{
		// Token: 0x060020E0 RID: 8416
		void Reset();

		// Token: 0x060020E1 RID: 8417
		void Draw(SpriteBatch spriteBatch);

		// Token: 0x060020E2 RID: 8418
		void CountReadMessage(int messageId, int messageLength);

		// Token: 0x060020E3 RID: 8419
		void CountSentMessage(int messageId, int messageLength);

		// Token: 0x060020E4 RID: 8420
		void CountReadModuleMessage(int moduleMessageId, int messageLength);

		// Token: 0x060020E5 RID: 8421
		void CountSentModuleMessage(int moduleMessageId, int messageLength);

		// Token: 0x060020E6 RID: 8422
		void RotateSendRecvCounters();

		// Token: 0x060020E7 RID: 8423
		void GetLastSentRecvBytes(out int sent, out int recv);
	}
}
