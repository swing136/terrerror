using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D9 RID: 217
	public class EffectContent : ContentItem
	{
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0001AAD8 File Offset: 0x00019ED8
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0001AAEC File Offset: 0x00019EEC
		public string EffectCode
		{
			get
			{
				return this.effectCode;
			}
			set
			{
				this.effectCode = value;
			}
		}

		// Token: 0x040002AD RID: 685
		private string effectCode;
	}
}
