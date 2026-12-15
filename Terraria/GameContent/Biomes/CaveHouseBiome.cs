using System;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Terraria.GameContent.Biomes.CaveHouse;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Biomes
{
	// Token: 0x02000A0F RID: 2575
	public class CaveHouseBiome : MicroBiome
	{
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06004CFF RID: 19711 RVA: 0x006C8B54 File Offset: 0x006C6D54
		// (set) Token: 0x06004D00 RID: 19712 RVA: 0x006C8B5C File Offset: 0x006C6D5C
		[JsonProperty]
		public double IceChestChance { get; set; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06004D01 RID: 19713 RVA: 0x006C8B65 File Offset: 0x006C6D65
		// (set) Token: 0x06004D02 RID: 19714 RVA: 0x006C8B6D File Offset: 0x006C6D6D
		[JsonProperty]
		public double JungleChestChance { get; set; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06004D03 RID: 19715 RVA: 0x006C8B76 File Offset: 0x006C6D76
		// (set) Token: 0x06004D04 RID: 19716 RVA: 0x006C8B7E File Offset: 0x006C6D7E
		[JsonProperty]
		public double GoldChestChance { get; set; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06004D05 RID: 19717 RVA: 0x006C8B87 File Offset: 0x006C6D87
		// (set) Token: 0x06004D06 RID: 19718 RVA: 0x006C8B8F File Offset: 0x006C6D8F
		[JsonProperty]
		public double GraniteChestChance { get; set; }

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06004D07 RID: 19719 RVA: 0x006C8B98 File Offset: 0x006C6D98
		// (set) Token: 0x06004D08 RID: 19720 RVA: 0x006C8BA0 File Offset: 0x006C6DA0
		[JsonProperty]
		public double MarbleChestChance { get; set; }

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06004D09 RID: 19721 RVA: 0x006C8BA9 File Offset: 0x006C6DA9
		// (set) Token: 0x06004D0A RID: 19722 RVA: 0x006C8BB1 File Offset: 0x006C6DB1
		[JsonProperty]
		public double MushroomChestChance { get; set; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06004D0B RID: 19723 RVA: 0x006C8BBA File Offset: 0x006C6DBA
		// (set) Token: 0x06004D0C RID: 19724 RVA: 0x006C8BC2 File Offset: 0x006C6DC2
		[JsonProperty]
		public double DesertChestChance { get; set; }

		// Token: 0x06004D0D RID: 19725 RVA: 0x006C8BCC File Offset: 0x006C6DCC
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

		// Token: 0x06004D0E RID: 19726 RVA: 0x006C8C80 File Offset: 0x006C6E80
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

		// Token: 0x04007581 RID: 30081
		private readonly HouseBuilderContext _builderContext = new HouseBuilderContext();
	}
}
