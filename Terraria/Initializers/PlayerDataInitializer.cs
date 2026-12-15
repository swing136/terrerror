using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent;
using Terraria.ID;

namespace Terraria.Initializers
{
	// Token: 0x02000130 RID: 304
	public static class PlayerDataInitializer
	{
		// Token: 0x060019E9 RID: 6633 RVA: 0x0050E8E0 File Offset: 0x0050CAE0
		public static void Load()
		{
			TextureAssets.Players = new Asset<Texture2D>[PlayerVariantID.Count, PlayerTextureID.Count];
			PlayerDataInitializer.LoadStarterMale();
			PlayerDataInitializer.LoadStarterFemale();
			PlayerDataInitializer.LoadStickerMale();
			PlayerDataInitializer.LoadStickerFemale();
			PlayerDataInitializer.LoadGangsterMale();
			PlayerDataInitializer.LoadGangsterFemale();
			PlayerDataInitializer.LoadCoatMale();
			PlayerDataInitializer.LoadDressFemale();
			PlayerDataInitializer.LoadDressMale();
			PlayerDataInitializer.LoadCoatFemale();
			PlayerDataInitializer.LoadDisplayDollMale();
			PlayerDataInitializer.LoadDisplayDollFemale();
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x0050E940 File Offset: 0x0050CB40
		private static void LoadVariant(int ID, int[] pieceIDs)
		{
			for (int i = 0; i < pieceIDs.Length; i++)
			{
				TextureAssets.Players[ID, pieceIDs[i]] = Main.Assets.Request<Texture2D>(string.Concat(new object[]
				{
					"Images/Player_",
					ID,
					"_",
					pieceIDs[i]
				}), 2);
			}
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x0050E9A4 File Offset: 0x0050CBA4
		private static void CopyVariant(int to, int from)
		{
			for (int i = 0; i < PlayerTextureID.Count; i++)
			{
				TextureAssets.Players[to, i] = TextureAssets.Players[from, i];
			}
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x0050E9D9 File Offset: 0x0050CBD9
		private static void LoadStarterMale()
		{
			PlayerDataInitializer.LoadVariant(0, new int[]
			{
				0,
				1,
				2,
				3,
				4,
				5,
				6,
				7,
				8,
				9,
				10,
				11,
				12,
				13,
				15
			});
			TextureAssets.Players[0, 14] = Asset<Texture2D>.Empty;
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x0050EA05 File Offset: 0x0050CC05
		private static void LoadStickerMale()
		{
			PlayerDataInitializer.CopyVariant(1, 0);
			PlayerDataInitializer.LoadVariant(1, new int[]
			{
				4,
				6,
				8,
				11,
				12,
				13
			});
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x0050EA25 File Offset: 0x0050CC25
		private static void LoadGangsterMale()
		{
			PlayerDataInitializer.CopyVariant(2, 0);
			PlayerDataInitializer.LoadVariant(2, new int[]
			{
				4,
				6,
				8,
				11,
				12,
				13
			});
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x0050EA45 File Offset: 0x0050CC45
		private static void LoadCoatMale()
		{
			PlayerDataInitializer.CopyVariant(3, 0);
			PlayerDataInitializer.LoadVariant(3, new int[]
			{
				4,
				6,
				8,
				11,
				12,
				13,
				14
			});
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x0050EA65 File Offset: 0x0050CC65
		private static void LoadDressMale()
		{
			PlayerDataInitializer.CopyVariant(8, 0);
			PlayerDataInitializer.LoadVariant(8, new int[]
			{
				4,
				6,
				8,
				11,
				12,
				13,
				14
			});
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x0050EA85 File Offset: 0x0050CC85
		private static void LoadStarterFemale()
		{
			PlayerDataInitializer.CopyVariant(4, 0);
			PlayerDataInitializer.LoadVariant(4, new int[]
			{
				3,
				4,
				5,
				6,
				7,
				8,
				9,
				10,
				11,
				12,
				13
			});
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x0050EAA6 File Offset: 0x0050CCA6
		private static void LoadStickerFemale()
		{
			PlayerDataInitializer.CopyVariant(5, 4);
			PlayerDataInitializer.LoadVariant(5, new int[]
			{
				4,
				6,
				8,
				11,
				12,
				13
			});
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x0050EAC6 File Offset: 0x0050CCC6
		private static void LoadGangsterFemale()
		{
			PlayerDataInitializer.CopyVariant(6, 4);
			PlayerDataInitializer.LoadVariant(6, new int[]
			{
				4,
				6,
				8,
				11,
				12,
				13
			});
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x0050EAE6 File Offset: 0x0050CCE6
		private static void LoadCoatFemale()
		{
			PlayerDataInitializer.CopyVariant(7, 4);
			PlayerDataInitializer.LoadVariant(7, new int[]
			{
				4,
				6,
				8,
				11,
				12,
				13,
				14
			});
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x0050EB06 File Offset: 0x0050CD06
		private static void LoadDressFemale()
		{
			PlayerDataInitializer.CopyVariant(9, 4);
			PlayerDataInitializer.LoadVariant(9, new int[]
			{
				4,
				6,
				8,
				11,
				12,
				13
			});
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x0050EB28 File Offset: 0x0050CD28
		private static void LoadDisplayDollMale()
		{
			PlayerDataInitializer.CopyVariant(10, 0);
			PlayerDataInitializer.LoadVariant(10, new int[]
			{
				0,
				2,
				3,
				5,
				7,
				9,
				10
			});
			Asset<Texture2D> asset = TextureAssets.Players[10, 2];
			TextureAssets.Players[10, 2] = asset;
			TextureAssets.Players[10, 1] = asset;
			TextureAssets.Players[10, 4] = asset;
			TextureAssets.Players[10, 6] = asset;
			TextureAssets.Players[10, 11] = asset;
			TextureAssets.Players[10, 12] = asset;
			TextureAssets.Players[10, 13] = asset;
			TextureAssets.Players[10, 8] = asset;
			TextureAssets.Players[10, 15] = asset;
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x0050EBE8 File Offset: 0x0050CDE8
		private static void LoadDisplayDollFemale()
		{
			PlayerDataInitializer.CopyVariant(11, 10);
			PlayerDataInitializer.LoadVariant(11, new int[]
			{
				3,
				5,
				7,
				9,
				10
			});
			Asset<Texture2D> asset = TextureAssets.Players[10, 2];
			TextureAssets.Players[11, 2] = asset;
			TextureAssets.Players[11, 1] = asset;
			TextureAssets.Players[11, 4] = asset;
			TextureAssets.Players[11, 6] = asset;
			TextureAssets.Players[11, 11] = asset;
			TextureAssets.Players[11, 12] = asset;
			TextureAssets.Players[11, 13] = asset;
			TextureAssets.Players[11, 8] = asset;
			TextureAssets.Players[11, 15] = asset;
		}
	}
}
