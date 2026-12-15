using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x0200011A RID: 282
	public class CompiledEffectContent : ContentItem
	{
		// Token: 0x060006EC RID: 1772 RVA: 0x0002399C File Offset: 0x00022D9C
		private CompiledEffectContent()
		{
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x000239B0 File Offset: 0x00022DB0
		public CompiledEffectContent(byte[] effectCode)
		{
			if (effectCode == null)
			{
				throw new ArgumentNullException("effectCode");
			}
			this.effectCode = effectCode;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000239D8 File Offset: 0x00022DD8
		public byte[] GetEffectCode()
		{
			return (byte[])this.effectCode.Clone();
		}

		// Token: 0x0400035A RID: 858
		[ContentSerializer(ElementName = "EffectCode", AllowNull = false)]
		private byte[] effectCode;
	}
}
