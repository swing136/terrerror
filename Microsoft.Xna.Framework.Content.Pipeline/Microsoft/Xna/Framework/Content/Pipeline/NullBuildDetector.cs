using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Build.Framework;
using Microsoft.Xna.Framework.Content.Pipeline.Tasks;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000095 RID: 149
	internal class NullBuildDetector
	{
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00012F94 File Offset: 0x00012394
		public string[] CachedOutputs
		{
			get
			{
				return this.cachedOutputs;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00012FA8 File Offset: 0x000123A8
		public string[] CachedIntermediates
		{
			get
			{
				return this.cachedIntermediates;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00012FBC File Offset: 0x000123BC
		public KeyValuePair<string, string>[] CachedWarnings
		{
			get
			{
				return this.cachedWarnings;
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00012FD0 File Offset: 0x000123D0
		public bool StartBuild(BuildCoordinatorSettings settings, ITaskItem[] pipelineAssemblies, ITaskItem[] sourceAssets, TimestampCache timestampCache)
		{
			string currentDirectory = Directory.GetCurrentDirectory();
			if (currentDirectory != this.cachedDirectory)
			{
				this.cachedDirectory = currentDirectory;
				this.cacheOk = false;
			}
			if (!this.cachedSettings.MatchesPreviousSettings(settings))
			{
				this.cachedSettings = settings;
				this.cacheOk = false;
			}
			if (settings.RebuildAll)
			{
				this.cacheOk = false;
			}
			string[] a = Array.ConvertAll<ITaskItem, string>(pipelineAssemblies, new Converter<ITaskItem, string>(NullBuildDetector.ConvertToPath));
			if (!NullBuildDetector.ArraysAreEqual<string>(a, this.cachedAssemblies))
			{
				this.cachedAssemblies = a;
				this.cacheOk = false;
			}
			NullBuildDetector.SourceItem[] a2 = Array.ConvertAll<ITaskItem, NullBuildDetector.SourceItem>(sourceAssets, new Converter<ITaskItem, NullBuildDetector.SourceItem>(NullBuildDetector.ConvertToSourceItem));
			if (!NullBuildDetector.ArraysAreEqual<NullBuildDetector.SourceItem>(a2, this.cachedItems))
			{
				this.cachedItems = a2;
				this.cacheOk = false;
			}
			if (this.cacheOk)
			{
				foreach (KeyValuePair<string, DateTime> keyValuePair in this.cachedTimestamps)
				{
					if (keyValuePair.Value != timestampCache.GetTimestamp(keyValuePair.Key))
					{
						this.cacheOk = false;
						break;
					}
				}
			}
			if (this.cacheOk && (NullBuildDetector.FilesAreMissing(this.cachedOutputs, timestampCache) || NullBuildDetector.FilesAreMissing(this.cachedIntermediates, timestampCache)))
			{
				this.cacheOk = false;
			}
			return !this.cacheOk;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00013138 File Offset: 0x00012538
		public void RecordDependencies(string[] outputFiles, string[] intermediateFiles, Dictionary<string, DateTime> dependencyTimestamps, KeyValuePair<string, string>[] warnings)
		{
			this.cachedOutputs = outputFiles;
			this.cachedIntermediates = intermediateFiles;
			this.cachedTimestamps = dependencyTimestamps;
			this.cachedWarnings = warnings;
			this.cacheOk = true;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0001316C File Offset: 0x0001256C
		private static bool ArraysAreEqual<T>(T[] a, T[] b) where T : IEquatable<T>
		{
			if (a == null != (b == null))
			{
				return false;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (!a[i].Equals(b[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000131C0 File Offset: 0x000125C0
		private static bool FilesAreMissing(string[] filenames, TimestampCache timestampCache)
		{
			foreach (string filename in filenames)
			{
				if (!timestampCache.FileExists(filename))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000131F4 File Offset: 0x000125F4
		private static string ConvertToPath(ITaskItem taskItem)
		{
			return taskItem.GetMetadata("FullPath");
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0001320C File Offset: 0x0001260C
		private static NullBuildDetector.SourceItem ConvertToSourceItem(ITaskItem taskItem)
		{
			return new NullBuildDetector.SourceItem
			{
				FullPath = taskItem.GetMetadata("FullPath"),
				Name = taskItem.GetMetadata("Name"),
				Importer = taskItem.GetMetadata("Importer"),
				Processor = taskItem.GetMetadata("Processor"),
				Link = taskItem.GetMetadata("Link"),
				ProcessorParameters = BuildTaskUtils.GetProcessorParameters(taskItem, "ProcessorParameters_")
			};
		}

		// Token: 0x040001D7 RID: 471
		private bool cacheOk;

		// Token: 0x040001D8 RID: 472
		private string cachedDirectory;

		// Token: 0x040001D9 RID: 473
		private BuildCoordinatorSettings cachedSettings;

		// Token: 0x040001DA RID: 474
		private string[] cachedAssemblies;

		// Token: 0x040001DB RID: 475
		private NullBuildDetector.SourceItem[] cachedItems;

		// Token: 0x040001DC RID: 476
		private string[] cachedOutputs;

		// Token: 0x040001DD RID: 477
		private string[] cachedIntermediates;

		// Token: 0x040001DE RID: 478
		private Dictionary<string, DateTime> cachedTimestamps;

		// Token: 0x040001DF RID: 479
		private KeyValuePair<string, string>[] cachedWarnings;

		// Token: 0x02000096 RID: 150
		private class SourceItem : IEquatable<NullBuildDetector.SourceItem>
		{
			// Token: 0x060002FC RID: 764 RVA: 0x0001329C File Offset: 0x0001269C
			public bool Equals(NullBuildDetector.SourceItem other)
			{
				return string.Equals(this.FullPath, other.FullPath) && string.Equals(this.Name, other.Name) && string.Equals(this.Importer, other.Importer) && string.Equals(this.Processor, other.Processor) && string.Equals(this.Link, other.Link) && object.Equals(this.ProcessorParameters.GetContentAsXml(), other.ProcessorParameters.GetContentAsXml());
			}

			// Token: 0x040001E0 RID: 480
			public string FullPath;

			// Token: 0x040001E1 RID: 481
			public string Name;

			// Token: 0x040001E2 RID: 482
			public string Importer;

			// Token: 0x040001E3 RID: 483
			public string Processor;

			// Token: 0x040001E4 RID: 484
			public string Link;

			// Token: 0x040001E5 RID: 485
			public OpaqueDataDictionary ProcessorParameters;
		}
	}
}
