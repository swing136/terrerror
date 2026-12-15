using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001F2 RID: 498
	public class WorldGenSnapshot
	{
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x0052B817 File Offset: 0x00529A17
		// (set) Token: 0x06001E47 RID: 7751 RVA: 0x0052B81F File Offset: 0x00529A1F
		public WorldManifest Manifest { get; private set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x0052B828 File Offset: 0x00529A28
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x0052B830 File Offset: 0x00529A30
		private string Path { get; set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x0052B839 File Offset: 0x00529A39
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x0052B841 File Offset: 0x00529A41
		private string GenVarsJson { get; set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x0052B84A File Offset: 0x00529A4A
		public List<GenPassResult> GenPassResults
		{
			get
			{
				return this.Manifest.GenPassResults;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06001E4D RID: 7757 RVA: 0x0052B858 File Offset: 0x00529A58
		public bool Outdated
		{
			get
			{
				if (!(this.Manifest.GitSHA != GitStatus.GitSHA) && !(this.Manifest.Version != Main.versionNumber))
				{
					return !this._matchingPasses.Zip(this.GenPassResults, (GenPass p, GenPassResult r) => p.Enabled == !r.Skipped).All((bool x) => x);
				}
				return true;
			}
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x0052B8EC File Offset: 0x00529AEC
		public override string ToString()
		{
			GenPassResult genPassResult = this.GenPassResults.Last<GenPassResult>();
			return string.Format("Pass - {0}, rand - {1:X8}, hash - {2:X8}", genPassResult.Name, genPassResult.RandNext, genPassResult.Hash);
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06001E4F RID: 7759 RVA: 0x0052B92B File Offset: 0x00529B2B
		private static string PathForActiveWorld
		{
			get
			{
				return System.IO.Path.ChangeExtension(Main.ActiveWorldFileData.Path, null) + WorldGenSnapshot.SnapshotFolderSuffix;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x0052B947 File Offset: 0x00529B47
		public static long EstimatedDiskUsage
		{
			get
			{
				return WorldGenSnapshot._snapshotSizeCache.Values.Sum();
			}
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x0052B958 File Offset: 0x00529B58
		public static void DeleteAllForCurrentWorld()
		{
			if (Directory.Exists(WorldGenSnapshot.PathForActiveWorld))
			{
				try
				{
					Directory.Delete(WorldGenSnapshot.PathForActiveWorld, true);
				}
				catch (Exception)
				{
				}
			}
			WorldGenSnapshot._snapshotSizeCache.Clear();
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x0052B99C File Offset: 0x00529B9C
		public static WorldGenSnapshot Create()
		{
			WorldGenSnapshot worldGenSnapshot = new WorldGenSnapshot
			{
				Manifest = WorldGen.Manifest.Clone(),
				GenVarsJson = WorldGenSnapshot.SnapshotGenVars.Serialize()
			};
			worldGenSnapshot._matchingPasses = WorldGenerator.CurrentController.Passes.GetRange(0, worldGenSnapshot.GenPassResults.Count);
			worldGenSnapshot.Path = System.IO.Path.Combine(WorldGenSnapshot.PathForActiveWorld, worldGenSnapshot + WorldGenSnapshot.Extension);
			if (!Directory.Exists(WorldGenSnapshot.PathForActiveWorld))
			{
				Directory.CreateDirectory(WorldGenSnapshot.PathForActiveWorld);
			}
			TileSnapshot.Create(worldGenSnapshot);
			using (BinaryWriter binaryWriter = new BinaryWriter(File.Create(worldGenSnapshot.Path)))
			{
				binaryWriter.Write(worldGenSnapshot.Manifest.Serialize());
				binaryWriter.Write(worldGenSnapshot.GenVarsJson);
				worldGenSnapshot._dataOffset = (int)binaryWriter.BaseStream.Position;
				TileSnapshot.Save(binaryWriter);
				WorldGenSnapshot._snapshotSizeCache[worldGenSnapshot.Path] = binaryWriter.BaseStream.Length;
			}
			return worldGenSnapshot;
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0052BAA4 File Offset: 0x00529CA4
		public static void Delete(WorldGenSnapshot snap)
		{
			try
			{
				File.Delete(snap.Path);
			}
			catch (Exception)
			{
			}
			WorldGenSnapshot._snapshotSizeCache.Remove(snap.Path);
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x0052BAE4 File Offset: 0x00529CE4
		public void ResaveForCurrentVersion()
		{
			this.Manifest = WorldGen.Manifest.Clone();
			this.GenVarsJson = WorldGenSnapshot.SnapshotGenVars.Serialize();
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (FileStream fileStream = File.OpenRead(this.Path))
				{
					fileStream.Seek((long)this._dataOffset, SeekOrigin.Current);
					fileStream.CopyTo(memoryStream);
				}
				memoryStream.Position = 0L;
				using (BinaryWriter binaryWriter = new BinaryWriter(File.Create(this.Path)))
				{
					binaryWriter.Write(this.Manifest.Serialize());
					binaryWriter.Write(this.GenVarsJson);
					this._dataOffset = (int)binaryWriter.BaseStream.Position;
					memoryStream.CopyTo(binaryWriter.BaseStream);
					WorldGenSnapshot._snapshotSizeCache[this.Path] = binaryWriter.BaseStream.Length;
				}
			}
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x0052BBF0 File Offset: 0x00529DF0
		public static Dictionary<GenPass, WorldGenSnapshot> LoadSnapshots(WorldManifest worldManifest, List<GenPass> passes)
		{
			WorldGenSnapshot._snapshotSizeCache.Clear();
			Dictionary<GenPass, WorldGenSnapshot> dictionary = new Dictionary<GenPass, WorldGenSnapshot>();
			Task.Factory.StartNew(delegate()
			{
				WorldGenSnapshot.DeleteSnapshotsForOtherWorlds(WorldGenSnapshot.PathForActiveWorld);
			});
			if (!Directory.Exists(WorldGenSnapshot.PathForActiveWorld))
			{
				return dictionary;
			}
			if (worldManifest == null)
			{
				Trace.WriteLine("Deleting old snapshots because a new world is being created (/regen was not used)");
				WorldGenSnapshot.DeleteAllForCurrentWorld();
				return dictionary;
			}
			using (IEnumerator<string> enumerator = Directory.EnumerateFiles(WorldGenSnapshot.PathForActiveWorld, "*" + WorldGenSnapshot.Extension).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					WorldGenSnapshot worldGenSnapshot;
					GenPass key;
					if (WorldGenSnapshot.ReadSnapshot(enumerator.Current, out worldGenSnapshot) && worldGenSnapshot.IsValidHistoryOf(worldManifest) && WorldGenSnapshot.FindMatchingGenPass(worldGenSnapshot.Manifest, passes, out key))
					{
						worldGenSnapshot._matchingPasses = passes.GetRange(0, worldGenSnapshot.GenPassResults.Count);
						dictionary[key] = worldGenSnapshot;
					}
					else
					{
						Trace.WriteLine(string.Format("Deleting snapshot ({0}) due to manifest mismatch. A change to the codebase has probably invalidated it.", worldGenSnapshot));
						WorldGenSnapshot.Delete(worldGenSnapshot);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0052BD00 File Offset: 0x00529F00
		private static void DeleteSnapshotsForOtherWorlds(string snapshotPathForActiveWorld)
		{
			string directoryName = System.IO.Path.GetDirectoryName(snapshotPathForActiveWorld);
			string fileName = System.IO.Path.GetFileName(snapshotPathForActiveWorld);
			foreach (string text in Directory.EnumerateDirectories(directoryName))
			{
				if (text.EndsWith(WorldGenSnapshot.SnapshotFolderSuffix) && !(System.IO.Path.GetFileName(text) == fileName))
				{
					Trace.WriteLine("Deleting snapshot directory: " + text);
					try
					{
						Directory.Delete(text, true);
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x0052BD98 File Offset: 0x00529F98
		private static bool FindMatchingGenPass(WorldManifest manifest, List<GenPass> passes, out GenPass pass)
		{
			pass = null;
			List<GenPassResult> genPassResults = manifest.GenPassResults;
			if (genPassResults.Count <= passes.Count)
			{
				if (genPassResults.Zip(passes, (GenPassResult r, GenPass p) => r.Name == p.Name).All((bool x) => x))
				{
					pass = passes[genPassResults.Count - 1];
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x0052BE1C File Offset: 0x0052A01C
		public bool IsValidHistoryOf(WorldManifest target)
		{
			return WorldGenSnapshot.StartsWith(target.GenPassResults, this.Manifest.GenPassResults);
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x0052BE34 File Offset: 0x0052A034
		private static bool StartsWith(List<GenPassResult> list, List<GenPassResult> prefix)
		{
			if (prefix.Count <= list.Count)
			{
				return list.Zip(prefix, (GenPassResult a, GenPassResult b) => a.Matches(b)).All((bool x) => x);
			}
			return false;
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x0052BE9C File Offset: 0x0052A09C
		private static bool ReadSnapshot(string path, out WorldGenSnapshot snap)
		{
			bool result;
			try
			{
				using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(path)))
				{
					snap = new WorldGenSnapshot
					{
						Path = path,
						Manifest = WorldManifest.Deserialize(binaryReader.ReadString()),
						GenVarsJson = binaryReader.ReadString(),
						_dataOffset = (int)binaryReader.BaseStream.Position
					};
					WorldGenSnapshot._snapshotSizeCache[path] = binaryReader.BaseStream.Length;
					result = true;
				}
			}
			catch (Exception ex)
			{
				Trace.WriteLine(string.Concat(new object[]
				{
					"Failed to read snapshot: ",
					path,
					", ",
					ex
				}));
				snap = null;
				result = false;
			}
			return result;
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x0052BF64 File Offset: 0x0052A164
		public void Load()
		{
			if (TileSnapshot.Context == this)
			{
				return;
			}
			using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(this.Path)))
			{
				binaryReader.BaseStream.Seek((long)this._dataOffset, SeekOrigin.Current);
				TileSnapshot.Load(binaryReader, this);
			}
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x0052BFC4 File Offset: 0x0052A1C4
		public void Restore()
		{
			this.Load();
			WorldGen.RestoreTemporaryStateChanges();
			WorldGen.Reset();
			WorldGen.Manifest = this.Manifest.Clone();
			WorldGenSnapshot.SnapshotGenVars.DeserializeAndApply(this.GenVarsJson);
			TileSnapshot.Restore();
			NPC[] npc = Main.npc;
			for (int i = 0; i < npc.Length; i++)
			{
				npc[i].active = false;
			}
			Main.NewText("Restored " + this, byte.MaxValue, byte.MaxValue, 0);
		}

		// Token: 0x040018F4 RID: 6388
		private int _dataOffset;

		// Token: 0x040018F5 RID: 6389
		private List<GenPass> _matchingPasses;

		// Token: 0x040018F6 RID: 6390
		private static string SnapshotFolderSuffix = "_gensnapshots";

		// Token: 0x040018F7 RID: 6391
		private static string Extension = ".gensnapshot";

		// Token: 0x040018F8 RID: 6392
		private static IDictionary<string, long> _snapshotSizeCache = new Dictionary<string, long>();

		// Token: 0x020001F3 RID: 499
		[JsonConverter(typeof(WorldGenSnapshot.SnapshotGenVars))]
		private class SnapshotGenVars : JsonConverter
		{
			// Token: 0x06001E5F RID: 7775 RVA: 0x0052C059 File Offset: 0x0052A259
			public static string Serialize()
			{
				return JsonConvert.SerializeObject(new WorldGenSnapshot.SnapshotGenVars(), WorldGenSnapshot.SnapshotGenVars.SerializerSettings);
			}

			// Token: 0x06001E60 RID: 7776 RVA: 0x0052C06A File Offset: 0x0052A26A
			public static void DeserializeAndApply(string json)
			{
				JsonConvert.DeserializeObject<WorldGenSnapshot.SnapshotGenVars>(json, WorldGenSnapshot.SnapshotGenVars.SerializerSettings);
			}

			// Token: 0x06001E61 RID: 7777 RVA: 0x0052C078 File Offset: 0x0052A278
			public override bool CanConvert(Type objectType)
			{
				return objectType == typeof(WorldGenSnapshot.SnapshotGenVars);
			}

			// Token: 0x06001E62 RID: 7778 RVA: 0x0052C08C File Offset: 0x0052A28C
			public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
			{
				if (reader.TokenType != 1)
				{
					throw new JsonReaderException();
				}
				while (reader.Read() && reader.TokenType != 13)
				{
					if (reader.TokenType != 4)
					{
						throw new JsonReaderException("Expected PropertyName");
					}
					string key = (string)reader.Value;
					if (!reader.Read())
					{
						throw new JsonReaderException();
					}
					MemberInfo member;
					if (WorldGenSnapshot.SnapshotGenVars.fieldsAndProperties.TryGetValue(key, out member))
					{
						this.SetValue(member, serializer.Deserialize(reader, this.GetType(member)));
					}
					else
					{
						reader.Skip();
					}
				}
				return null;
			}

			// Token: 0x06001E63 RID: 7779 RVA: 0x0052C118 File Offset: 0x0052A318
			public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
			{
				writer.WriteStartObject();
				foreach (MemberInfo memberInfo in WorldGenSnapshot.SnapshotGenVars.fieldsAndProperties.Values)
				{
					writer.WritePropertyName(memberInfo.Name);
					serializer.Serialize(writer, this.GetValue(memberInfo), this.GetType(memberInfo));
				}
				writer.WriteEndObject();
			}

			// Token: 0x06001E64 RID: 7780 RVA: 0x0052C198 File Offset: 0x0052A398
			private Type GetType(MemberInfo member)
			{
				if (member is PropertyInfo)
				{
					return ((PropertyInfo)member).PropertyType;
				}
				if (member is FieldInfo)
				{
					return ((FieldInfo)member).FieldType;
				}
				throw new ArgumentException(member.GetType().ToString());
			}

			// Token: 0x06001E65 RID: 7781 RVA: 0x0052C1D4 File Offset: 0x0052A3D4
			private object GetValue(MemberInfo member)
			{
				if (member is PropertyInfo)
				{
					return ((PropertyInfo)member).GetGetMethod().Invoke(null, null);
				}
				if (member is FieldInfo)
				{
					return ((FieldInfo)member).GetValue(null);
				}
				throw new ArgumentException(member.GetType().ToString());
			}

			// Token: 0x06001E66 RID: 7782 RVA: 0x0052C224 File Offset: 0x0052A424
			private void SetValue(MemberInfo member, object v)
			{
				if (member is PropertyInfo)
				{
					((PropertyInfo)member).GetSetMethod().Invoke(null, new object[]
					{
						v
					});
					return;
				}
				if (member is FieldInfo)
				{
					((FieldInfo)member).SetValue(null, v);
					return;
				}
				throw new ArgumentException(member.GetType().ToString());
			}

			// Token: 0x040018F9 RID: 6393
			public static JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
			{
				ContractResolver = new EasyDeserializationJsonContractResolver(),
				PreserveReferencesHandling = 1,
				ReferenceLoopHandling = 2,
				TypeNameHandling = 4
			};

			// Token: 0x040018FA RID: 6394
			private static Dictionary<string, MemberInfo> fieldsAndProperties = (from m in typeof(GenVars).GetFields(BindingFlags.Static | BindingFlags.Public).Concat(typeof(GenVars).GetProperties(BindingFlags.Static | BindingFlags.Public))
			where !(m is PropertyInfo) || ((PropertyInfo)m).CanWrite
			where !(m is FieldInfo) || !((FieldInfo)m).IsInitOnly
			where !m.GetCustomAttributes(typeof(JsonIgnoreAttribute), true).Any<object>()
			select m).ToDictionary((MemberInfo m) => m.Name);
		}
	}
}
