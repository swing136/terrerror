using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.UI
{
	// Token: 0x02000275 RID: 629
	public class EmptyDiagnosticsUI : INetDiagnosticsUI
	{
		// Token: 0x060020E8 RID: 8424 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Reset()
		{
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void CountReadMessage(int messageId, int messageLength)
		{
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void CountSentMessage(int messageId, int messageLength)
		{
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void CountReadModuleMessage(int moduleMessageId, int messageLength)
		{
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void CountSentModuleMessage(int moduleMessageId, int messageLength)
		{
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Draw(SpriteBatch spriteBatch)
		{
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void RotateSendRecvCounters()
		{
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x00538E1A File Offset: 0x0053701A
		public void GetLastSentRecvBytes(out int sent, out int recv)
		{
			sent = 0;
			recv = 0;
		}
	}
}
