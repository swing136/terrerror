using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000084 RID: 132
	internal class BuildCoordinator : IDisposable
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000FFF0 File Offset: 0x0000F3F0
		public BuildCoordinatorSettings Settings
		{
			get
			{
				return this.settings;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00010004 File Offset: 0x0000F404
		public ImporterManager ImporterManager
		{
			get
			{
				if (this.importerManager == null)
				{
					this.importerManager = new ImporterManager(null);
				}
				return this.importerManager;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0001002C File Offset: 0x0000F42C
		public ProcessorManager ProcessorManager
		{
			get
			{
				if (this.processorManager == null)
				{
					this.processorManager = new ProcessorManager(null, false);
				}
				return this.processorManager;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00010054 File Offset: 0x0000F454
		public ContentCompiler ContentCompiler
		{
			get
			{
				if (this.contentCompiler == null)
				{
					this.contentCompiler = new ContentCompiler();
				}
				return this.contentCompiler;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0001007C File Offset: 0x0000F47C
		public BuildCoordinator(ContentBuildLogger buildLogger, BuildCoordinatorSettings settings, TimestampCache timestampCache)
		{
			if (buildLogger == null)
			{
				throw new ArgumentNullException("buildLogger");
			}
			if (!Enum.IsDefined(typeof(TargetPlatform), settings.TargetPlatform))
			{
				throw new ArgumentOutOfRangeException("settings.TargetPlatform");
			}
			settings.InitializePaths();
			buildLogger.LoggerRootDirectory = settings.LoggerRootDirectory;
			if (timestampCache == null)
			{
				timestampCache = new TimestampCache();
			}
			this.buildLogger = buildLogger;
			this.settings = settings;
			this.timestampCache = timestampCache;
			string text = null;
			this.buildItems = BuildItemCollection.Load(settings.CacheFilename, ref text);
			bool flag = this.buildItems.UpdateSettings(settings, ref text);
			bool flag2 = this.buildItems.UpdateAssemblies(timestampCache, ref text);
			if (flag || flag2)
			{
				this.buildItems.Clear();
				this.buildItemsChanged = true;
			}
			if (settings.RebuildAll)
			{
				buildLogger.LogMessage(Resources.RebuildAll, new object[0]);
				return;
			}
			if (text != null)
			{
				this.settings.RebuildAll = true;
				buildLogger.LogMessage("{0}", new object[]
				{
					text
				});
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0001019C File Offset: 0x0000F59C
		public void Dispose()
		{
			if (this.buildItems != null)
			{
				if (this.buildItemsChanged)
				{
					this.buildItems.DeleteStaleOutputFiles();
					this.buildItems.Save(this.settings.CacheFilename);
				}
				this.buildItems = null;
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x000101E4 File Offset: 0x0000F5E4
		public void RequestBuild(string sourceFilename, string assetName, string importerName, string processorName, OpaqueDataDictionary processorParameters)
		{
			if (string.IsNullOrEmpty(sourceFilename))
			{
				throw new ArgumentNullException("sourceFilename");
			}
			this.buildLogger.PushFile(sourceFilename);
			BuildRequest buildRequest = new BuildRequest();
			buildRequest.SourceFilename = sourceFilename;
			buildRequest.AssetName = assetName;
			buildRequest.ImporterName = importerName;
			buildRequest.ProcessorName = processorName;
			if (processorParameters != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in processorParameters)
				{
					buildRequest.ProcessorParameters.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			this.RequestBuild(buildRequest);
			this.buildLogger.PopFile();
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000102A4 File Offset: 0x0000F6A4
		public BuildItem RequestBuild(BuildRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (string.IsNullOrEmpty(request.SourceFilename))
			{
				throw new ArgumentNullException("request.SourceFilename");
			}
			if (!this.timestampCache.FileExists(request.SourceFilename))
			{
				throw new PipelineException(Resources.SourceAssetNotFound, new object[]
				{
					request.SourceFilename
				});
			}
			request.SourceFilename = request.SourceFilename.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
			request.SourceFilename = this.GetRelativePath(request.SourceFilename);
			if (!string.IsNullOrEmpty(request.AssetName))
			{
				if (Path.IsPathRooted(request.AssetName) || request.AssetName.Contains(".."))
				{
					throw new PipelineException(Resources.InvalidAssetName, new object[]
					{
						request.AssetName
					});
				}
				request.AssetName = request.AssetName.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
			}
			if (request.ImporterName == null)
			{
				request.ImporterName = this.ImporterManager.GuessFromFilename(request.SourceFilename);
			}
			BuildItem buildItem = this.buildItems.Find(request);
			if (buildItem != null && buildItem.BuildRequest.AssetName == null && request.AssetName != null)
			{
				this.RemoveBuildItem(buildItem);
				buildItem = null;
			}
			if (buildItem == null)
			{
				buildItem = new BuildItem();
				buildItem.BuildRequest = request;
				buildItem.OutputFilename = this.ChooseOutputFilename(request);
				buildItem.SetNeedsRebuild(Resources.RebuildNewAsset);
				this.buildItems.Add(buildItem);
				this.buildItemsChanged = true;
			}
			this.buildItems.WantItem(buildItem);
			return buildItem;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0001042C File Offset: 0x0000F82C
		private string ChooseOutputFilename(BuildRequest request)
		{
			string text;
			string text2;
			if ((request.BuildOptions & BuildOptions.IntermediateFile) != BuildOptions.None)
			{
				text = this.settings.IntermediateDirectory;
				text2 = ".xml";
			}
			else
			{
				text = this.settings.OutputDirectory;
				text2 = ".xnb";
			}
			string relativePath2;
			if (string.IsNullOrEmpty(request.AssetName))
			{
				if (!Path.IsPathRooted(request.SourceFilename))
				{
					string text3 = Path.GetDirectoryName(request.SourceFilename);
					string relativePath = this.GetRelativePath(this.settings.IntermediateDirectory);
					if (!string.IsNullOrEmpty(text3) && text3.StartsWith(relativePath, StringComparison.OrdinalIgnoreCase))
					{
						text3 = text3.Substring(relativePath.Length);
					}
					if (!string.IsNullOrEmpty(text3))
					{
						text = text + text3 + Path.DirectorySeparatorChar;
					}
				}
				string assetNameStub = BuildCoordinator.GetAssetNameStub(request.SourceFilename);
				int num = 0;
				do
				{
					relativePath2 = this.GetRelativePath(string.Concat(new object[]
					{
						text,
						assetNameStub,
						'_',
						num,
						text2
					}));
					num++;
				}
				while (this.buildItems.Find(relativePath2) != null);
			}
			else
			{
				relativePath2 = this.GetRelativePath(text + request.AssetName + text2);
				BuildItem buildItem = this.buildItems.Find(relativePath2);
				if (buildItem != null)
				{
					if (buildItem.IsWanted)
					{
						throw new PipelineException(Resources.CompiledAssetFilenameConflict, new object[]
						{
							relativePath2
						});
					}
					this.RemoveBuildItem(buildItem);
				}
			}
			return relativePath2;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00010594 File Offset: 0x0000F994
		private static string GetAssetNameStub(string sourceFilename)
		{
			string text = Path.GetFileNameWithoutExtension(sourceFilename);
			text = BuildCoordinator.RemoveNonAnsiCharacters(text);
			if (text.Length > 32)
			{
				text = text.Substring(0, 32);
			}
			return text;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x000105C4 File Offset: 0x0000F9C4
		private static string RemoveNonAnsiCharacters(string value)
		{
			int i = 0;
			while (i < value.Length)
			{
				char c = value[i];
				if (c >= ' ' && c <= '~')
				{
					i++;
				}
				else
				{
					value = value.Remove(i, 1);
				}
			}
			return value;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00010604 File Offset: 0x0000FA04
		private void RemoveBuildItem(BuildItem item)
		{
			this.buildItems.Remove(item);
			string absolutePath = this.GetAbsolutePath(item.OutputFilename);
			this.rebuiltFiles.Remove(absolutePath);
			this.timestampCache.Remove(absolutePath);
			PathUtils.SafeDeleteFile(absolutePath);
			foreach (BuildItem buildItem in this.buildItems)
			{
				if (buildItem.Dependencies.ContainsKey(item.OutputFilename) || buildItem.Requests.Contains(item.OutputFilename))
				{
					buildItem.Dependencies.Remove(item.OutputFilename);
					buildItem.Requests.Remove(item.OutputFilename);
					buildItem.SetNeedsRebuild(string.Format(CultureInfo.CurrentCulture, Resources.RebuildReferenceRenamed, new object[]
					{
						item.OutputFilename
					}));
					buildItem.SourceTimestamp = DateTime.MinValue;
					if (buildItem.IsBuilt)
					{
						this.rebuiltFiles.Remove(this.GetAbsolutePath(buildItem.OutputFilename));
						buildItem.IsBuilt = false;
						buildItem.IsWanted = false;
						this.buildItems.WantItem(buildItem);
					}
				}
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00010750 File Offset: 0x0000FB50
		private object BuildAsset(BuildItem item)
		{
			if (item.IsBuilt)
			{
				return null;
			}
			object result;
			try
			{
				this.buildLogger.PushFile(this.GetAbsolutePath(item.BuildRequest.SourceFilename));
				object obj = this.BuildAssetWorker(item);
				item.IsBuilt = true;
				this.buildLogger.PopFile();
				result = obj;
			}
			catch
			{
				item.SourceTimestamp = DateTime.MinValue;
				this.buildItemsChanged = true;
				throw;
			}
			return result;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000107D8 File Offset: 0x0000FBD8
		private object BuildAssetWorker(BuildItem item)
		{
			string text = null;
			if (!this.NeedIncrementalBuild(item, ref text))
			{
				this.buildLogger.LogMessage(Resources.BuildLogAlreadyUpToDate, new object[]
				{
					item.OutputFilename
				});
				return null;
			}
			bool flag = this.GetAbsolutePath(item.BuildRequest.SourceFilename).StartsWith(this.settings.IntermediateDirectory, StringComparison.OrdinalIgnoreCase);
			bool flag2 = item.BuildRequest.BuildOptions == (BuildOptions.IntermediateFile | BuildOptions.DontCacheImportedData);
			if (!flag && !flag2)
			{
				this.buildLogger.LogImportantMessage(Resources.BuildLogBuilding, new object[]
				{
					item.BuildRequest.SourceFilename,
					item.OutputFilename
				});
				if (text != null)
				{
					this.buildLogger.LogMessage("{0}", new object[]
					{
						text
					});
				}
			}
			this.buildItemsChanged = true;
			item.Dependencies.Clear();
			item.Requests.Clear();
			item.ExtraOutputFiles.Clear();
			object obj = this.ImportAsset(item);
			string processorName = item.BuildRequest.ProcessorName;
			if (!string.IsNullOrEmpty(processorName))
			{
				ContentIdentity contentIdentity = new ContentIdentity(this.settings.GetAbsolutePath(item.BuildRequest.SourceFilename));
				IContentProcessor instance = this.ProcessorManager.GetInstance(processorName, item.BuildRequest.ProcessorParameters, contentIdentity, this.buildLogger);
				this.buildLogger.LogMessage(Resources.BuildLogProcessing, new object[]
				{
					item.BuildRequest.SourceFilename,
					instance.GetType()
				});
				if (!instance.InputType.IsAssignableFrom(obj.GetType()))
				{
					throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.WrongContentProcessorInputType, new object[]
					{
						processorName,
						instance.InputType,
						obj.GetType()
					}));
				}
				ContentProcessorContext context = new XnaContentProcessorContext(this, item, this.buildLogger, this.settings.TargetPlatform, this.settings.TargetProfile, this.settings.BuildConfiguration);
				obj = instance.Process(obj, context);
			}
			this.SerializeAsset(item, obj);
			return obj;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x000109EC File Offset: 0x0000FDEC
		private bool NeedIncrementalBuild(BuildItem item, ref string rebuildReason)
		{
			if (this.settings.RebuildAll)
			{
				return true;
			}
			if (item.NeedsRebuild == null)
			{
				if (this.incrementalRecurseDetector.Contains(item))
				{
					return false;
				}
				this.incrementalRecurseDetector.Add(item);
				if (this.TimestampsHaveChanged(item, ref rebuildReason))
				{
					item.SetNeedsRebuild(rebuildReason);
				}
				else
				{
					item.ClearNeedsRebuild();
				}
				this.incrementalRecurseDetector.Remove(item);
			}
			else if (item.NeedsRebuild.Value)
			{
				rebuildReason = item.RebuildReason;
			}
			return item.NeedsRebuild.Value;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00010A84 File Offset: 0x0000FE84
		private bool TimestampsHaveChanged(BuildItem item, ref string rebuildReason)
		{
			if (item.SourceTimestamp == DateTime.MinValue)
			{
				rebuildReason = Resources.RebuildNotBuilt;
				return true;
			}
			DateTime timestamp = this.timestampCache.GetTimestamp(this.GetAbsolutePath(item.BuildRequest.SourceFilename));
			if (timestamp != item.SourceTimestamp)
			{
				rebuildReason = string.Format(CultureInfo.CurrentCulture, Resources.RebuildDirtyDependency, new object[]
				{
					item.BuildRequest.SourceFilename
				});
				return true;
			}
			if (!this.timestampCache.FileExists(this.GetAbsolutePath(item.OutputFilename)))
			{
				rebuildReason = string.Format(CultureInfo.CurrentCulture, Resources.RebuildMissingOutput, new object[]
				{
					item.OutputFilename
				});
				return true;
			}
			foreach (string text in item.ExtraOutputFiles)
			{
				if (!this.timestampCache.FileExists(this.GetAbsolutePath(text)))
				{
					rebuildReason = string.Format(CultureInfo.CurrentCulture, Resources.RebuildMissingOutput, new object[]
					{
						text
					});
					return true;
				}
			}
			foreach (KeyValuePair<string, DateTime> keyValuePair in item.Dependencies)
			{
				BuildItem buildItem = this.buildItems.Find(keyValuePair.Key);
				if (buildItem != null)
				{
					if (this.NeedIncrementalBuild(buildItem, ref rebuildReason))
					{
						return true;
					}
				}
				else
				{
					DateTime timestamp2 = this.timestampCache.GetTimestamp(this.GetAbsolutePath(keyValuePair.Key));
					if (timestamp2 != keyValuePair.Value)
					{
						rebuildReason = string.Format(CultureInfo.CurrentCulture, Resources.RebuildDirtyDependency, new object[]
						{
							keyValuePair.Key
						});
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00010C94 File Offset: 0x00010094
		public object BuildAndLoadAsset(BuildItem item, BuildItem requestingItem)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if ((item.BuildRequest.BuildOptions & BuildOptions.IntermediateFile) == BuildOptions.None)
			{
				throw new InvalidOperationException(Resources.BuildAndLoadAssetNotIntermediate);
			}
			object obj = this.BuildAsset(item);
			if (obj == null)
			{
				this.buildLogger.LogMessage(Resources.BuildLogDeserializing, new object[]
				{
					item.OutputFilename
				});
				string absolutePath = this.GetAbsolutePath(item.OutputFilename);
				using (XmlReader xmlReader = XmlReader.Create(absolutePath))
				{
					obj = IntermediateSerializer.Deserialize<object>(xmlReader, absolutePath);
				}
			}
			this.AddDependency(requestingItem, this.GetAbsolutePath(item.OutputFilename));
			return obj;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00010D50 File Offset: 0x00010150
		private object ImportAsset(BuildItem item)
		{
			string absolutePath = this.GetAbsolutePath(item.BuildRequest.SourceFilename);
			if (!this.timestampCache.FileExists(absolutePath))
			{
				throw new PipelineException(Resources.SourceAssetNotFound, new object[]
				{
					absolutePath
				});
			}
			item.SourceTimestamp = this.timestampCache.GetTimestamp(absolutePath);
			string importerName = item.BuildRequest.ImporterName;
			ContentImporterAttribute importerAttribute = this.ImporterManager.GetImporterAttribute(importerName);
			if (importerAttribute.CacheImportedData && (item.BuildRequest.BuildOptions & BuildOptions.DontCacheImportedData) == BuildOptions.None)
			{
				return this.ImportAssetViaCache(item, importerName);
			}
			return this.ImportAssetDirectly(item, importerName);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00010DE8 File Offset: 0x000101E8
		private object ImportAssetDirectly(BuildItem item, string importerName)
		{
			IContentImporter instance = this.ImporterManager.GetInstance(importerName);
			string absolutePath = this.GetAbsolutePath(item.BuildRequest.SourceFilename);
			ContentImporterContext context = new XnaContentImporterContext(this, item, this.buildLogger);
			this.buildLogger.LogMessage(Resources.BuildLogImporting, new object[]
			{
				item.BuildRequest.SourceFilename,
				instance.GetType()
			});
			return instance.Import(absolutePath, context);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00010E5C File Offset: 0x0001025C
		private object ImportAssetViaCache(BuildItem item, string importerName)
		{
			BuildItem item2 = this.RequestBuild(new BuildRequest
			{
				SourceFilename = this.GetAbsolutePath(item.BuildRequest.SourceFilename),
				ImporterName = importerName,
				BuildOptions = (BuildOptions.IntermediateFile | BuildOptions.DontCacheImportedData)
			});
			return this.BuildAndLoadAsset(item2, item);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00010EA4 File Offset: 0x000102A4
		private void SerializeAsset(BuildItem item, object assetData)
		{
			PathUtils.CreateDirectory(Path.GetDirectoryName(this.GetAbsolutePath(item.OutputFilename)));
			string absolutePath = this.GetAbsolutePath(item.OutputFilename);
			this.timestampCache.Remove(absolutePath);
			try
			{
				if ((item.BuildRequest.BuildOptions & BuildOptions.IntermediateFile) != BuildOptions.None)
				{
					this.SerializeIntermediateAsset(item, assetData, absolutePath);
				}
				else
				{
					this.SerializeOutputAsset(item, assetData, absolutePath);
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				throw new PipelineException(ex.Message, ex);
			}
			catch
			{
				PathUtils.SafeDeleteFile(absolutePath);
				throw;
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00010F54 File Offset: 0x00010354
		private void SerializeIntermediateAsset(BuildItem item, object assetData, string outputFilename)
		{
			this.buildLogger.LogMessage(Resources.BuildLogSerializing, new object[]
			{
				item.OutputFilename
			});
			using (XmlWriter xmlWriter = XmlWriter.Create(outputFilename, new XmlWriterSettings
			{
				Indent = true
			}))
			{
				IntermediateSerializer.Serialize<object>(xmlWriter, assetData, outputFilename);
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00010FC8 File Offset: 0x000103C8
		private void SerializeOutputAsset(BuildItem item, object assetData, string outputFilename)
		{
			this.buildLogger.LogMessage(Resources.BuildLogCompiling, new object[]
			{
				item.OutputFilename
			});
			using (Stream stream = new FileStream(outputFilename, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				this.ContentCompiler.Compile(stream, assetData, this.settings.TargetPlatform, this.settings.TargetProfile, this.settings.CompressContent, this.settings.OutputDirectory, outputFilename);
			}
			this.rebuiltFiles.Add(outputFilename);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00011070 File Offset: 0x00010470
		public void RunTheBuild()
		{
			this.buildItems.ReverseWantedItems(0);
			BuildItem buildItem;
			while ((buildItem = this.buildItems.PopWantedItem()) != null)
			{
				if (!buildItem.IsBuilt)
				{
					int wantedItemsCount = this.buildItems.WantedItemsCount;
					this.BuildAsset(buildItem);
					foreach (string outputFilename in buildItem.Dependencies.Keys)
					{
						BuildItem buildItem2 = this.buildItems.Find(outputFilename);
						if (buildItem2 != null)
						{
							this.buildItems.WantItem(buildItem2);
						}
					}
					foreach (string outputFilename2 in buildItem.Requests)
					{
						this.buildItems.WantItem(this.buildItems.Find(outputFilename2));
					}
					this.buildItems.ReverseWantedItems(wantedItemsCount);
				}
			}
			this.buildItemsChanged |= this.buildItems.RemoveUnwantedItems();
			this.buildItems.BuildSuccessful = true;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000111B8 File Offset: 0x000105B8
		public string[] GetOutputFiles()
		{
			List<string> list = new List<string>();
			foreach (BuildItem buildItem in this.buildItems)
			{
				if ((buildItem.BuildRequest.BuildOptions & BuildOptions.IntermediateFile) == BuildOptions.None)
				{
					list.Add(this.GetAbsolutePath(buildItem.OutputFilename));
					foreach (string path in buildItem.ExtraOutputFiles)
					{
						list.Add(this.GetAbsolutePath(path));
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0001128C File Offset: 0x0001068C
		public string[] GetRebuiltFiles()
		{
			return this.rebuiltFiles.ToArray();
		}

		// Token: 0x06000284 RID: 644 RVA: 0x000112A4 File Offset: 0x000106A4
		public string[] GetIntermediateFiles()
		{
			List<string> list = new List<string>();
			list.Add(this.settings.CacheFilename);
			foreach (BuildItem buildItem in this.buildItems)
			{
				if ((buildItem.BuildRequest.BuildOptions & BuildOptions.IntermediateFile) != BuildOptions.None)
				{
					list.Add(this.GetAbsolutePath(buildItem.OutputFilename));
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00011334 File Offset: 0x00010734
		public Dictionary<string, DateTime> GetDependencyTimestamps()
		{
			Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
			foreach (BuildItem buildItem in this.buildItems)
			{
				dictionary[this.GetAbsolutePath(buildItem.BuildRequest.SourceFilename)] = buildItem.SourceTimestamp;
				foreach (KeyValuePair<string, DateTime> keyValuePair in buildItem.Dependencies)
				{
					if (this.buildItems.Find(keyValuePair.Key) == null)
					{
						dictionary[this.GetAbsolutePath(keyValuePair.Key)] = keyValuePair.Value;
					}
				}
			}
			this.buildItems.GetAssemblyTimestamps(dictionary);
			return dictionary;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00011434 File Offset: 0x00010834
		public KeyValuePair<string, string>[] GetWarnings()
		{
			return this.buildItems.GetDuplicateWarnings();
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0001144C File Offset: 0x0001084C
		public void AddDependency(BuildItem item, string filename)
		{
			string relativePath = this.GetRelativePath(filename);
			DateTime timestamp = this.timestampCache.GetTimestamp(filename);
			item.Dependencies[relativePath] = timestamp;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0001147C File Offset: 0x0001087C
		public void AddExtraOutput(BuildItem item, string filename)
		{
			string relativePath = this.GetRelativePath(filename);
			foreach (string text in item.ExtraOutputFiles)
			{
				if (text.Equals(relativePath, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			item.ExtraOutputFiles.Add(relativePath);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000114F4 File Offset: 0x000108F4
		public string GetRelativePath(string path)
		{
			string relativePath;
			try
			{
				relativePath = this.settings.GetRelativePath(path);
			}
			catch (ArgumentException ex)
			{
				throw new PipelineException(ex.Message, ex);
			}
			return relativePath;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00011540 File Offset: 0x00010940
		public string GetAbsolutePath(string path)
		{
			return this.settings.GetAbsolutePath(path);
		}

		// Token: 0x0400018C RID: 396
		public const string IntermediateExtension = ".xml";

		// Token: 0x0400018D RID: 397
		public const string OutputExtension = ".xnb";

		// Token: 0x0400018E RID: 398
		private ContentBuildLogger buildLogger;

		// Token: 0x0400018F RID: 399
		private BuildCoordinatorSettings settings;

		// Token: 0x04000190 RID: 400
		private TimestampCache timestampCache;

		// Token: 0x04000191 RID: 401
		private ImporterManager importerManager;

		// Token: 0x04000192 RID: 402
		private ProcessorManager processorManager;

		// Token: 0x04000193 RID: 403
		private ContentCompiler contentCompiler;

		// Token: 0x04000194 RID: 404
		private BuildItemCollection buildItems;

		// Token: 0x04000195 RID: 405
		private bool buildItemsChanged;

		// Token: 0x04000196 RID: 406
		private List<BuildItem> incrementalRecurseDetector = new List<BuildItem>();

		// Token: 0x04000197 RID: 407
		private List<string> rebuiltFiles = new List<string>();
	}
}
