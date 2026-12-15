using System;
using Terraria.DataStructures;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009BE RID: 2494
	public class DungeonWindowBasic : DungeonWindow
	{
		// Token: 0x06004B54 RID: 19284 RVA: 0x006ACAAD File Offset: 0x006AACAD
		public DungeonWindowBasic(DungeonFeatureSettings settings) : base(settings)
		{
		}

		// Token: 0x06004B55 RID: 19285 RVA: 0x006ADA78 File Offset: 0x006ABC78
		public override bool GenerateFeature(DungeonData data, int x, int y)
		{
			this.generated = false;
			DungeonGenerationStyleData style = ((DungeonWindowBasicSettings)this.settings).Style;
			if (this.Window(data, x, y, style, true))
			{
				this.generated = true;
				return true;
			}
			return false;
		}

		// Token: 0x06004B56 RID: 19286 RVA: 0x006ADAB4 File Offset: 0x006ABCB4
		public bool Window(DungeonData data, int placeX, int placeY, DungeonGenerationStyleData style, bool generating = false)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			DungeonWindowBasicSettings dungeonWindowBasicSettings = (DungeonWindowBasicSettings)this.settings;
			int width = dungeonWindowBasicSettings.Width;
			int height = dungeonWindowBasicSettings.Height;
			int overrideGlassPaint = dungeonWindowBasicSettings.OverrideGlassPaint;
			ushort wall = dungeonWindowBasicSettings.Closed ? style.WindowClosedGlassWallType : style.WindowGlassWallType;
			ushort windowEdgeWallType = style.WindowEdgeWallType;
			int num = style.GetWindowPlatformStyle(genRand);
			if (dungeonWindowBasicSettings.OverrideGlassType > 0)
			{
				wall = (ushort)dungeonWindowBasicSettings.OverrideGlassType;
			}
			if (dungeonWindowBasicSettings.OverridePlatformStyle > -1)
			{
				num = dungeonWindowBasicSettings.OverridePlatformStyle;
			}
			this.Bounds.SetBounds(placeX, placeY, placeX, placeY);
			for (int i = 0; i < width; i++)
			{
				int num2 = placeX + i - width / 2;
				for (int j = 0; j < height; j++)
				{
					if (this.Window_ValidWindowSpot(i, j, width, height))
					{
						int num3 = placeY + j - height / 2;
						if (i == width / 2 || j == height / 2)
						{
							Main.tile[num2, num3].wall = windowEdgeWallType;
							Main.tile[num2, num3].wallColor(0);
						}
						else
						{
							Main.tile[num2, num3].wall = wall;
							if (overrideGlassPaint > 0)
							{
								Main.tile[num2, num3].wallColor((byte)overrideGlassPaint);
							}
							else
							{
								Main.tile[num2, num3].wallColor(0);
							}
						}
						this.Bounds.UpdateBounds(num2, num3);
						if (!this.Window_ValidWindowSpot(i - 1, j, width, height))
						{
							Main.tile[num2 - 1, num3].wall = windowEdgeWallType;
							Main.tile[num2 - 1, num3].wallColor(0);
							this.Bounds.UpdateBounds(num2 - 1, num3);
						}
						if (!this.Window_ValidWindowSpot(i + 1, j, width, height))
						{
							Main.tile[num2 + 1, num3].wall = windowEdgeWallType;
							Main.tile[num2 + 1, num3].wallColor(0);
							this.Bounds.UpdateBounds(num2 + 1, num3);
						}
						if (!this.Window_ValidWindowSpot(i, j - 1, width, height))
						{
							Main.tile[num2, num3 - 1].wall = windowEdgeWallType;
							Main.tile[num2, num3 - 1].wallColor(0);
							this.Bounds.UpdateBounds(num2, num3 - 1);
						}
						if (!this.Window_ValidWindowSpot(i, j + 1, width, height))
						{
							Main.tile[num2, num3 + 1].wall = windowEdgeWallType;
							Main.tile[num2, num3 + 1].wallColor(0);
							this.Bounds.UpdateBounds(num2, num3 + 1);
							if (num > -1)
							{
								Main.tile[num2, num3 + 1].active(true);
								Main.tile[num2, num3 + 1].type = 19;
								Main.tile[num2, num3 + 1].Clear(TileDataType.Slope);
								Main.tile[num2, num3 + 1].frameY = (short)(num * 18);
								Main.tile[num2, num3 + 1].color(0);
								WorldGen.TileFrame(num2, num3 + 1, false, false);
							}
						}
					}
				}
			}
			this.Bounds.CalculateHitbox();
			return true;
		}

		// Token: 0x06004B57 RID: 19287 RVA: 0x006ADDFC File Offset: 0x006ABFFC
		private bool Window_ValidWindowSpot(int x, int y, int width, int height)
		{
			return x >= 0 && y >= 0 && x < width && y < height && (y != 0 || (x != 0 && x != width - 1));
		}
	}
}
