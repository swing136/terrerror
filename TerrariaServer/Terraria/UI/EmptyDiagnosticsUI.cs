using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.UI
{
	// Token: 0x02000234 RID: 564
	public class EmptyDiagnosticsUI : INetDiagnosticsUI
	{
		// Token: 0x06001E07 RID: 7687 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Reset()
		{
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x0001997E File Offset: 0x00017B7E
		public void CountReadMessage(int messageId, int messageLength)
		{
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x0001997E File Offset: 0x00017B7E
		public void CountSentMessage(int messageId, int messageLength)
		{
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x0001997E File Offset: 0x00017B7E
		public void CountReadModuleMessage(int moduleMessageId, int messageLength)
		{
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x0001997E File Offset: 0x00017B7E
		public void CountSentModuleMessage(int moduleMessageId, int messageLength)
		{
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Draw(SpriteBatch spriteBatch)
		{
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x0001997E File Offset: 0x00017B7E
		public void RotateSendRecvCounters()
		{
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x0051E806 File Offset: 0x0051CA06
		public void GetLastSentRecvBytes(out int sent, out int recv)
		{
			sent = 0;
			recv = 0;
		}
	}
}
