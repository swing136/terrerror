using System;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Terraria.GameContent.Biomes.CaveHouse;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes
{
	// Token: 0x02000964 RID: 2404
	public class CaveHouseBiome : MicroBiome
	{
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060049FB RID: 18939 RVA: 0x006A740C File Offset: 0x006A560C
		// (set) Token: 0x060049FC RID: 18940 RVA: 0x006A7414 File Offset: 0x006A5614
		[JsonProperty]
		public double IceChestChance { get; set; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060049FD RID: 18941 RVA: 0x006A741D File Offset: 0x006A561D
		// (set) Token: 0x060049FE RID: 18942 RVA: 0x006A7425 File Offset: 0x006A5625
		[JsonProperty]
		public double JungleChestChance { get; set; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060049FF RID: 18943 RVA: 0x006A742E File Offset: 0x006A562E
		// (set) Token: 0x06004A00 RID: 18944 RVA: 0x006A7436 File Offset: 0x006A5636
		[JsonProperty]
		public double GoldChestChance { get; set; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06004A01 RID: 18945 RVA: 0x006A743F File Offset: 0x006A563F
		// (set) Token: 0x06004A02 RID: 18946 RVA: 0x006A7447 File Offset: 0x006A5647
		[JsonProperty]
		public double GraniteChestChance { get; set; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06004A03 RID: 18947 RVA: 0x006A7450 File Offset: 0x006A5650
		// (set) Token: 0x06004A04 RID: 18948 RVA: 0x006A7458 File Offset: 0x006A5658
		[JsonProperty]
		public double MarbleChestChance { get; set; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06004A05 RID: 18949 RVA: 0x006A7461 File Offset: 0x006A5661
		// (set) Token: 0x06004A06 RID: 18950 RVA: 0x006A7469 File Offset: 0x006A5669
		[JsonProperty]
		public double MushroomChestChance { get; set; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06004A07 RID: 18951 RVA: 0x006A7472 File Offset: 0x006A5672
		// (set) Token: 0x06004A08 RID: 18952 RVA: 0x006A747A File Offset: 0x006A567A
		[JsonProperty]
		public double DesertChestChance { get; set; }

		// Token: 0x06004A09 RID: 18953 RVA: 0x006A7484 File Offset: 0x006A5684
		public override bool Place(Point origin, StructureMap structures, GenerationProgress progress)
		{
			if (!WorldGen.InWorld(origin.X, origin.Y, 30))
			{
				return false;
			}
			int num = 25;
			for (int i = origin.X - num; i <= origin.X + num; i++)
			{
				for (int j = origin.Y - num; j <= origin.Y + num; j++)
				{
					if (Main.tile[i, j].wire())
					{
						return false;
					}
					if (TileID.Sets.BasicChest[(int)Main.tile[i, j].type])
					{
						return false;
					}
				}
			}
			HouseBuilder houseBuilder = HouseUtils.CreateBuilder(origin, structures);
			if (!houseBuilder.IsValid)
			{
				return false;
			}
			this.ApplyConfigurationToBuilder(houseBuilder);
			houseBuilder.Place(this._builderContext, structures);
			return true;
		}

		// Token: 0x06004A0A RID: 18954 RVA: 0x006A7538 File Offset: 0x006A5738
		private void ApplyConfigurationToBuilder(HouseBuilder builder)
		{
			switch (builder.Type)
			{
			case HouseType.Wood:
				builder.ChestChance = this.GoldChestChance;
				return;
			case HouseType.Ice:
				builder.ChestChance = this.IceChestChance;
				return;
			case HouseType.Desert:
				builder.ChestChance = this.DesertChestChance;
				return;
			case HouseType.Jungle:
				builder.ChestChance = this.JungleChestChance;
				return;
			case HouseType.Mushroom:
				builder.ChestChance = this.MushroomChestChance;
				return;
			case HouseType.Granite:
				builder.ChestChance = this.GraniteChestChance;
				return;
			case HouseType.Marble:
				builder.ChestChance = this.MarbleChestChance;
				return;
			default:
				return;
			}
		}

		// Token: 0x040072F2 RID: 29426
		private readonly HouseBuilderContext _builderContext = new HouseBuilderContext();
	}
}
