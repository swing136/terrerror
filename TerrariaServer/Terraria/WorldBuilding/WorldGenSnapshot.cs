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
	// Token: 0x02000192 RID: 402
	public class WorldGenSnapshot
	{
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x004F7107 File Offset: 0x004F5307
		// (set) Token: 0x060019FC RID: 6652 RVA: 0x004F710F File Offset: 0x004F530F
		public WorldManifest Manifest { get; private set; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x004F7118 File Offset: 0x004F5318
		// (set) Token: 0x060019FE RID: 6654 RVA: 0x004F7120 File Offset: 0x004F5320
		private string Path { get; set; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x004F7129 File Offset: 0x004F5329
		// (set) Token: 0x06001A00 RID: 6656 RVA: 0x004F7131 File Offset: 0x004F5331
		private string GenVarsJson { get; set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x004F713A File Offset: 0x004F533A
		public List<GenPassResult> GenPassResults
		{
			get
			{
				return this.Manifest.GenPassResults;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x004F7148 File Offset: 0x004F5348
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

		// Token: 0x06001A03 RID: 6659 RVA: 0x004F71DC File Offset: 0x004F53DC
		public override string ToString()
		{
			GenPassResult genPassResult = this.GenPassResults.Last<GenPassResult>();
			return string.Format("Pass - {0}, rand - {1:X8}, hash - {2:X8}", genPassResult.Name, genPassResult.RandNext, genPassResult.Hash);
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06001A04 RID: 6660 RVA: 0x004F721B File Offset: 0x004F541B
		private static string PathForActiveWorld
		{
			get
			{
				return System.IO.Path.ChangeExtension(Main.ActiveWorldFileData.Path, null) + WorldGenSnapshot.SnapshotFolderSuffix;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06001A05 RID: 6661 RVA: 0x004F7237 File Offset: 0x004F5437
		public static long EstimatedDiskUsage
		{
			get
			{
				return WorldGenSnapshot._snapshotSizeCache.Values.Sum();
			}
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x004F7248 File Offset: 0x004F5448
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

		// Token: 0x06001A07 RID: 6663 RVA: 0x004F728C File Offset: 0x004F548C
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

		// Token: 0x06001A08 RID: 6664 RVA: 0x004F7394 File Offset: 0x004F5594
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

		// Token: 0x06001A09 RID: 6665 RVA: 0x004F73D4 File Offset: 0x004F55D4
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

		// Token: 0x06001A0A RID: 6666 RVA: 0x004F74E0 File Offset: 0x004F56E0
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

		// Token: 0x06001A0B RID: 6667 RVA: 0x004F75F0 File Offset: 0x004F57F0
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

		// Token: 0x06001A0C RID: 6668 RVA: 0x004F7688 File Offset: 0x004F5888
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

		// Token: 0x06001A0D RID: 6669 RVA: 0x004F770C File Offset: 0x004F590C
		public bool IsValidHistoryOf(WorldManifest target)
		{
			return WorldGenSnapshot.StartsWith(target.GenPassResults, this.Manifest.GenPassResults);
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x004F7724 File Offset: 0x004F5924
		private static bool StartsWith(List<GenPassResult> list, List<GenPassResult> prefix)
		{
			if (prefix.Count <= list.Count)
			{
				return list.Zip(prefix, (GenPassResult a, GenPassResult b) => a.Matches(b)).All((bool x) => x);
			}
			return false;
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x004F778C File Offset: 0x004F598C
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

		// Token: 0x06001A10 RID: 6672 RVA: 0x004F7854 File Offset: 0x004F5A54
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

		// Token: 0x06001A11 RID: 6673 RVA: 0x004F78B4 File Offset: 0x004F5AB4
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

		// Token: 0x04001618 RID: 5656
		private int _dataOffset;

		// Token: 0x04001619 RID: 5657
		private List<GenPass> _matchingPasses;

		// Token: 0x0400161A RID: 5658
		private static string SnapshotFolderSuffix = "_gensnapshots";

		// Token: 0x0400161B RID: 5659
		private static string Extension = ".gensnapshot";

		// Token: 0x0400161C RID: 5660
		private static IDictionary<string, long> _snapshotSizeCache = new Dictionary<string, long>();

		// Token: 0x02000193 RID: 403
		[JsonConverter(typeof(WorldGenSnapshot.SnapshotGenVars))]
		private class SnapshotGenVars : JsonConverter
		{
			// Token: 0x06001A14 RID: 6676 RVA: 0x004F7949 File Offset: 0x004F5B49
			public static string Serialize()
			{
				return JsonConvert.SerializeObject(new WorldGenSnapshot.SnapshotGenVars(), WorldGenSnapshot.SnapshotGenVars.SerializerSettings);
			}

			// Token: 0x06001A15 RID: 6677 RVA: 0x004F795A File Offset: 0x004F5B5A
			public static void DeserializeAndApply(string json)
			{
				JsonConvert.DeserializeObject<WorldGenSnapshot.SnapshotGenVars>(json, WorldGenSnapshot.SnapshotGenVars.SerializerSettings);
			}

			// Token: 0x06001A16 RID: 6678 RVA: 0x004F7968 File Offset: 0x004F5B68
			public override bool CanConvert(Type objectType)
			{
				return objectType == typeof(WorldGenSnapshot.SnapshotGenVars);
			}

			// Token: 0x06001A17 RID: 6679 RVA: 0x004F797C File Offset: 0x004F5B7C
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

			// Token: 0x06001A18 RID: 6680 RVA: 0x004F7A08 File Offset: 0x004F5C08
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

			// Token: 0x06001A19 RID: 6681 RVA: 0x004F7A88 File Offset: 0x004F5C88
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

			// Token: 0x06001A1A RID: 6682 RVA: 0x004F7AC4 File Offset: 0x004F5CC4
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

			// Token: 0x06001A1B RID: 6683 RVA: 0x004F7B14 File Offset: 0x004F5D14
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

			// Token: 0x0400161D RID: 5661
			public static JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
			{
				ContractResolver = new EasyDeserializationJsonContractResolver(),
				PreserveReferencesHandling = 1,
				ReferenceLoopHandling = 2,
				TypeNameHandling = 4
			};

			// Token: 0x0400161E RID: 5662
			private static Dictionary<string, MemberInfo> fieldsAndProperties = (from m in typeof(GenVars).GetFields(BindingFlags.Static | BindingFlags.Public).Concat(typeof(GenVars).GetProperties(BindingFlags.Static | BindingFlags.Public))
			where !(m is PropertyInfo) || ((PropertyInfo)m).CanWrite
			where !(m is FieldInfo) || !((FieldInfo)m).IsInitOnly
			where !m.GetCustomAttributes(typeof(JsonIgnoreAttribute), true).Any<object>()
			select m).ToDictionary((MemberInfo m) => m.Name);
		}
	}
}
