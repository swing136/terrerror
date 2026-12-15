using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200009A RID: 154
	[Serializable]
	public sealed class ProcessorParameterCollection : ReadOnlyCollection<ProcessorParameter>
	{
		// Token: 0x06000321 RID: 801 RVA: 0x00013B64 File Offset: 0x00012F64
		internal ProcessorParameterCollection(IEnumerable<ProcessorParameter> parameters) : base(new List<ProcessorParameter>(parameters))
		{
		}
	}
}
