using System;
using System.Collections.Generic;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000161 RID: 353
	public class WorldManifest
	{
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x00525FFB File Offset: 0x005241FB
		// (set) Token: 0x06001C61 RID: 7265 RVA: 0x00526003 File Offset: 0x00524203
		public string Version { get; set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x0052600C File Offset: 0x0052420C
		// (set) Token: 0x06001C63 RID: 7267 RVA: 0x00526014 File Offset: 0x00524214
		public string GitSHA { get; set; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x00526020 File Offset: 0x00524220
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

		// Token: 0x06001C65 RID: 7269 RVA: 0x00526064 File Offset: 0x00524264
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

		// Token: 0x06001C66 RID: 7270 RVA: 0x005260A8 File Offset: 0x005242A8
		public string Serialize()
		{
			return JsonConvert.SerializeObject(this, WorldManifest.SerializerSettings);
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x005260B5 File Offset: 0x005242B5
		public WorldManifest Clone()
		{
			return JsonConvert.DeserializeObject<WorldManifest>(JsonConvert.SerializeObject(this, WorldManifest.SerializerSettings), WorldManifest.SerializerSettings);
		}

		// Token: 0x0400176D RID: 5997
		public List<GenPassResult> GenPassResults = new List<GenPassResult>();

		// Token: 0x0400176E RID: 5998
		public static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = 4
		};
	}
}
