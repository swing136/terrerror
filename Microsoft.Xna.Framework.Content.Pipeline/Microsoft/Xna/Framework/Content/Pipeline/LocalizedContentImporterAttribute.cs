using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000093 RID: 147
	[Serializable]
	internal sealed class LocalizedContentImporterAttribute : ContentImporterAttribute
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x00012BB8 File Offset: 0x00011FB8
		public LocalizedContentImporterAttribute(string resourceName, string fileExtension) : base(fileExtension)
		{
			this.DisplayName = Resources.ResourceManager.GetString(resourceName);
		}
	}
}
