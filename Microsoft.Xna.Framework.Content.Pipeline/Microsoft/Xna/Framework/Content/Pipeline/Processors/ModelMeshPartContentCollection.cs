using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000114 RID: 276
	public sealed class ModelMeshPartContentCollection : ReadOnlyCollection<ModelMeshPartContent>
	{
		// Token: 0x060006BB RID: 1723 RVA: 0x000231D0 File Offset: 0x000225D0
		internal ModelMeshPartContentCollection(IList<ModelMeshPartContent> parts) : base(parts)
		{
		}
	}
}
