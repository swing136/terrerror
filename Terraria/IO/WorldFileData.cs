using System;
using System.Collections.Generic;
using System.IO;
using ReLogic.Utilities;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.IO
{
	// Token: 0x0200011A RID: 282
	public class WorldFileData : FileData
	{
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06001936 RID: 6454 RVA: 0x004FFBB9 File Offset: 0x004FDDB9
		public string SeedText
		{
			get
			{
				return this._seedText;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06001937 RID: 6455 RVA: 0x004FFBC1 File Offset: 0x004FDDC1
		public int Seed
		{
			get
			{
				return this._seed;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x004FFBC9 File Offset: 0x004FDDC9
		public bool IsValid
		{
			get
			{
				return this.LoadStatus == StatusID.Ok;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x004FFBD8 File Offset: 0x004FDDD8
		public string WorldSizeName
		{
			get
			{
				return this._worldSizeName.Value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x004FFBE5 File Offset: 0x004FDDE5
		// (set) Token: 0x0600193B RID: 6459 RVA: 0x004FFBF0 File Offset: 0x004FDDF0
		public bool HasCrimson
		{
			get
			{
				return !this.HasCorruption;
			}
			set
			{
				this.HasCorruption = !value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x004FFBFC File Offset: 0x004FDDFC
		public bool HasValidSeed
		{
			get
			{
				return this.WorldGeneratorVersion > 0UL;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x004FFC08 File Offset: 0x004FDE08
		public bool UseGuidAsMapName
		{
			get
			{
				return this.WorldGeneratorVersion >= 777389080577UL;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x004FFC1E File Offset: 0x004FDE1E
		public string MapFileName
		{
			get
			{
				if (!this.UseGuidAsMapName)
				{
					return this.WorldId.ToString();
				}
				return this.UniqueId.ToString();
			}
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x004FFC48 File Offset: 0x004FDE48
		public string GetWorldName(bool allowCropping = false)
		{
			string text = this.Name;
			if (text == null)
			{
				return text;
			}
			if (allowCropping)
			{
				int num = 494;
				text = FontAssets.MouseText.Value.CreateCroppedText(text, (float)num);
			}
			return text;
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x004FFC80 File Offset: 0x004FDE80
		public string GetFullSeedText(bool allowCropping = false)
		{
			int num = 0;
			if (this.WorldSizeX == 4200 && this.WorldSizeY == 1200)
			{
				num = 1;
			}
			if (this.WorldSizeX == 6400 && this.WorldSizeY == 1800)
			{
				num = 2;
			}
			if (this.WorldSizeX == 8400 && this.WorldSizeY == 2400)
			{
				num = 3;
			}
			int num2 = 0;
			if (this.HasCorruption)
			{
				num2 = 1;
			}
			if (this.HasCrimson)
			{
				num2 = 2;
			}
			int num3 = this.GameMode + 1;
			string text = this._seedText;
			if (allowCropping)
			{
				int num4 = 340;
				text = FontAssets.MouseText.Value.CreateCroppedText(text, (float)num4);
			}
			int serializedSeedsSum = this.GetSerializedSeedsSum();
			return string.Format("{0}.{1}.{2}.{3}.{4}", new object[]
			{
				num,
				num3,
				num2,
				serializedSeedsSum,
				text
			});
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x004FFD68 File Offset: 0x004FDF68
		public int GetSerializedSeedsSum()
		{
			int num = 0;
			if (this.DrunkWorld)
			{
				num++;
			}
			if (this.NotTheBees)
			{
				num += 2;
			}
			if (this.ForTheWorthy)
			{
				num += 4;
			}
			if (this.Anniversary)
			{
				num += 8;
			}
			if (this.DontStarve)
			{
				num += 16;
			}
			if (this.RemixWorld)
			{
				num += 32;
			}
			if (this.NoTrapsWorld)
			{
				num += 64;
			}
			if (this.ZenithWorld)
			{
				num += 128;
			}
			if (this.SkyblockWorld)
			{
				num += 256;
			}
			return num;
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x004FFDF0 File Offset: 0x004FDFF0
		private static void EnableSeedOptions(int serializedSeedSum)
		{
			for (int i = 0; i < WorldFileData.seedOptionsInOrder.Count; i++)
			{
				if ((serializedSeedSum >> i & 1) == 1)
				{
					WorldFileData.seedOptionsInOrder[i].Enabled = true;
				}
			}
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x004FFE30 File Offset: 0x004FE030
		public static bool TryApplyingCopiedSeed(string input, bool playSound, out string processedSeed, out string seedTextIncludingSecrets, out List<string> secretSeedTexts)
		{
			processedSeed = input;
			seedTextIncludingSecrets = input;
			secretSeedTexts = null;
			if (string.IsNullOrWhiteSpace(input))
			{
				return false;
			}
			int num;
			int num2;
			int num3;
			if (!WorldFileData.TryParseSeedOptionValue(ref processedSeed, out num) || !WorldFileData.TryParseSeedOptionValue(ref processedSeed, out num2) || !WorldFileData.TryParseSeedOptionValue(ref processedSeed, out num3))
			{
				return false;
			}
			if (num <= 0 || num > 3)
			{
				return false;
			}
			if (num2 <= 0 || num2 > 4)
			{
				return false;
			}
			if (num3 <= 0 || num3 > 2)
			{
				return false;
			}
			int serializedSeedSum;
			if (!WorldFileData.TryParseSeedOptionValue(ref processedSeed, out serializedSeedSum))
			{
				serializedSeedSum = 0;
			}
			seedTextIncludingSecrets = processedSeed;
			secretSeedTexts = new List<string>();
			List<WorldGen.SecretSeed> list = new List<WorldGen.SecretSeed>();
			string item;
			WorldGen.SecretSeed item2;
			while (WorldFileData.TryParseSecretSeed(ref processedSeed, out item, out item2))
			{
				secretSeedTexts.Add(item);
				list.Add(item2);
			}
			if (processedSeed.Length > WorldFileData.MAX_USER_SEED_TEXT_LENGTH)
			{
				return false;
			}
			WorldGen.SetWorldSize(num - 1);
			Main.GameMode = num2 - 1;
			WorldGen.WorldGenParam_Evil = num3 - 1;
			WorldGenerationOptions.Reset();
			WorldFileData.EnableSeedOptions(serializedSeedSum);
			WorldGen.SecretSeed.ClearAllSeeds();
			foreach (WorldGen.SecretSeed seed in list)
			{
				WorldGen.SecretSeed.Enable(seed, playSound);
				playSound = false;
			}
			return true;
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x004FFF4C File Offset: 0x004FE14C
		private static bool TryParseSeedOptionValue(ref string processedSeed, out int value)
		{
			int num = processedSeed.IndexOf('.');
			if (num < 0)
			{
				value = 0;
				return false;
			}
			if (!int.TryParse(processedSeed.Substring(0, num), out value))
			{
				return false;
			}
			processedSeed = processedSeed.Substring(num + 1);
			return true;
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x004FFF8C File Offset: 0x004FE18C
		private static bool TryParseSecretSeed(ref string processedSeed, out string secretSeedText, out WorldGen.SecretSeed secretSeed)
		{
			int num = processedSeed.IndexOf('|');
			if (num < 0)
			{
				secretSeedText = null;
				secretSeed = null;
				return false;
			}
			secretSeedText = processedSeed.Substring(0, num);
			if (!WorldGen.SecretSeed.CheckInputForSecretSeed(secretSeedText, out secretSeed))
			{
				return false;
			}
			processedSeed = processedSeed.Substring(num + 1);
			return true;
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x004FFFD3 File Offset: 0x004FE1D3
		public WorldFileData() : base("World")
		{
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x004FFFFD File Offset: 0x004FE1FD
		public WorldFileData(string path, bool cloudSave) : base("World", path, cloudSave)
		{
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x00500029 File Offset: 0x004FE229
		public override void SetAsActive()
		{
			if (this.LoadException != null)
			{
				throw this.LoadException;
			}
			Main.ActiveWorldFileData = this;
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x00500040 File Offset: 0x004FE240
		public void SetWorldSize(int x, int y)
		{
			this.WorldSizeX = x;
			this.WorldSizeY = y;
			if (x == 4200)
			{
				this._worldSizeName = Language.GetText("UI.WorldSizeSmall");
				return;
			}
			if (x == 6400)
			{
				this._worldSizeName = Language.GetText("UI.WorldSizeMedium");
				return;
			}
			if (x != 8400)
			{
				this._worldSizeName = Language.GetText("UI.WorldSizeUnknown");
				return;
			}
			this._worldSizeName = Language.GetText("UI.WorldSizeLarge");
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x005000B8 File Offset: 0x004FE2B8
		public static WorldFileData FromInvalidWorld(string path, bool cloudSave, int statusCode, Exception exception)
		{
			WorldFileData worldFileData = new WorldFileData(path, cloudSave);
			worldFileData.GameMode = 0;
			worldFileData.SetSeedToEmpty();
			worldFileData.WorldGeneratorVersion = 0UL;
			worldFileData.Metadata = FileMetadata.FromCurrentSettings(FileType.World);
			worldFileData.SetWorldSize(1, 1);
			worldFileData.HasCorruption = true;
			worldFileData.IsHardMode = false;
			worldFileData.LoadStatus = statusCode;
			worldFileData.LoadException = exception;
			worldFileData.Name = FileUtilities.GetFileName(path, false);
			worldFileData.UniqueId = Guid.Empty;
			if (!cloudSave)
			{
				worldFileData.CreationTime = File.GetCreationTime(path);
			}
			else
			{
				worldFileData.CreationTime = DateTime.Now;
			}
			return worldFileData;
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00500147 File Offset: 0x004FE347
		public void SetSeedToEmpty()
		{
			this.SetSeed("");
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x00500154 File Offset: 0x004FE354
		public void SetSeed(string seedText)
		{
			this._seedText = seedText;
			this._seed = WorldFileData.TranslateSeed(seedText);
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x0050016C File Offset: 0x004FE36C
		public static int TranslateSeed(string seedText)
		{
			int num;
			if (!int.TryParse(seedText, out num))
			{
				return Crc32.Calculate(seedText);
			}
			if (num != -2147483648)
			{
				return Math.Abs(num);
			}
			return int.MaxValue;
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x005001A0 File Offset: 0x004FE3A0
		public void SetSeedToRandom()
		{
			this.SetSeed(new UnifiedRandom().Next().ToString());
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x005001C5 File Offset: 0x004FE3C5
		public void SetSeedToRandomWithCurrentEvents()
		{
			this.SetSeedToRandom();
			if (Main.isHalloweenDateNow())
			{
				WorldGen.SecretSeed.Enable(WorldGen.SecretSeed.halloweenGen, false);
				this.SetSeed("pumpkinseason|" + this.SeedText);
			}
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x005001F8 File Offset: 0x004FE3F8
		public override void MoveToCloud()
		{
			if (base.IsCloudSave)
			{
				return;
			}
			string worldPathFromName = Main.GetWorldPathFromName(this.Name, true);
			if (FileUtilities.MoveToCloud(base.Path, worldPathFromName))
			{
				Main.LocalFavoriteData.ClearEntry(this);
				this._isCloudSave = true;
				this._path = worldPathFromName;
				Main.CloudFavoritesData.SaveFavorite(this);
			}
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x00500250 File Offset: 0x004FE450
		public override void MoveToLocal()
		{
			if (!base.IsCloudSave)
			{
				return;
			}
			string worldPathFromName = Main.GetWorldPathFromName(this.Name, false);
			if (FileUtilities.MoveToLocal(base.Path, worldPathFromName))
			{
				Main.CloudFavoritesData.ClearEntry(this);
				this._isCloudSave = false;
				this._path = worldPathFromName;
				Main.LocalFavoriteData.SaveFavorite(this);
			}
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x005002A5 File Offset: 0x004FE4A5
		public void Rename(string newDisplayName)
		{
			if (newDisplayName == null)
			{
				return;
			}
			WorldGen.RenameWorld(this, newDisplayName, this.GetRenameCallback(delegate
			{
				Main.menuMode = 6;
			}));
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x005002D8 File Offset: 0x004FE4D8
		public void CopyToLocal(string newDisplayName, Action onCompleted)
		{
			if (base.IsCloudSave)
			{
				return;
			}
			string worldPathFromName = Main.GetWorldPathFromName(Guid.NewGuid().ToString(), false);
			FileUtilities.Copy(base.Path, worldPathFromName, false);
			this._path = worldPathFromName;
			WorldGen.RenameWorld(this, newDisplayName, this.GetRenameCallback(onCompleted));
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x0050032A File Offset: 0x004FE52A
		private Action<string> GetRenameCallback(Action returnToMenu)
		{
			Action <>9__1;
			return delegate(string newWorldName)
			{
				this.Name = newWorldName;
				Action action;
				if ((action = <>9__1) == null)
				{
					action = (<>9__1 = delegate()
					{
						SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
						returnToMenu();
					});
				}
				Main.QueueMainThreadAction(action);
			};
		}

		// Token: 0x04001531 RID: 5425
		private const ulong GUID_IN_WORLD_FILE_VERSION = 777389080577UL;

		// Token: 0x04001532 RID: 5426
		public static readonly int MAX_USER_SEED_TEXT_LENGTH = 40;

		// Token: 0x04001533 RID: 5427
		public DateTime CreationTime;

		// Token: 0x04001534 RID: 5428
		public DateTime LastPlayed;

		// Token: 0x04001535 RID: 5429
		public int WorldSizeX;

		// Token: 0x04001536 RID: 5430
		public int WorldSizeY;

		// Token: 0x04001537 RID: 5431
		public ulong WorldGeneratorVersion;

		// Token: 0x04001538 RID: 5432
		private string _seedText = "";

		// Token: 0x04001539 RID: 5433
		private int _seed;

		// Token: 0x0400153A RID: 5434
		public int LoadStatus = StatusID.Ok;

		// Token: 0x0400153B RID: 5435
		public Exception LoadException;

		// Token: 0x0400153C RID: 5436
		public Guid UniqueId;

		// Token: 0x0400153D RID: 5437
		public int WorldId;

		// Token: 0x0400153E RID: 5438
		public LocalizedText _worldSizeName;

		// Token: 0x0400153F RID: 5439
		public int GameMode;

		// Token: 0x04001540 RID: 5440
		public bool DrunkWorld;

		// Token: 0x04001541 RID: 5441
		public bool NotTheBees;

		// Token: 0x04001542 RID: 5442
		public bool ForTheWorthy;

		// Token: 0x04001543 RID: 5443
		public bool Anniversary;

		// Token: 0x04001544 RID: 5444
		public bool DontStarve;

		// Token: 0x04001545 RID: 5445
		public bool RemixWorld;

		// Token: 0x04001546 RID: 5446
		public bool NoTrapsWorld;

		// Token: 0x04001547 RID: 5447
		public bool ZenithWorld;

		// Token: 0x04001548 RID: 5448
		public bool SkyblockWorld;

		// Token: 0x04001549 RID: 5449
		public bool HasCorruption = true;

		// Token: 0x0400154A RID: 5450
		public bool IsHardMode;

		// Token: 0x0400154B RID: 5451
		public bool DefeatedMoonlord;

		// Token: 0x0400154C RID: 5452
		private static List<AWorldGenerationOption> seedOptionsInOrder = new List<AWorldGenerationOption>
		{
			WorldGenerationOptions.Get<WorldSeedOption_Drunk>(),
			WorldGenerationOptions.Get<WorldSeedOption_NotTheBees>(),
			WorldGenerationOptions.Get<WorldSeedOption_ForTheWorthy>(),
			WorldGenerationOptions.Get<WorldSeedOption_Anniversary>(),
			WorldGenerationOptions.Get<WorldSeedOption_DontStarve>(),
			WorldGenerationOptions.Get<WorldSeedOption_Remix>(),
			WorldGenerationOptions.Get<WorldSeedOption_NoTraps>(),
			WorldGenerationOptions.Get<WorldSeedOption_Everything>(),
			WorldGenerationOptions.Get<WorldSeedOption_Skyblock>()
		};
	}
}
