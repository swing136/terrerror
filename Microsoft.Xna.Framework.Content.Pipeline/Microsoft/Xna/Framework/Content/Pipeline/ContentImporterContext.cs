using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000EC RID: 236
	public abstract class ContentImporterContext
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x0001D1D4 File Offset: 0x0001C5D4
		public ContentImporterContext()
		{
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000596 RID: 1430
		public abstract ContentBuildLogger Logger { get; }

		// Token: 0x06000597 RID: 1431
		public abstract void AddDependency(string filename);

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000598 RID: 1432
		public abstract string OutputDirectory { get; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000599 RID: 1433
		public abstract string IntermediateDirectory { get; }
	}
}
