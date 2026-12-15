using System;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.IO;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001EF RID: 495
	public class WorldGenConfiguration : GameConfiguration
	{
		// Token: 0x06001E3B RID: 7739 RVA: 0x0052B624 File Offset: 0x00529824
		public WorldGenConfiguration(JObject configurationRoot) : base(configurationRoot)
		{
			this._biomeRoot = (((JObject)configurationRoot["Biomes"]) ?? new JObject());
			this._passRoot = (((JObject)configurationRoot["Passes"]) ?? new JObject());
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x0052B676 File Offset: 0x00529876
		public T CreateBiome<T>() where T : MicroBiome, new()
		{
			return this.CreateBiome<T>(typeof(T).Name);
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0052B690 File Offset: 0x00529890
		public T CreateBiome<T>(string name) where T : MicroBiome, new()
		{
			JToken jtoken;
			if (this._biomeRoot.TryGetValue(name, ref jtoken))
			{
				return jtoken.ToObject<T>();
			}
			return Activator.CreateInstance<T>();
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x0052B6BC File Offset: 0x005298BC
		public GameConfiguration GetPassConfiguration(string name)
		{
			JToken jtoken;
			if (this._passRoot.TryGetValue(name, ref jtoken))
			{
				return new GameConfiguration((JObject)jtoken);
			}
			return new GameConfiguration(new JObject());
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x0052B6F0 File Offset: 0x005298F0
		public static WorldGenConfiguration FromEmbeddedPath(string path)
		{
			WorldGenConfiguration result;
			using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path))
			{
				using (StreamReader streamReader = new StreamReader(manifestResourceStream))
				{
					result = new WorldGenConfiguration(JsonConvert.DeserializeObject<JObject>(streamReader.ReadToEnd()));
				}
			}
			return result;
		}

		// Token: 0x040018E7 RID: 6375
		private readonly JObject _biomeRoot;

		// Token: 0x040018E8 RID: 6376
		private readonly JObject _passRoot;
	}
}
