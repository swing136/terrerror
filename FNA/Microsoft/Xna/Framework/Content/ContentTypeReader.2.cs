using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000145 RID: 325
	public abstract class ContentTypeReader<T> : ContentTypeReader
	{
		// Token: 0x060017BA RID: 6074 RVA: 0x0003B859 File Offset: 0x00039A59
		protected ContentTypeReader() : base(typeof(T))
		{
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0003B86C File Offset: 0x00039A6C
		protected internal override object Read(ContentReader input, object existingInstance)
		{
			if (existingInstance == null)
			{
				return this.Read(input, default(T));
			}
			return this.Read(input, (T)((object)existingInstance));
		}

		// Token: 0x060017BC RID: 6076
		protected internal abstract T Read(ContentReader input, T existingInstance);
	}
}
