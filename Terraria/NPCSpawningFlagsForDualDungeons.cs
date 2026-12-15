using System;
using Terraria.GameContent.Generation.Dungeon;
using Terraria.ID;

namespace Terraria
{
	// Token: 0x02000083 RID: 131
	public struct NPCSpawningFlagsForDualDungeons
	{
		// Token: 0x0600088D RID: 2189 RVA: 0x00292700 File Offset: 0x00290900
		public bool CanScan(int x, int y)
		{
			if (!WorldGen.SolidTile3(x, y))
			{
				return false;
			}
			ushort type = Main.tile[x, y].type;
			return !TileID.Sets.Boulders[(int)type] && type != 48 && type != 137 && type != 232;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00292750 File Offset: 0x00290950
		public bool ScanZonesFor(int x, int y)
		{
			ushort type = Main.tile[x, y].type;
			ushort wall = Framing.GetTileSafely(x, y - 1).wall;
			bool result = false;
			if (type <= 203)
			{
				if (type <= 62)
				{
					if (type <= 32)
					{
						if (type != 1)
						{
							if (type - 23 > 2 && type != 32)
							{
								goto IL_315;
							}
							goto IL_2AF;
						}
					}
					else
					{
						switch (type)
						{
						case 38:
							break;
						case 39:
						case 40:
						case 42:
							goto IL_315;
						case 41:
						case 43:
						case 44:
							goto IL_2ED;
						default:
							if (type == 59)
							{
								goto IL_273;
							}
							if (type - 60 > 2)
							{
								goto IL_315;
							}
							goto IL_265;
						}
					}
					if (wall > 0 && DungeonGenerationStyles.Cavern.WallIsInStyle((int)wall, false, false))
					{
						result = true;
						goto IL_315;
					}
					goto IL_315;
				}
				else if (type <= 120)
				{
					if (type - 70 <= 2)
					{
						goto IL_30C;
					}
					if (type == 74)
					{
						goto IL_265;
					}
					switch (type)
					{
					case 109:
					case 110:
					case 113:
					case 116:
					case 117:
					case 118:
						goto IL_249;
					case 111:
					case 114:
					case 115:
					case 119:
						goto IL_315;
					case 112:
						goto IL_2AF;
					case 120:
						break;
					default:
						goto IL_315;
					}
				}
				else if (type <= 164)
				{
					if (type - 147 <= 1)
					{
						goto IL_257;
					}
					switch (type)
					{
					case 161:
					case 162:
						goto IL_257;
					case 163:
						this.ZoneSnow = (this.ZoneCorrupt = true);
						result = true;
						goto IL_315;
					case 164:
						goto IL_249;
					default:
						goto IL_315;
					}
				}
				else
				{
					if (type == 191)
					{
						result = true;
						goto IL_315;
					}
					switch (type)
					{
					case 195:
					case 199:
					case 201:
					case 203:
						goto IL_2E2;
					case 196:
					case 197:
					case 198:
					case 202:
						goto IL_315;
					case 200:
						this.ZoneSnow = (this.ZoneCrimson = true);
						result = true;
						goto IL_315;
					default:
						goto IL_315;
					}
				}
				IL_273:
				if (wall > 0 && WallID.Sets.DualDungeonsJungleBiomeWalls[(int)wall])
				{
					this.ZoneJungle = true;
					result = true;
					goto IL_315;
				}
				goto IL_315;
			}
			else if (type <= 385)
			{
				if (type <= 234)
				{
					if (type == 206)
					{
						goto IL_257;
					}
					switch (type)
					{
					case 224:
						goto IL_257;
					case 225:
						goto IL_265;
					case 226:
						this.ZoneLihzhardTemple = true;
						result = true;
						goto IL_315;
					default:
						if (type != 234)
						{
							goto IL_315;
						}
						goto IL_2E2;
					}
				}
				else
				{
					if (type == 352)
					{
						goto IL_2E2;
					}
					if (type - 383 <= 1)
					{
						goto IL_265;
					}
					if (type != 385)
					{
						goto IL_315;
					}
				}
			}
			else if (type <= 483)
			{
				switch (type)
				{
				case 398:
				case 400:
					goto IL_2AF;
				case 399:
				case 401:
					goto IL_2E2;
				case 402:
				case 403:
					break;
				default:
					if (type == 474)
					{
						goto IL_2AF;
					}
					if (type - 481 > 2)
					{
						goto IL_315;
					}
					goto IL_2ED;
				}
			}
			else if (type <= 528)
			{
				if (type != 492)
				{
					if (type != 528)
					{
						goto IL_315;
					}
					goto IL_30C;
				}
			}
			else
			{
				if (type == 661)
				{
					goto IL_2AF;
				}
				if (type != 662)
				{
					goto IL_315;
				}
				goto IL_2E2;
			}
			IL_249:
			this.ZoneHallow = true;
			result = true;
			goto IL_315;
			IL_257:
			this.ZoneSnow = true;
			result = true;
			goto IL_315;
			IL_265:
			this.ZoneJungle = true;
			result = true;
			goto IL_315;
			IL_2AF:
			this.ZoneCorrupt = true;
			result = true;
			goto IL_315;
			IL_2E2:
			this.ZoneCrimson = true;
			result = true;
			goto IL_315;
			IL_2ED:
			if ((double)y > Main.rockLayer)
			{
				this.ZoneDungeon = true;
			}
			result = true;
			goto IL_315;
			IL_30C:
			this.ZoneGlowshroom = true;
			result = true;
			IL_315:
			if (type == 123 && wall > 0)
			{
				if (wall > 0 && DungeonGenerationStyles.Cavern.WallIsInStyle((int)wall, false, false))
				{
					result = true;
				}
				else if (WallID.Sets.DualDungeonsJungleBiomeWalls[(int)wall])
				{
					this.ZoneJungle = true;
					result = true;
				}
				else if (wall == DungeonGenerationStyles.Temple.BrickWallType)
				{
					this.ZoneLihzhardTemple = true;
					result = true;
				}
			}
			if (type <= 116)
			{
				if (type <= 53)
				{
					if (type != 22)
					{
						if (type != 53)
						{
							return result;
						}
						goto IL_41F;
					}
				}
				else
				{
					if (type != 112 && type != 116)
					{
						return result;
					}
					goto IL_41F;
				}
			}
			else
			{
				if (type <= 204)
				{
					if (type == 140)
					{
						goto IL_3C9;
					}
					if (type != 204)
					{
						return result;
					}
				}
				else
				{
					if (type == 234)
					{
						goto IL_41F;
					}
					if (type != 347)
					{
						if (type - 396 > 7)
						{
							return result;
						}
						goto IL_41F;
					}
				}
				if (wall == 81 || wall == 218 || wall == 221 || wall == 83 || wall == 77)
				{
					this.ZoneCrimson = true;
					return true;
				}
				return result;
			}
			IL_3C9:
			if (wall == 69 || wall == 217 || wall == 220 || wall == 3 || wall == 233)
			{
				this.ZoneCorrupt = true;
				return true;
			}
			return result;
			IL_41F:
			if (WallID.Sets.Conversion.HardenedSand[(int)wall] || WallID.Sets.Conversion.Sandstone[(int)wall] || wall == 223)
			{
				this.ZoneUndergroundDesert = true;
				result = true;
			}
			return result;
		}

		// Token: 0x04000627 RID: 1575
		public bool ZoneDungeon;

		// Token: 0x04000628 RID: 1576
		public bool ZoneSnow;

		// Token: 0x04000629 RID: 1577
		public bool ZoneGlowshroom;

		// Token: 0x0400062A RID: 1578
		public bool ZoneCorrupt;

		// Token: 0x0400062B RID: 1579
		public bool ZoneCrimson;

		// Token: 0x0400062C RID: 1580
		public bool ZoneJungle;

		// Token: 0x0400062D RID: 1581
		public bool ZoneHallow;

		// Token: 0x0400062E RID: 1582
		public bool ZoneLihzhardTemple;

		// Token: 0x0400062F RID: 1583
		public bool ZoneUndergroundDesert;
	}
}
