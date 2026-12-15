using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000123 RID: 291
	internal class NullableReader<T> : ContentTypeReader<T?> where T : struct
	{
		// Token: 0x06001759 RID: 5977 RVA: 0x0003A708 File Offset: 0x00038908
		internal NullableReader()
		{
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x0003A710 File Offset: 0x00038910
		protected internal override void Initialize(ContentTypeReaderManager manager)
		{
			Type typeFromHandle = typeof(T);
			this.elementReader = manager.GetTypeReader(typeFromHandle);
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x0003A738 File Offset: 0x00038938
		protected internal override T? Read(ContentReader input, T? existingInstance)
		{
			if (input.ReadBoolean())
			{
				return new T?(input.ReadObject<T>(this.elementReader));
			}
			return null;
		}

		// Token: 0x04000ABD RID: 2749
		private ContentTypeReader elementReader;
	}
}
