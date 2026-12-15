using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020000AC RID: 172
	internal abstract class CollectionSerializer<TCollection, TElement> : ContentTypeSerializer<TCollection> where TCollection : ICollection<TElement>
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x000159DC File Offset: 0x00014DDC
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000159EC File Offset: 0x00014DEC
		public override bool ObjectIsEmpty(TCollection value)
		{
			return value.Count == 0;
		}
	}
}
