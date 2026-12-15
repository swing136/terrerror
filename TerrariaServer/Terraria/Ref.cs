using System;

namespace Terraria
{
	// Token: 0x020000C0 RID: 192
	public class Ref<T>
	{
		// Token: 0x060011A9 RID: 4521 RVA: 0x00003B7A File Offset: 0x00001D7A
		public Ref()
		{
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x004232F1 File Offset: 0x004214F1
		public Ref(T value)
		{
			this.Value = value;
		}

		// Token: 0x04001193 RID: 4499
		public T Value;
	}
}
