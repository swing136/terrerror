using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Terraria.ID;

namespace Terraria.GameContent.Metadata
{
	// Token: 0x020005BD RID: 1469
	public static class TileMaterials
	{
		// Token: 0x0600334C RID: 13132 RVA: 0x005D4F10 File Offset: 0x005D3110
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

		// Token: 0x0600334D RID: 13133 RVA: 0x005D4FD8 File Offset: 0x005D31D8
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

		// Token: 0x0600334E RID: 13134 RVA: 0x005D5038 File Offset: 0x005D3238
		public static void SetForTileId(ushort tileId, TileMaterial material)
		{
			TileMaterials.MaterialsByTileId[(int)tileId] = material;
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x005D5042 File Offset: 0x005D3242
		public static TileMaterial GetByTileId(ushort tileId)
		{
			return TileMaterials.MaterialsByTileId[(int)tileId];
		}

		// Token: 0x040063A4 RID: 25508
		private static Dictionary<string, TileMaterial> _materialsByName;

		// Token: 0x040063A5 RID: 25509
		private static readonly TileMaterial[] MaterialsByTileId = new TileMaterial[(int)TileID.Count];
	}
}
