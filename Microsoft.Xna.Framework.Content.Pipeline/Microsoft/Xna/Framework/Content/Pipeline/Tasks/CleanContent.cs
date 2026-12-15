using System;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace Microsoft.Xna.Framework.Content.Pipeline.Tasks
{
	// Token: 0x0200008B RID: 139
	public class CleanContent : Task
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00012408 File Offset: 0x00011808
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0001241C File Offset: 0x0001181C
		public string ContentProjectGUID
		{
			get
			{
				return this.contentProjectGUID;
			}
			set
			{
				this.contentProjectGUID = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00012430 File Offset: 0x00011830
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00012444 File Offset: 0x00011844
		[Required]
		public string TargetPlatform
		{
			get
			{
				return this.targetPlatform;
			}
			set
			{
				this.targetPlatform = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00012458 File Offset: 0x00011858
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0001246C File Offset: 0x0001186C
		[Required]
		public string TargetProfile
		{
			get
			{
				return this.targetProfile;
			}
			set
			{
				this.targetProfile = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00012480 File Offset: 0x00011880
		// (set) Token: 0x060002BC RID: 700 RVA: 0x00012494 File Offset: 0x00011894
		public string BuildConfiguration
		{
			get
			{
				return this.buildConfiguration;
			}
			set
			{
				this.buildConfiguration = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060002BD RID: 701 RVA: 0x000124A8 File Offset: 0x000118A8
		// (set) Token: 0x060002BE RID: 702 RVA: 0x000124BC File Offset: 0x000118BC
		public string RootDirectory
		{
			get
			{
				return this.rootDirectory;
			}
			set
			{
				this.rootDirectory = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060002BF RID: 703 RVA: 0x000124D0 File Offset: 0x000118D0
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x000124E4 File Offset: 0x000118E4
		public string IntermediateDirectory
		{
			get
			{
				return this.intermediateDirectory;
			}
			set
			{
				this.intermediateDirectory = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x000124F8 File Offset: 0x000118F8
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0001250C File Offset: 0x0001190C
		public string OutputDirectory
		{
			get
			{
				return this.outputDirectory;
			}
			set
			{
				this.outputDirectory = value;
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00012520 File Offset: 0x00011920
		public override bool Execute()
		{
			try
			{
				BuildCoordinatorSettings buildCoordinatorSettings;
				buildCoordinatorSettings.ContentProjectGUID = this.contentProjectGUID;
				buildCoordinatorSettings.TargetPlatform = BuildTaskUtils.ConvertToPlatformEnum(this.targetPlatform);
				buildCoordinatorSettings.TargetProfile = BuildTaskUtils.ConvertToProfileEnum(this.targetProfile);
				buildCoordinatorSettings.BuildConfiguration = this.buildConfiguration;
				buildCoordinatorSettings.CompressContent = false;
				buildCoordinatorSettings.RootDirectory = this.rootDirectory;
				buildCoordinatorSettings.LoggerRootDirectory = null;
				buildCoordinatorSettings.IntermediateDirectory = this.intermediateDirectory;
				buildCoordinatorSettings.OutputDirectory = this.outputDirectory;
				buildCoordinatorSettings.RebuildAll = false;
				buildCoordinatorSettings.InitializePaths();
				BuildItemCollection buildItemCollection = BuildItemCollection.Load(buildCoordinatorSettings.CacheFilename);
				if (buildItemCollection.Count > 0)
				{
					base.Log.LogMessage(Resources.CleaningContent, new object[0]);
				}
				buildItemCollection.Clear();
				buildItemCollection.DeleteStaleOutputFiles();
				PathUtils.SafeDeleteFile(buildCoordinatorSettings.CacheFilename);
			}
			catch (PipelineException ex)
			{
				base.Log.LogError("{0}", new object[]
				{
					ex.Message
				});
			}
			return !base.Log.HasLoggedErrors;
		}

		// Token: 0x040001C1 RID: 449
		private string contentProjectGUID;

		// Token: 0x040001C2 RID: 450
		private string targetPlatform;

		// Token: 0x040001C3 RID: 451
		private string targetProfile;

		// Token: 0x040001C4 RID: 452
		private string buildConfiguration;

		// Token: 0x040001C5 RID: 453
		private string rootDirectory;

		// Token: 0x040001C6 RID: 454
		private string intermediateDirectory;

		// Token: 0x040001C7 RID: 455
		private string outputDirectory;
	}
}
