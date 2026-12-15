using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Terraria.ID;

namespace Terraria.GameContent.Metadata
{
	// Token: 0x020005B0 RID: 1456
	public static class TileMaterials
	{
		// Token: 0x06003343 RID: 13123 RVA: 0x005D320C File Offset: 0x005D140C
		static TileMaterials()
		{
			TileMaterials._materialsByName = TileMaterials.DeserializeEmbeddedResource<Dictionary<string, TileMaterial>>("Terraria.GameContent.Metadata.MaterialData.Materials.json");
			TileMaterial tileMaterial = TileMaterials._materialsByName["Default"];
			for (int i = 0; i < TileMaterials.MaterialsByTileId.Length; i++)
			{
				TileMaterials.MaterialsByTileId[i] = tileMaterial;
			}
			foreach (KeyValuePair<string, string> keyValuePair in TileMaterials.DeserializeEmbeddedResource<Dictionary<string, string>>("Terraria.GameContent.Metadata.MaterialData.Tiles.json"))
			{
				string key = keyValuePair.Key;
				string value = keyValuePair.Value;
				TileMaterials.SetForTileId((ushort)TileID.Search.GetId(key), TileMaterials._materialsByName[value]);
			}
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x005D32D4 File Offset: 0x005D14D4
		private static T DeserializeEmbeddedResource<T>(string path)
		{
			T result;
			using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path))
			{
				using (StreamReader streamReader = new StreamReader(manifestResourceStream))
				{
					result = JsonConvert.DeserializeObject<T>(streamReader.ReadToEnd());
				}
			}
			return result;
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x005D3334 File Offset: 0x005D1534
		public static void SetForTileId(ushort tileId, TileMaterial material)
		{
			TileMaterials.MaterialsByTileId[(int)tileId] = material;
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x005D333E File Offset: 0x005D153E
		public static TileMaterial GetByTileId(ushort tileId)
		{
			return TileMaterials.MaterialsByTileId[(int)tileId];
		}

		// Token: 0x0400633D RID: 25405
		private static Dictionary<string, TileMaterial> _materialsByName;

		// Token: 0x0400633E RID: 25406
		private static readonly TileMaterial[] MaterialsByTileId = new TileMaterial[(int)TileID.Count];
	}
}
