using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200010B RID: 267
	public abstract class ContentProcessorContext
	{
		// Token: 0x06000668 RID: 1640 RVA: 0x00022504 File Offset: 0x00021904
		public ContentProcessorContext()
		{
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000669 RID: 1641
		public abstract ContentBuildLogger Logger { get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600066A RID: 1642
		public abstract OpaqueDataDictionary Parameters { get; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600066B RID: 1643
		public abstract TargetPlatform TargetPlatform { get; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600066C RID: 1644
		public abstract GraphicsProfile TargetProfile { get; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600066D RID: 1645
		public abstract string BuildConfiguration { get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600066E RID: 1646
		public abstract string OutputFilename { get; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600066F RID: 1647
		public abstract string OutputDirectory { get; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000670 RID: 1648
		public abstract string IntermediateDirectory { get; }

		// Token: 0x06000671 RID: 1649
		public abstract void AddDependency(string filename);

		// Token: 0x06000672 RID: 1650
		public abstract void AddOutputFile(string filename);

		// Token: 0x06000673 RID: 1651
		public abstract ExternalReference<TOutput> BuildAsset<TInput, TOutput>(ExternalReference<TInput> sourceAsset, string processorName, OpaqueDataDictionary processorParameters, string importerName, string assetName);

		// Token: 0x06000674 RID: 1652 RVA: 0x00022518 File Offset: 0x00021918
		public ExternalReference<TOutput> BuildAsset<TInput, TOutput>(ExternalReference<TInput> sourceAsset, string processorName)
		{
			return this.BuildAsset<TInput, TOutput>(sourceAsset, processorName, null, null, null);
		}

		// Token: 0x06000675 RID: 1653
		public abstract TOutput BuildAndLoadAsset<TInput, TOutput>(ExternalReference<TInput> sourceAsset, string processorName, OpaqueDataDictionary processorParameters, string importerName);

		// Token: 0x06000676 RID: 1654 RVA: 0x00022530 File Offset: 0x00021930
		public TOutput BuildAndLoadAsset<TInput, TOutput>(ExternalReference<TInput> sourceAsset, string processorName)
		{
			return this.BuildAndLoadAsset<TInput, TOutput>(sourceAsset, processorName, null, null);
		}

		// Token: 0x06000677 RID: 1655
		public abstract TOutput Convert<TInput, TOutput>(TInput input, string processorName, OpaqueDataDictionary processorParameters);

		// Token: 0x06000678 RID: 1656 RVA: 0x00022548 File Offset: 0x00021948
		public TOutput Convert<TInput, TOutput>(TInput input, string processorName)
		{
			return this.Convert<TInput, TOutput>(input, processorName, new OpaqueDataDictionary());
		}
	}
}
