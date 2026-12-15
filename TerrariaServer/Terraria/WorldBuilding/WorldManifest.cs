using System;
using System.Collections.Generic;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200018F RID: 399
	public class WorldManifest
	{
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x004F6F4C File Offset: 0x004F514C
		// (set) Token: 0x060019EC RID: 6636 RVA: 0x004F6F54 File Offset: 0x004F5154
		public string Version { get; set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060019ED RID: 6637 RVA: 0x004F6F5D File Offset: 0x004F515D
		// (set) Token: 0x060019EE RID: 6638 RVA: 0x004F6F65 File Offset: 0x004F5165
		public string GitSHA { get; set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x004F6F70 File Offset: 0x004F5170
		public uint? FinalHash
		{
			get
			{
				if (this.GenPassResults.Count <= 0)
				{
					return null;
				}
				return this.GenPassResults[this.GenPassResults.Count - 1].Hash;
			}
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x004F6FB4 File Offset: 0x004F51B4
		public static WorldManifest Deserialize(string json)
		{
			try
			{
				if (!string.IsNullOrEmpty(json))
				{
					return JsonConvert.DeserializeObject<WorldManifest>(json, WorldManifest.SerializerSettings);
				}
			}
			catch (Exception value)
			{
				Trace.WriteLine(value);
			}
			return new WorldManifest();
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x004F6FF8 File Offset: 0x004F51F8
		public string Serialize()
		{
			return JsonConvert.SerializeObject(this, WorldManifest.SerializerSettings);
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x004F7005 File Offset: 0x004F5205
		public WorldManifest Clone()
		{
			return JsonConvert.DeserializeObject<WorldManifest>(JsonConvert.SerializeObject(this, WorldManifest.SerializerSettings), WorldManifest.SerializerSettings);
		}

		// Token: 0x0400160B RID: 5643
		public List<GenPassResult> GenPassResults = new List<GenPassResult>();

		// Token: 0x0400160C RID: 5644
		public static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = 4
		};
	}
}
