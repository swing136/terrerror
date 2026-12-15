using System;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Terraria.GameContent.Biomes.Desert;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes
{
	// Token: 0x02000966 RID: 2406
	public class DesertBiome : MicroBiome
	{
		// Token: 0x06004A0F RID: 18959 RVA: 0x006A78E8 File Offset: 0x006A5AE8
		public override bool Place(Point origin, StructureMap structures, GenerationProgress progress)
		{
			DesertDescription desertDescription = DesertDescription.CreateFromPlacement(origin);
			if (!desertDescription.IsValid)
			{
				return false;
			}
			DesertBiome.ExportDescriptionToEngine(desertDescription);
			SandMound.Place(desertDescription, progress, 0f, 0.1f);
			desertDescription.UpdateSurfaceMap();
			if (!Main.tenthAnniversaryWorld && GenBase._random.NextDouble() <= this.ChanceOfEntrance && !WorldGen.SecretSeed.extraLiquid.Enabled)
			{
				switch (GenBase._random.Next(4))
				{
				case 0:
					ChambersEntrance.Place(desertDescription, progress, 0.1f, 0.2f);
					break;
				case 1:
					AnthillEntrance.Place(desertDescription, progress, 0.1f, 0.2f);
					break;
				case 2:
					LarvaHoleEntrance.Place(desertDescription, progress, 0.1f, 0.2f);
					break;
				case 3:
					PitEntrance.Place(desertDescription, progress, 0.1f, 0.2f);
					break;
				}
			}
			DesertHive.Place(desertDescription, progress, 0.2f, 0.75f);
			DesertBiome.CleanupArea(desertDescription.Hive, progress, 0.75f, 1f);
			Rectangle area = new Rectangle(desertDescription.CombinedArea.X, 50, desertDescription.CombinedArea.Width, desertDescription.CombinedArea.Bottom - 20);
			structures.AddStructure(area, 10);
			return true;
		}

		// Token: 0x06004A10 RID: 18960 RVA: 0x006A7A1A File Offset: 0x006A5C1A
		private static void ExportDescriptionToEngine(DesertDescription description)
		{
			GenVars.UndergroundDesertLocation = description.CombinedArea;
			GenVars.UndergroundDesertLocation.Inflate(10, 10);
			GenVars.UndergroundDesertHiveLocation = description.Hive;
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x006A7A40 File Offset: 0x006A5C40
		private static void CleanupArea(Rectangle area, GenerationProgress progress, float progressMin, float progressMax)
		{
			int num = 20 - area.Left;
			int num2 = num + area.Right + 20;
			for (int i = -20 + area.Left; i < area.Right + 20; i++)
			{
				progress.Set((double)((float)(i + num) / (float)num2), (double)progressMin, (double)progressMax);
				for (int j = -20 + area.Top; j < area.Bottom + 20; j++)
				{
					if (i > 0 && i < Main.maxTilesX - 1 && j > 0 && j < Main.maxTilesY - 1)
					{
						WorldGen.SquareWallFrame(i, j, true);
						WorldUtils.TileFrame(i, j, true);
					}
				}
			}
		}

		// Token: 0x040072F4 RID: 29428
		[JsonProperty("ChanceOfEntrance")]
		public double ChanceOfEntrance = 0.3333;
	}
}
