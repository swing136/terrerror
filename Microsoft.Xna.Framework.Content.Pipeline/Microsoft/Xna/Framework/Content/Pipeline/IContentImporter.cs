using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000EA RID: 234
	public interface IContentImporter
	{
		// Token: 0x06000591 RID: 1425
		object Import(string filename, ContentImporterContext context);
	}
}
