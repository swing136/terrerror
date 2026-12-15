using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000108 RID: 264
	internal class ArrayReader<T> : ContentTypeReader<T[]>
	{
		// Token: 0x0600171D RID: 5917 RVA: 0x0003998C File Offset: 0x00037B8C
		protected internal override void Initialize(ContentTypeReaderManager manager)
		{
			Type typeFromHandle = typeof(T);
			this.elementReader = manager.GetTypeReader(typeFromHandle);
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x000399B4 File Offset: 0x00037BB4
		protected internal override T[] Read(ContentReader input, T[] existingInstance)
		{
			uint num = input.ReadUInt32();
			T[] array = existingInstance;
			if (array == null)
			{
				array = new T[num];
			}
			if (typeof(T).IsValueType)
			{
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					array[(int)num2] = input.ReadObject<T>(this.elementReader);
				}
			}
			else
			{
				for (uint num3 = 0U; num3 < num; num3 += 1U)
				{
					int num4 = input.Read7BitEncodedInt();
					if (num4 > 0)
					{
						array[(int)num3] = input.ReadObject<T>(input.TypeReaders[num4 - 1]);
					}
					else
					{
						array[(int)num3] = default(T);
					}
				}
			}
			return array;
		}

		// Token: 0x04000AB6 RID: 2742
		private ContentTypeReader elementReader;
	}
}
