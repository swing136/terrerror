using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000120 RID: 288
	internal class ListReader<T> : ContentTypeReader<List<T>>
	{
		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06001750 RID: 5968 RVA: 0x0003A2E5 File Offset: 0x000384E5
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0003A2F0 File Offset: 0x000384F0
		protected internal override void Initialize(ContentTypeReaderManager manager)
		{
			Type typeFromHandle = typeof(T);
			this.elementReader = manager.GetTypeReader(typeFromHandle);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x0003A318 File Offset: 0x00038518
		protected internal override List<T> Read(ContentReader input, List<T> existingInstance)
		{
			int num = input.ReadInt32();
			List<T> list = existingInstance;
			if (list == null)
			{
				list = new List<T>(num);
			}
			for (int i = 0; i < num; i++)
			{
				if (typeof(T).IsValueType)
				{
					list.Add(input.ReadObject<T>(this.elementReader));
				}
				else
				{
					int num2 = input.Read7BitEncodedInt();
					list.Add((num2 > 0) ? input.ReadObject<T>(input.TypeReaders[num2 - 1]) : default(T));
				}
			}
			return list;
		}

		// Token: 0x04000ABC RID: 2748
		private ContentTypeReader elementReader;
	}
}
