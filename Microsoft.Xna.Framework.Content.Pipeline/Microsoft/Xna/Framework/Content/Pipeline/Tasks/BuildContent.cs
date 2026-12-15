using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using Microsoft.Xna.Framework.Content.Pipeline.Interop;

namespace Microsoft.Xna.Framework.Content.Pipeline.Tasks
{
	// Token: 0x02000082 RID: 130
	public class BuildContent : Task
	{
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000F7CC File Offset: 0x0000EBCC
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000F7E0 File Offset: 0x0000EBE0
		[Required]
		public ITaskItem[] PipelineAssemblies
		{
			get
			{
				return this.pipelineAssemblies;
			}
			set
			{
				this.pipelineAssemblies = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000F7F4 File Offset: 0x0000EBF4
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000F808 File Offset: 0x0000EC08
		public ITaskItem[] PipelineAssemblyDependencies
		{
			get
			{
				return this.pipelineAssemblyDependencies;
			}
			set
			{
				this.pipelineAssemblyDependencies = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000F81C File Offset: 0x0000EC1C
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000F830 File Offset: 0x0000EC30
		[Required]
		public ITaskItem[] SourceAssets
		{
			get
			{
				return this.sourceAssets;
			}
			set
			{
				this.sourceAssets = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000F844 File Offset: 0x0000EC44
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000F858 File Offset: 0x0000EC58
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

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000F86C File Offset: 0x0000EC6C
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000F880 File Offset: 0x0000EC80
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

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000F894 File Offset: 0x0000EC94
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000F8A8 File Offset: 0x0000ECA8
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

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000F8BC File Offset: 0x0000ECBC
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000F8D0 File Offset: 0x0000ECD0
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

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000F8E4 File Offset: 0x0000ECE4
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000F8F8 File Offset: 0x0000ECF8
		public bool CompressContent
		{
			get
			{
				return this.compressContent;
			}
			set
			{
				this.compressContent = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000F90C File Offset: 0x0000ED0C
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000F920 File Offset: 0x0000ED20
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

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000F934 File Offset: 0x0000ED34
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000F948 File Offset: 0x0000ED48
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000F95C File Offset: 0x0000ED5C
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000F970 File Offset: 0x0000ED70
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

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000F984 File Offset: 0x0000ED84
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000F998 File Offset: 0x0000ED98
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000F9AC File Offset: 0x0000EDAC
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000F9C0 File Offset: 0x0000EDC0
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000F9D4 File Offset: 0x0000EDD4
		[Output]
		public ITaskItem[] OutputContentFiles
		{
			get
			{
				return this.outputContentFiles;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000F9E8 File Offset: 0x0000EDE8
		[Output]
		public ITaskItem[] RebuiltContentFiles
		{
			get
			{
				return this.rebuiltContentFiles;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000F9FC File Offset: 0x0000EDFC
		[Output]
		public ITaskItem[] IntermediateFiles
		{
			get
			{
				return this.intermediateFiles;
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000FA10 File Offset: 0x0000EE10
		public override bool Execute()
		{
			try
			{
				BuildCoordinatorSettings settings;
				settings.ContentProjectGUID = this.contentProjectGUID;
				settings.TargetPlatform = BuildTaskUtils.ConvertToPlatformEnum(this.targetPlatform);
				settings.TargetProfile = BuildTaskUtils.ConvertToProfileEnum(this.targetProfile);
				settings.BuildConfiguration = this.buildConfiguration;
				settings.CompressContent = this.compressContent;
				settings.RootDirectory = this.rootDirectory;
				settings.LoggerRootDirectory = this.loggerRootDirectory;
				settings.IntermediateDirectory = this.intermediateDirectory;
				settings.OutputDirectory = this.outputDirectory;
				settings.RebuildAll = this.rebuildAll;
				if (this.SourceAssets.Length == 0)
				{
					try
					{
						WorkerAppDomain.InsideWorkerDomain = true;
						BuildContent.RemoteProxy proxy = new BuildContent.RemoteProxy();
						if (!this.RunTheBuild(proxy, settings, null, false))
						{
							return false;
						}
						goto IL_21A;
					}
					finally
					{
						WorkerAppDomain.InsideWorkerDomain = false;
					}
				}
				TimestampCache timestampCache = new TimestampCache();
				List<ITaskItem> list = new List<ITaskItem>(this.pipelineAssemblies);
				if (this.pipelineAssemblyDependencies != null)
				{
					list.AddRange(this.pipelineAssemblyDependencies);
				}
				if (!BuildContent.nullBuildDetector.StartBuild(settings, list.ToArray(), this.sourceAssets, timestampCache))
				{
					base.Log.LogMessage(Resources.BuildLogAllUpToDate, new object[0]);
					this.outputContentFiles = BuildTaskUtils.ConvertToTaskItems(BuildContent.nullBuildDetector.CachedOutputs);
					this.intermediateFiles = BuildTaskUtils.ConvertToTaskItems(BuildContent.nullBuildDetector.CachedIntermediates);
					this.rebuiltContentFiles = new ITaskItem[0];
					this.OutputWarnings(BuildContent.nullBuildDetector.CachedWarnings);
					return true;
				}
				using (WorkerAppDomain workerAppDomain = new WorkerAppDomain())
				{
					List<string> list2 = new List<string>();
					foreach (ITaskItem taskItem in this.pipelineAssemblies)
					{
						list2.Add(taskItem.ItemSpec);
					}
					List<string> list3 = new List<string>();
					if (this.pipelineAssemblyDependencies != null)
					{
						foreach (ITaskItem taskItem2 in this.pipelineAssemblyDependencies)
						{
							list3.Add(taskItem2.ItemSpec);
						}
					}
					workerAppDomain.LoadAssemblies(list2.ToArray(), list3.ToArray());
					BuildContent.RemoteProxy proxy2 = workerAppDomain.Create<BuildContent.RemoteProxy>();
					if (!this.RunTheBuild(proxy2, settings, timestampCache, true))
					{
						return false;
					}
				}
				IL_21A:;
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

		// Token: 0x06000262 RID: 610 RVA: 0x0000FCC0 File Offset: 0x0000F0C0
		private bool RunTheBuild(BuildContent.RemoteProxy proxy, BuildCoordinatorSettings settings, TimestampCache timestampCache, bool recordDependencies)
		{
			proxy.Initialize(base.Log);
			string[] array;
			string[] filenames;
			string[] filenames2;
			Dictionary<string, DateTime> dependencyTimestamps;
			KeyValuePair<string, string>[] warnings;
			using (new RemotingSponsor(base.Log))
			{
				if (!proxy.RunTheBuild(settings, timestampCache, this.sourceAssets, out array, out filenames, out filenames2, out dependencyTimestamps, out warnings))
				{
					return false;
				}
			}
			this.outputContentFiles = BuildTaskUtils.ConvertToTaskItems(array);
			this.rebuiltContentFiles = BuildTaskUtils.ConvertToTaskItems(filenames);
			this.intermediateFiles = BuildTaskUtils.ConvertToTaskItems(filenames2);
			if (recordDependencies)
			{
				BuildContent.nullBuildDetector.RecordDependencies(array, filenames2, dependencyTimestamps, warnings);
			}
			this.OutputWarnings(warnings);
			return true;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000FD70 File Offset: 0x0000F170
		private void OutputWarnings(KeyValuePair<string, string>[] warnings)
		{
			if (warnings.Length > 0)
			{
				MSBuildLogger msbuildLogger = new MSBuildLogger(base.Log);
				foreach (KeyValuePair<string, string> keyValuePair in warnings)
				{
					msbuildLogger.LogWarning(null, new ContentIdentity(keyValuePair.Key), "{0}", new object[]
					{
						keyValuePair.Value
					});
				}
			}
		}

		// Token: 0x04000178 RID: 376
		internal const string ProcessorParametersPrefix = "ProcessorParameters_";

		// Token: 0x04000179 RID: 377
		public const string CancelEventNameFormat = "Local\\Microsoft.Xna.GameStudio.ContentPipeline.CancelBuildEvent+{0}";

		// Token: 0x0400017A RID: 378
		private ITaskItem[] pipelineAssemblies;

		// Token: 0x0400017B RID: 379
		private ITaskItem[] pipelineAssemblyDependencies;

		// Token: 0x0400017C RID: 380
		private ITaskItem[] sourceAssets;

		// Token: 0x0400017D RID: 381
		private string contentProjectGUID;

		// Token: 0x0400017E RID: 382
		private string targetPlatform;

		// Token: 0x0400017F RID: 383
		private string targetProfile;

		// Token: 0x04000180 RID: 384
		private string buildConfiguration;

		// Token: 0x04000181 RID: 385
		private bool compressContent;

		// Token: 0x04000182 RID: 386
		private string rootDirectory;

		// Token: 0x04000183 RID: 387
		private string loggerRootDirectory;

		// Token: 0x04000184 RID: 388
		private string intermediateDirectory;

		// Token: 0x04000185 RID: 389
		private string outputDirectory;

		// Token: 0x04000186 RID: 390
		private bool rebuildAll;

		// Token: 0x04000187 RID: 391
		private ITaskItem[] outputContentFiles;

		// Token: 0x04000188 RID: 392
		private ITaskItem[] rebuiltContentFiles;

		// Token: 0x04000189 RID: 393
		private ITaskItem[] intermediateFiles;

		// Token: 0x0400018A RID: 394
		private static NullBuildDetector nullBuildDetector = new NullBuildDetector();

		// Token: 0x02000083 RID: 131
		private class RemoteProxy : MarshalByRefObject
		{
			// Token: 0x06000266 RID: 614 RVA: 0x0000FE04 File Offset: 0x0000F204
			public void Initialize(TaskLoggingHelper msbuildLog)
			{
				this.logger = new MSBuildLogger(msbuildLog);
			}

			// Token: 0x06000267 RID: 615 RVA: 0x0000FE20 File Offset: 0x0000F220
			[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
			[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
			public bool RunTheBuild(BuildCoordinatorSettings settings, TimestampCache timestampCache, ITaskItem[] sourceAssets, out string[] outputContent, out string[] rebuiltContent, out string[] intermediates, out Dictionary<string, DateTime> dependencyTimestamps, out KeyValuePair<string, string>[] warnings)
			{
				string[] array;
				intermediates = (array = null);
				string[] array2;
				rebuiltContent = (array2 = array);
				outputContent = array2;
				dependencyTimestamps = null;
				warnings = null;
				RefDeviceCache.Initialize();
				bool result;
				try
				{
					using (BuildCoordinator buildCoordinator = new BuildCoordinator(this.logger, settings, timestampCache))
					{
						foreach (ITaskItem asset in sourceAssets)
						{
							BuildContent.RemoteProxy.RequestBuild(buildCoordinator, asset);
						}
						buildCoordinator.RunTheBuild();
						outputContent = buildCoordinator.GetOutputFiles();
						rebuiltContent = buildCoordinator.GetRebuiltFiles();
						intermediates = buildCoordinator.GetIntermediateFiles();
						dependencyTimestamps = buildCoordinator.GetDependencyTimestamps();
						warnings = buildCoordinator.GetWarnings();
						result = true;
					}
				}
				catch (CancelBuildException)
				{
					result = false;
				}
				catch (Exception exception)
				{
					this.logger.LogError(exception);
					result = false;
				}
				finally
				{
					RefDeviceCache.Shutdown();
				}
				return result;
			}

			// Token: 0x06000268 RID: 616 RVA: 0x0000FF44 File Offset: 0x0000F344
			private static void RequestBuild(BuildCoordinator coordinator, ITaskItem asset)
			{
				string metadata = BuildTaskUtils.GetMetadata(asset, "FullPath");
				string text = BuildTaskUtils.GetMetadata(asset, "Name");
				string metadata2 = BuildTaskUtils.GetMetadata(asset, "Importer");
				string metadata3 = BuildTaskUtils.GetMetadata(asset, "Processor");
				OpaqueDataDictionary processorParameters = BuildTaskUtils.GetProcessorParameters(asset, "ProcessorParameters_");
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = BuildTaskUtils.GetMetadata(asset, "Link");
					if (string.IsNullOrEmpty(text2))
					{
						text2 = coordinator.GetRelativePath(metadata);
					}
					string directoryName = Path.GetDirectoryName(text2);
					if (!string.IsNullOrEmpty(directoryName))
					{
						text = Path.Combine(directoryName, text);
					}
				}
				coordinator.RequestBuild(metadata, text, metadata2, metadata3, processorParameters);
			}

			// Token: 0x0400018B RID: 395
			private MSBuildLogger logger;
		}
	}
}
