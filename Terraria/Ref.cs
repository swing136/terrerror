using System;

namespace Terraria
{
	// Token: 0x0200003A RID: 58
	public class Ref<T>
	{
		// Token: 0x060001ED RID: 493 RVA: 0x00003B7A File Offset: 0x00001D7A
		public Ref()
		{
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000139D8 File Offset: 0x00011BD8
		public Ref(T value)
		{
			this.Value = value;
		}

		// Token: 0x0400019F RID: 415
		public T Value;
	}
}
