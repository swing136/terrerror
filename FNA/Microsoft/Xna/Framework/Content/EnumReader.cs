using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000119 RID: 281
	internal class EnumReader<T> : ContentTypeReader<T>
	{
		// Token: 0x06001742 RID: 5954 RVA: 0x0003A178 File Offset: 0x00038378
		protected internal override void Initialize(ContentTypeReaderManager manager)
		{
			Type underlyingType = Enum.GetUnderlyingType(typeof(T));
			this.elementReader = manager.GetTypeReader(underlyingType);
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0003A1A2 File Offset: 0x000383A2
		protected internal override T Read(ContentReader input, T existingInstance)
		{
			return input.ReadRawObject<T>(this.elementReader);
		}

		// Token: 0x04000ABB RID: 2747
		private ContentTypeReader elementReader;
	}
}
