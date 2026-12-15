using System;

namespace Terraria.Utilities.FileBrowser
{
	// Token: 0x020001C0 RID: 448
	public struct ExtensionFilter
	{
		// Token: 0x06001B1D RID: 6941 RVA: 0x004FB1BD File Offset: 0x004F93BD
		public ExtensionFilter(string filterName, params string[] filterExtensions)
		{
			this.Name = filterName;
			this.Extensions = filterExtensions;
		}

		// Token: 0x040016AC RID: 5804
		public string Name;

		// Token: 0x040016AD RID: 5805
		public string[] Extensions;
	}
}
