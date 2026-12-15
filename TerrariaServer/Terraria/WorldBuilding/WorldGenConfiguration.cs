using System;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.IO;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000183 RID: 387
	public class WorldGenConfiguration : GameConfiguration
	{
		// Token: 0x0600199F RID: 6559 RVA: 0x004F5DC4 File Offset: 0x004F3FC4
		public WorldGenConfiguration(JObject configurationRoot) : base(configurationRoot)
		{
			this._biomeRoot = (((JObject)configurationRoot["Biomes"]) ?? new JObject());
			this._passRoot = (((JObject)configurationRoot["Passes"]) ?? new JObject());
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x004F5E16 File Offset: 0x004F4016
		public T CreateBiome<T>() where T : MicroBiome, new()
		{
			return this.CreateBiome<T>(typeof(T).Name);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x004F5E30 File Offset: 0x004F4030
		public T CreateBiome<T>(string name) where T : MicroBiome, new()
		{
			JToken jtoken;
			if (this._biomeRoot.TryGetValue(name, ref jtoken))
			{
				return jtoken.ToObject<T>();
			}
			return Activator.CreateInstance<T>();
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x004F5E5C File Offset: 0x004F405C
		public GameConfiguration GetPassConfiguration(string name)
		{
			JToken jtoken;
			if (this._passRoot.TryGetValue(name, ref jtoken))
			{
				return new GameConfiguration((JObject)jtoken);
			}
			return new GameConfiguration(new JObject());
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x004F5E90 File Offset: 0x004F4090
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

		// Token: 0x040015D5 RID: 5589
		private readonly JObject _biomeRoot;

		// Token: 0x040015D6 RID: 5590
		private readonly JObject _passRoot;
	}
}
