using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000F0 RID: 240
	internal class XnaContentImporterContext : ContentImporterContext
	{
		// Token: 0x060005A3 RID: 1443 RVA: 0x0001D650 File Offset: 0x0001CA50
		internal XnaContentImporterContext(BuildCoordinator buildCoordinator, BuildItem buildItem, ContentBuildLogger logger)
		{
			this.buildCoordinator = buildCoordinator;
			this.buildItem = buildItem;
			this.logger = logger;
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001D678 File Offset: 0x0001CA78
		public override ContentBuildLogger Logger
		{
			get
			{
				return this.logger;
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001D68C File Offset: 0x0001CA8C
		public override void AddDependency(string filename)
		{
			this.buildCoordinator.AddDependency(this.buildItem, filename);
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001D6AC File Offset: 0x0001CAAC
		public override string OutputDirectory
		{
			get
			{
				return this.buildCoordinator.Settings.OutputDirectory;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001D6CC File Offset: 0x0001CACC
		public override string IntermediateDirectory
		{
			get
			{
				return this.buildCoordinator.Settings.IntermediateDirectory;
			}
		}

		// Token: 0x040002CF RID: 719
		private BuildCoordinator buildCoordinator;

		// Token: 0x040002D0 RID: 720
		private BuildItem buildItem;

		// Token: 0x040002D1 RID: 721
		private ContentBuildLogger logger;
	}
}
