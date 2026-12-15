using System;
using System.ComponentModel;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200008F RID: 143
	internal sealed class LocalizedDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x000129F0 File Offset: 0x00011DF0
		public LocalizedDescriptionAttribute(string resourceName) : base(Resources.ResourceManager.GetString(resourceName))
		{
		}
	}
}
