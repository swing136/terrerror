using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000EB RID: 235
	public abstract class ContentImporter<T> : IContentImporter
	{
		// Token: 0x06000592 RID: 1426
		public abstract T Import(string filename, ContentImporterContext context);

		// Token: 0x06000593 RID: 1427 RVA: 0x0001D1A4 File Offset: 0x0001C5A4
		object IContentImporter.Import(string filename, ContentImporterContext context)
		{
			return this.Import(filename, context);
		}
	}
}
