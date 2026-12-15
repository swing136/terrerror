using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace Microsoft.Xna.Framework.Content.Pipeline.Tasks
{
	// Token: 0x0200009D RID: 157
	public class BuildXact : Task
	{
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00014550 File Offset: 0x00013950
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00014564 File Offset: 0x00013964
		[Required]
		public ITaskItem[] XactProjects
		{
			get
			{
				return this.xactProjects;
			}
			set
			{
				this.xactProjects = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00014578 File Offset: 0x00013978
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0001458C File Offset: 0x0001398C
		[Required]
		public string XnaFrameworkVersion
		{
			get
			{
				return this.xnaFrameworkVersion;
			}
			set
			{
				if (value == null)
				{
					base.Log.LogError(Resources.NullXnaFrameworkVersion, new object[0]);
				}
				this.xnaFrameworkVersion = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000330 RID: 816 RVA: 0x000145BC File Offset: 0x000139BC
		// (set) Token: 0x06000331 RID: 817 RVA: 0x000145D0 File Offset: 0x000139D0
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

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000332 RID: 818 RVA: 0x000145E4 File Offset: 0x000139E4
		// (set) Token: 0x06000333 RID: 819 RVA: 0x000145F8 File Offset: 0x000139F8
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

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0001460C File Offset: 0x00013A0C
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00014620 File Offset: 0x00013A20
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

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00014634 File Offset: 0x00013A34
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00014648 File Offset: 0x00013A48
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

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0001465C File Offset: 0x00013A5C
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00014670 File Offset: 0x00013A70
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

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00014684 File Offset: 0x00013A84
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00014698 File Offset: 0x00013A98
		public string LoggerRootDirectory
		{
			get
			{
				return this.loggerRootDirectory;
			}
			set
			{
				this.loggerRootDirectory = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600033C RID: 828 RVA: 0x000146AC File Offset: 0x00013AAC
		// (set) Token: 0x0600033D RID: 829 RVA: 0x000146C0 File Offset: 0x00013AC0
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

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000146D4 File Offset: 0x00013AD4
		// (set) Token: 0x0600033F RID: 831 RVA: 0x000146E8 File Offset: 0x00013AE8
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

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000340 RID: 832 RVA: 0x000146FC File Offset: 0x00013AFC
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00014710 File Offset: 0x00013B10
		public bool RebuildAll
		{
			get
			{
				return this.rebuildAll;
			}
			set
			{
				this.rebuildAll = value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00014724 File Offset: 0x00013B24
		[Output]
		public ITaskItem[] OutputXactFiles
		{
			get
			{
				return this.outputXactFiles;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000343 RID: 835 RVA: 0x00014738 File Offset: 0x00013B38
		[Output]
		public ITaskItem[] RebuiltXactFiles
		{
			get
			{
				return this.rebuiltXactFiles;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0001474C File Offset: 0x00013B4C
		[Output]
		public ITaskItem[] IntermediateFiles
		{
			get
			{
				return this.intermediateFiles;
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00014760 File Offset: 0x00013B60
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		public override bool Execute()
		{
			MSBuildLogger msbuildLogger = new MSBuildLogger(base.Log);
			try
			{
				BuildCoordinatorSettings settings;
				settings.ContentProjectGUID = this.contentProjectGUID;
				settings.TargetPlatform = BuildTaskUtils.ConvertToPlatformEnum(this.targetPlatform);
				settings.TargetProfile = BuildTaskUtils.ConvertToProfileEnum(this.targetProfile);
				settings.BuildConfiguration = this.buildConfiguration;
				settings.CompressContent = false;
				settings.RootDirectory = this.rootDirectory;
				settings.LoggerRootDirectory = this.loggerRootDirectory;
				settings.IntermediateDirectory = this.intermediateDirectory;
				settings.OutputDirectory = this.outputDirectory;
				settings.RebuildAll = this.rebuildAll;
				BuildXactCoordinator buildXactCoordinator = new BuildXactCoordinator(msbuildLogger, settings);
				foreach (ITaskItem taskItem in this.xactProjects)
				{
					string metadata = BuildTaskUtils.GetMetadata(taskItem, "FullPath");
					string text = BuildTaskUtils.GetMetadata(taskItem, "Name");
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = BuildTaskUtils.GetMetadata(taskItem, "Link");
						if (string.IsNullOrEmpty(text2))
						{
							text2 = buildXactCoordinator.GetRelativePath(metadata);
						}
						string directoryName = Path.GetDirectoryName(text2);
						if (!string.IsNullOrEmpty(directoryName))
						{
							text = Path.Combine(directoryName, text);
						}
					}
					if (!buildXactCoordinator.Build(metadata, text))
					{
						return false;
					}
				}
				this.outputXactFiles = BuildTaskUtils.ConvertToTaskItems(buildXactCoordinator.outputFiles.ToArray());
				this.rebuiltXactFiles = BuildTaskUtils.ConvertToTaskItems(buildXactCoordinator.rebuiltFiles.ToArray());
				this.intermediateFiles = BuildTaskUtils.ConvertToTaskItems(buildXactCoordinator.intermediateFiles.ToArray());
			}
			catch (Exception exception)
			{
				msbuildLogger.LogError(exception);
			}
			return !base.Log.HasLoggedErrors;
		}

		// Token: 0x0400020D RID: 525
		private ITaskItem[] xactProjects;

		// Token: 0x0400020E RID: 526
		private string xnaFrameworkVersion;

		// Token: 0x0400020F RID: 527
		private string contentProjectGUID;

		// Token: 0x04000210 RID: 528
		private string targetPlatform;

		// Token: 0x04000211 RID: 529
		private string targetProfile;

		// Token: 0x04000212 RID: 530
		private string buildConfiguration;

		// Token: 0x04000213 RID: 531
		private string rootDirectory;

		// Token: 0x04000214 RID: 532
		private string loggerRootDirectory;

		// Token: 0x04000215 RID: 533
		private string outputDirectory;

		// Token: 0x04000216 RID: 534
		private string intermediateDirectory;

		// Token: 0x04000217 RID: 535
		private bool rebuildAll;

		// Token: 0x04000218 RID: 536
		private ITaskItem[] outputXactFiles;

		// Token: 0x04000219 RID: 537
		private ITaskItem[] rebuiltXactFiles;

		// Token: 0x0400021A RID: 538
		private ITaskItem[] intermediateFiles;
	}
}
