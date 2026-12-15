using System;
using System.ComponentModel;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200008E RID: 142
	internal sealed class LocalizedDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x060002D8 RID: 728 RVA: 0x000129D0 File Offset: 0x00011DD0
		public LocalizedDisplayNameAttribute(string resourceName) : base(Resources.ResourceManager.GetString(resourceName))
		{
		}
	}
}
