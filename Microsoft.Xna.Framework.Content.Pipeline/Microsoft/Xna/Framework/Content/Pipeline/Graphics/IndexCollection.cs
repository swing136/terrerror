using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000BF RID: 191
	public sealed class IndexCollection : Collection<int>
	{
		// Token: 0x0600040A RID: 1034 RVA: 0x00016CD8 File Offset: 0x000160D8
		public void AddRange(IEnumerable<int> indices)
		{
			if (indices == null)
			{
				throw new ArgumentNullException("indices");
			}
			foreach (int item in indices)
			{
				base.Items.Add(item);
			}
		}
	}
}
