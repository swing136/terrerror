using System;

namespace Terraria.Utilities.FileBrowser
{
	// Token: 0x02000220 RID: 544
	public struct ExtensionFilter
	{
		// Token: 0x06001F68 RID: 8040 RVA: 0x0052F8C5 File Offset: 0x0052DAC5
		public ExtensionFilter(string filterName, params string[] filterExtensions)
		{
			this.Name = filterName;
			this.Extensions = filterExtensions;
		}

		// Token: 0x04001988 RID: 6536
		public string Name;

		// Token: 0x04001989 RID: 6537
		public string[] Extensions;
	}
}
