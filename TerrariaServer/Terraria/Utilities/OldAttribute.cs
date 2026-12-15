using System;

namespace Terraria.Utilities
{
	// Token: 0x020001B2 RID: 434
	public sealed class OldAttribute : Attribute
	{
		// Token: 0x06001AC2 RID: 6850 RVA: 0x004F992A File Offset: 0x004F7B2A
		public OldAttribute()
		{
			this.message = "";
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x004F993D File Offset: 0x004F7B3D
		public OldAttribute(string message)
		{
			this.message = message;
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x004F994C File Offset: 0x004F7B4C
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x04001680 RID: 5760
		private string message;
	}
}
