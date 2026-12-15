using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000112 RID: 274
	public sealed class ModelMeshContentCollection : ReadOnlyCollection<ModelMeshContent>
	{
		// Token: 0x060006AE RID: 1710 RVA: 0x000230A0 File Offset: 0x000224A0
		internal ModelMeshContentCollection(IList<ModelMeshContent> meshes) : base(meshes)
		{
		}
	}
}
