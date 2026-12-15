using System;

namespace Terraria.Utilities
{
	// Token: 0x02000201 RID: 513
	public sealed class OldAttribute : Attribute
	{
		// Token: 0x06001EA8 RID: 7848 RVA: 0x0052CE23 File Offset: 0x0052B023
		public OldAttribute()
		{
			this.message = "";
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x0052CE36 File Offset: 0x0052B036
		public OldAttribute(string message)
		{
			this.message = message;
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06001EAA RID: 7850 RVA: 0x0052CE45 File Offset: 0x0052B045
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x0400191E RID: 6430
		private string message;
	}
}
