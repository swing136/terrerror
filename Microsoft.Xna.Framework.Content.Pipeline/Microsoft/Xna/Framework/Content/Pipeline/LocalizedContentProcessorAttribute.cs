using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000091 RID: 145
	[Serializable]
	internal sealed class LocalizedContentProcessorAttribute : ContentProcessorAttribute
	{
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00012A4C File Offset: 0x00011E4C
		public override string DisplayName
		{
			get
			{
				return Resources.ResourceManager.GetString(this.resourceName);
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00012A6C File Offset: 0x00011E6C
		public LocalizedContentProcessorAttribute(string resourceName)
		{
			this.resourceName = resourceName;
		}

		// Token: 0x040001CE RID: 462
		private string resourceName;
	}
}
