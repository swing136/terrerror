using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000087 RID: 135
	internal sealed class BuildItemCollection : Collection<BuildItem>
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00011840 File Offset: 0x00010C40
		// (set) Token: 0x06000298 RID: 664 RVA: 0x00011854 File Offset: 0x00010C54
		[SuppressMessage("Microsoft.Performance", "CA1811")]
		public bool BuildSuccessful
		{
			get
			{
				return this.buildSuccessful;
			}
			set
			{
				this.buildSuccessful = value;
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00011868 File Offset: 0x00010C68
		protected override void InsertItem(int index, BuildItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (this.requestTable.ContainsKey(item.BuildRequest))
			{
				throw new ArgumentException();
			}
			if (this.outputFilenameTable.ContainsKey(item.OutputFilename))
			{
				throw new ArgumentException();
			}
			base.InsertItem(index, item);
			this.requestTable.Add(item.BuildRequest, item);
			this.outputFilenameTable.Add(item.OutputFilename, item);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000118E4 File Offset: 0x00010CE4
		protected override void RemoveItem(int index)
		{
			BuildItem buildItem = base[index];
			base.RemoveItem(index);
			this.requestTable.Remove(buildItem.BuildRequest);
			this.outputFilenameTable.Remove(buildItem.OutputFilename);
			this.wantedItems.Remove(buildItem);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00011934 File Offset: 0x00010D34
		protected override void ClearItems()
		{
			base.ClearItems();
			this.requestTable.Clear();
			this.outputFilenameTable.Clear();
			this.wantedItems.Clear();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00011968 File Offset: 0x00010D68
		protected override void SetItem(int index, BuildItem item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0001197C File Offset: 0x00010D7C
		public BuildItem Find(BuildRequest request)
		{
			BuildItem result;
			if (this.requestTable.TryGetValue(request, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0001199C File Offset: 0x00010D9C
		public BuildItem Find(string outputFilename)
		{
			BuildItem result;
			if (this.outputFilenameTable.TryGetValue(outputFilename, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000119BC File Offset: 0x00010DBC
		public void WantItem(BuildItem item)
		{
			if (item.IsWanted)
			{
				return;
			}
			this.wantedItems.Add(item);
			item.IsWanted = true;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000119E8 File Offset: 0x00010DE8
		public BuildItem PopWantedItem()
		{
			if (this.wantedItems.Count <= 0)
			{
				return null;
			}
			int index = this.wantedItems.Count - 1;
			BuildItem result = this.wantedItems[index];
			this.wantedItems.RemoveAt(index);
			return result;
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00011A30 File Offset: 0x00010E30
		public int WantedItemsCount
		{
			get
			{
				return this.wantedItems.Count;
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00011A48 File Offset: 0x00010E48
		public void ReverseWantedItems(int fromIndex)
		{
			if (fromIndex < this.wantedItems.Count)
			{
				this.wantedItems.Reverse(fromIndex, this.wantedItems.Count - fromIndex);
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00011A7C File Offset: 0x00010E7C
		public bool RemoveUnwantedItems()
		{
			bool result = false;
			int i = 0;
			while (i < base.Count)
			{
				if (base[i].IsWanted)
				{
					i++;
				}
				else
				{
					base.RemoveAt(i);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00011AB8 File Offset: 0x00010EB8
		public void Save(string filename)
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			try
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(filename, xmlWriterSettings))
				{
					IntermediateSerializer.Serialize<BuildItemCollection>(xmlWriter, this, filename);
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				throw new PipelineException(ex.Message, ex);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00011B34 File Offset: 0x00010F34
		public static BuildItemCollection Load(string filename)
		{
			string text = null;
			return BuildItemCollection.Load(filename, ref text);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00011B4C File Offset: 0x00010F4C
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		public static BuildItemCollection Load(string filename, ref string rebuildReason)
		{
			BuildItemCollection buildItemCollection;
			try
			{
				if (File.Exists(filename))
				{
					using (XmlReader xmlReader = XmlReader.Create(filename))
					{
						buildItemCollection = IntermediateSerializer.Deserialize<BuildItemCollection>(xmlReader, filename);
					}
					buildItemCollection.BuildSuccessful = false;
				}
				else
				{
					buildItemCollection = new BuildItemCollection();
				}
			}
			catch
			{
				buildItemCollection = new BuildItemCollection();
				if (rebuildReason == null)
				{
					rebuildReason = string.Format(CultureInfo.CurrentCulture, Resources.RebuildBecauseCantLoadCache, new object[]
					{
						Path.GetFileName(filename)
					});
				}
			}
			buildItemCollection.previousOutputs = new List<string>();
			for (int i = 0; i < buildItemCollection.Count; i++)
			{
				buildItemCollection.previousOutputs.Add(buildItemCollection[i].OutputFilename);
				buildItemCollection.previousOutputs.AddRange(buildItemCollection[i].ExtraOutputFiles);
			}
			return buildItemCollection;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00011C3C File Offset: 0x0001103C
		public bool UpdateSettings(BuildCoordinatorSettings newSettings, ref string rebuildReason)
		{
			bool result = false;
			if (!newSettings.MatchesPreviousSettings(this.buildSettings))
			{
				result = true;
				if (rebuildReason == null && base.Count > 0)
				{
					rebuildReason = Resources.RebuildBecauseSettingsChanged;
				}
			}
			this.buildSettings = newSettings;
			return result;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00011C78 File Offset: 0x00011078
		public bool UpdateAssemblies(TimestampCache timestampCache, ref string rebuildReason)
		{
			bool result = false;
			Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
			foreach (Assembly assembly in new AssemblyScanner(false))
			{
				string location = assembly.Location;
				dictionary.Add(location, timestampCache.GetTimestamp(location));
			}
			if (this.assemblyTimestamps == null)
			{
				result = true;
			}
			else if (this.assemblyTimestamps.Count != dictionary.Count)
			{
				if (rebuildReason == null)
				{
					rebuildReason = Resources.RebuildBecauseAssembliesChanged;
				}
				result = true;
			}
			else
			{
				foreach (KeyValuePair<string, DateTime> keyValuePair in this.assemblyTimestamps)
				{
					DateTime d;
					if (!dictionary.TryGetValue(keyValuePair.Key, out d))
					{
						if (rebuildReason == null)
						{
							rebuildReason = Resources.RebuildBecauseAssembliesChanged;
						}
						result = true;
						break;
					}
					if (d != keyValuePair.Value)
					{
						if (rebuildReason == null)
						{
							rebuildReason = string.Format(CultureInfo.CurrentCulture, Resources.RebuildBecauseAssemblyChanged, new object[]
							{
								Path.GetFileName(keyValuePair.Key)
							});
						}
						result = true;
						break;
					}
				}
			}
			this.assemblyTimestamps = dictionary;
			return result;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00011DD4 File Offset: 0x000111D4
		public void GetAssemblyTimestamps(Dictionary<string, DateTime> timestamps)
		{
			foreach (KeyValuePair<string, DateTime> keyValuePair in this.assemblyTimestamps)
			{
				timestamps[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00011E40 File Offset: 0x00011240
		public void DeleteStaleOutputFiles()
		{
			List<string> list = new List<string>();
			foreach (string outputFilename in this.previousOutputs)
			{
				BuildItem buildItem = this.Find(outputFilename);
				if (buildItem != null)
				{
					list.Add(buildItem.OutputFilename);
					list.AddRange(buildItem.ExtraOutputFiles);
				}
			}
			foreach (string text in this.previousOutputs)
			{
				if (!list.Contains(text))
				{
					string absolutePath = this.buildSettings.GetAbsolutePath(text);
					PathUtils.SafeDeleteFileAndDirectories(absolutePath, new string[]
					{
						this.buildSettings.IntermediateDirectory,
						this.buildSettings.OutputDirectory
					});
				}
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00011F50 File Offset: 0x00011350
		public KeyValuePair<string, string>[] GetDuplicateWarnings()
		{
			bool flag = false;
			Dictionary<string, List<BuildItem>> dictionary = new Dictionary<string, List<BuildItem>>();
			foreach (BuildItem buildItem in this)
			{
				if ((buildItem.BuildRequest.BuildOptions & BuildOptions.IntermediateFile) == BuildOptions.None)
				{
					string sourceFilename = buildItem.BuildRequest.SourceFilename;
					if (dictionary.ContainsKey(sourceFilename))
					{
						flag = true;
					}
					else
					{
						dictionary.Add(sourceFilename, new List<BuildItem>());
					}
					dictionary[sourceFilename].Add(buildItem);
				}
			}
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			if (flag)
			{
				foreach (KeyValuePair<string, List<BuildItem>> keyValuePair in dictionary)
				{
					List<BuildItem> value = keyValuePair.Value;
					if (value.Count > 1)
					{
						string absolutePath = this.buildSettings.GetAbsolutePath(keyValuePair.Key);
						string duplicateWarning = this.GetDuplicateWarning(value);
						list.Add(new KeyValuePair<string, string>(absolutePath, duplicateWarning));
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00012080 File Offset: 0x00011480
		private string GetDuplicateWarning(List<BuildItem> outputs)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.CurrentCulture, Resources.WarnDuplicateAsset, new object[]
			{
				outputs.Count
			});
			foreach (BuildItem buildItem in outputs)
			{
				stringBuilder.Append(Environment.NewLine);
				string text = buildItem.BuildRequest.ProcessorName;
				if (string.IsNullOrEmpty(text))
				{
					text = Resources.WarnDuplicateAssetNoProcessor;
				}
				stringBuilder.AppendFormat(Resources.WarnDuplicateAssetBuiltUsing, buildItem.BuildRequest.ImporterName, text);
				string duplicateWarningReferees = this.GetDuplicateWarningReferees(buildItem);
				if (duplicateWarningReferees.Length > 0)
				{
					stringBuilder.AppendFormat(CultureInfo.CurrentCulture, Resources.WarnDuplicateAssetReferencedBy, new object[]
					{
						duplicateWarningReferees
					});
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0001217C File Offset: 0x0001157C
		private string GetDuplicateWarningReferees(BuildItem output)
		{
			List<string> list = new List<string>();
			foreach (BuildItem buildItem in this)
			{
				if ((buildItem.BuildRequest.BuildOptions & BuildOptions.IntermediateFile) == BuildOptions.None && buildItem.Requests.Contains(output.OutputFilename))
				{
					string text = buildItem.BuildRequest.SourceFilename;
					if (!string.IsNullOrEmpty(buildItem.BuildRequest.ProcessorName))
					{
						text = text + " (" + buildItem.BuildRequest.ProcessorName + ")";
					}
					list.Add(text);
				}
			}
			list.Sort(StringComparer.OrdinalIgnoreCase);
			return string.Join(", ", list.ToArray());
		}

		// Token: 0x040001B0 RID: 432
		private bool buildSuccessful;

		// Token: 0x040001B1 RID: 433
		private Dictionary<BuildRequest, BuildItem> requestTable = new Dictionary<BuildRequest, BuildItem>();

		// Token: 0x040001B2 RID: 434
		private Dictionary<string, BuildItem> outputFilenameTable = new Dictionary<string, BuildItem>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040001B3 RID: 435
		private List<BuildItem> wantedItems = new List<BuildItem>();

		// Token: 0x040001B4 RID: 436
		private List<string> previousOutputs;

		// Token: 0x040001B5 RID: 437
		[ContentSerializer(ElementName = "Settings")]
		private BuildCoordinatorSettings buildSettings;

		// Token: 0x040001B6 RID: 438
		[ContentSerializer(ElementName = "Assemblies", CollectionItemName = "Assembly")]
		private Dictionary<string, DateTime> assemblyTimestamps;
	}
}
