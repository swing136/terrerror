using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x0200010E RID: 270
	public sealed class ModelBoneContentCollection : ReadOnlyCollection<ModelBoneContent>
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x00022A1C File Offset: 0x00021E1C
		internal ModelBoneContentCollection(IList<ModelBoneContent> bones) : base(bones)
		{
		}
	}
}
