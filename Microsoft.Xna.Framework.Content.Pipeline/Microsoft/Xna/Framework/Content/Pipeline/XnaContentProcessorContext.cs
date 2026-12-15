using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200010C RID: 268
	internal class XnaContentProcessorContext : ContentProcessorContext
	{
		// Token: 0x06000679 RID: 1657 RVA: 0x00022564 File Offset: 0x00021964
		internal XnaContentProcessorContext(BuildCoordinator buildCoordinator, BuildItem buildItem, ContentBuildLogger logger, TargetPlatform targetPlatform, GraphicsProfile targetProfile, string buildConfiguration)
		{
			this.buildCoordinator = buildCoordinator;
			this.buildItem = buildItem;
			this.logger = logger;
			this.targetPlatform = targetPlatform;
			this.targetProfile = targetProfile;
			this.buildConfiguration = buildConfiguration;
			string contentAsXml = buildItem.BuildRequest.ProcessorParameters.GetContentAsXml();
			if (string.IsNullOrEmpty(contentAsXml))
			{
				this.parameters = new OpaqueDataDictionary();
				return;
			}
			using (StringReader stringReader = new StringReader(contentAsXml))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
					this.parameters = IntermediateSerializer.Deserialize<OpaqueDataDictionary>(xmlReader, null);
				}
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00022630 File Offset: 0x00021A30
		public override ContentBuildLogger Logger
		{
			get
			{
				return this.logger;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00022644 File Offset: 0x00021A44
		public override OpaqueDataDictionary Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x00022658 File Offset: 0x00021A58
		public override TargetPlatform TargetPlatform
		{
			get
			{
				return this.targetPlatform;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0002266C File Offset: 0x00021A6C
		public override GraphicsProfile TargetProfile
		{
			get
			{
				return this.targetProfile;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00022680 File Offset: 0x00021A80
		public override string BuildConfiguration
		{
			get
			{
				return this.buildConfiguration;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00022694 File Offset: 0x00021A94
		public override string OutputFilename
		{
			get
			{
				return this.buildCoordinator.GetAbsolutePath(this.buildItem.OutputFilename);
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x000226B8 File Offset: 0x00021AB8
		public override string OutputDirectory
		{
			get
			{
				return this.buildCoordinator.Settings.OutputDirectory;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x000226D8 File Offset: 0x00021AD8
		public override string IntermediateDirectory
		{
			get
			{
				return this.buildCoordinator.Settings.IntermediateDirectory;
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x000226F8 File Offset: 0x00021AF8
		public override void AddDependency(string filename)
		{
			this.buildCoordinator.AddDependency(this.buildItem, filename);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00022718 File Offset: 0x00021B18
		public override void AddOutputFile(string filename)
		{
			this.buildCoordinator.AddExtraOutput(this.buildItem, filename);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00022738 File Offset: 0x00021B38
		public override ExternalReference<TOutput> BuildAsset<TInput, TOutput>(ExternalReference<TInput> sourceAsset, string processorName, OpaqueDataDictionary processorParameters, string importerName, string assetName)
		{
			BuildItem buildItem = this.RequestBuild<TInput, TOutput>(sourceAsset, assetName, importerName, processorName, processorParameters, BuildOptions.None);
			if (!this.buildItem.Requests.Contains(buildItem.OutputFilename))
			{
				this.buildItem.Requests.Add(buildItem.OutputFilename);
			}
			string absolutePath = this.buildCoordinator.GetAbsolutePath(buildItem.OutputFilename);
			return new ExternalReference<TOutput>(absolutePath);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0002279C File Offset: 0x00021B9C
		public override TOutput BuildAndLoadAsset<TInput, TOutput>(ExternalReference<TInput> sourceAsset, string processorName, OpaqueDataDictionary processorParameters, string importerName)
		{
			BuildOptions buildOptions = BuildOptions.IntermediateFile;
			BuildItem item = this.RequestBuild<TInput, TOutput>(sourceAsset, null, importerName, processorName, processorParameters, buildOptions);
			return (TOutput)((object)this.buildCoordinator.BuildAndLoadAsset(item, this.buildItem));
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x000227D0 File Offset: 0x00021BD0
		private BuildItem RequestBuild<TInput, TOutput>(ExternalReference<TInput> sourceAsset, string assetName, string importerName, string processorName, OpaqueDataDictionary processorParameters, BuildOptions buildOptions)
		{
			if (sourceAsset == null)
			{
				throw new ArgumentNullException("sourceAsset");
			}
			if (string.IsNullOrEmpty(sourceAsset.Filename))
			{
				throw new ArgumentNullException("sourceAsset.Filename");
			}
			if (!string.IsNullOrEmpty(processorName))
			{
				this.buildCoordinator.ProcessorManager.ValidateProcessorTypes(processorName, typeof(TInput), typeof(TOutput));
			}
			BuildRequest buildRequest = new BuildRequest();
			buildRequest.SourceFilename = sourceAsset.Filename;
			buildRequest.AssetName = assetName;
			buildRequest.ImporterName = importerName;
			buildRequest.ProcessorName = processorName;
			buildRequest.BuildOptions = buildOptions;
			if (processorParameters != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in processorParameters)
				{
					buildRequest.ProcessorParameters.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			return this.buildCoordinator.RequestBuild(buildRequest);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x000228D0 File Offset: 0x00021CD0
		public override TOutput Convert<TInput, TOutput>(TInput input, string processorName, OpaqueDataDictionary processorParameters)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (string.IsNullOrEmpty(processorName))
			{
				throw new ArgumentNullException("processorName");
			}
			ProcessorManager processorManager = this.buildCoordinator.ProcessorManager;
			processorManager.ValidateProcessorTypes(processorName, typeof(TInput), typeof(TOutput));
			IContentProcessor instance = processorManager.GetInstance(processorName, processorParameters, null, this.logger);
			return (TOutput)((object)instance.Process(input, this));
		}

		// Token: 0x04000327 RID: 807
		private BuildCoordinator buildCoordinator;

		// Token: 0x04000328 RID: 808
		private BuildItem buildItem;

		// Token: 0x04000329 RID: 809
		private ContentBuildLogger logger;

		// Token: 0x0400032A RID: 810
		private OpaqueDataDictionary parameters;

		// Token: 0x0400032B RID: 811
		private TargetPlatform targetPlatform;

		// Token: 0x0400032C RID: 812
		private GraphicsProfile targetProfile;

		// Token: 0x0400032D RID: 813
		private string buildConfiguration;
	}
}
