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
	// Token: 0x02000348 RID: 840
	public class WorldFileData : FileData
	{
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600264B RID: 9803 RVA: 0x0053ECFE File Offset: 0x0053CEFE
		public string SeedText
		{
			get
			{
				return this._seedText;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600264C RID: 9804 RVA: 0x0053ED06 File Offset: 0x0053CF06
		public int Seed
		{
			get
			{
				return this._seed;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x0600264D RID: 9805 RVA: 0x0053ED0E File Offset: 0x0053CF0E
		public bool IsValid
		{
			get
			{
				return this.LoadStatus == StatusID.Ok;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x0053ED1D File Offset: 0x0053CF1D
		public string WorldSizeName
		{
			get
			{
				return this._worldSizeName.Value;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x0600264F RID: 9807 RVA: 0x0053ED2A File Offset: 0x0053CF2A
		// (set) Token: 0x06002650 RID: 9808 RVA: 0x0053ED35 File Offset: 0x0053CF35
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

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x0053ED41 File Offset: 0x0053CF41
		public bool HasValidSeed
		{
			get
			{
				return this.WorldGeneratorVersion > 0UL;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x0053ED4D File Offset: 0x0053CF4D
		public bool UseGuidAsMapName
		{
			get
			{
				return this.WorldGeneratorVersion >= 777389080577UL;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x0053ED63 File Offset: 0x0053CF63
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

		// Token: 0x06002654 RID: 9812 RVA: 0x0053ED8C File Offset: 0x0053CF8C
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

		// Token: 0x06002655 RID: 9813 RVA: 0x0053EDC4 File Offset: 0x0053CFC4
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

		// Token: 0x06002656 RID: 9814 RVA: 0x0053EEAC File Offset: 0x0053D0AC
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

		// Token: 0x06002657 RID: 9815 RVA: 0x0053EF34 File Offset: 0x0053D134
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

		// Token: 0x06002658 RID: 9816 RVA: 0x0053EF74 File Offset: 0x0053D174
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

		// Token: 0x06002659 RID: 9817 RVA: 0x0053F090 File Offset: 0x0053D290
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

		// Token: 0x0600265A RID: 9818 RVA: 0x0053F0D0 File Offset: 0x0053D2D0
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

		// Token: 0x0600265B RID: 9819 RVA: 0x0053F117 File Offset: 0x0053D317
		public WorldFileData() : base("World")
		{
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x0053F141 File Offset: 0x0053D341
		public WorldFileData(string path, bool cloudSave) : base("World", path, cloudSave)
		{
		}

		// Token: 0x0600265D RID: 9821 RVA: 0x0053F16D File Offset: 0x0053D36D
		public override void SetAsActive()
		{
			if (this.LoadException != null)
			{
				throw this.LoadException;
			}
			Main.ActiveWorldFileData = this;
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x0053F184 File Offset: 0x0053D384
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

		// Token: 0x0600265F RID: 9823 RVA: 0x0053F1FC File Offset: 0x0053D3FC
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

		// Token: 0x06002660 RID: 9824 RVA: 0x0053F28B File Offset: 0x0053D48B
		public void SetSeedToEmpty()
		{
			this.SetSeed("");
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x0053F298 File Offset: 0x0053D498
		public void SetSeed(string seedText)
		{
			this._seedText = seedText;
			this._seed = WorldFileData.TranslateSeed(seedText);
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x0053F2B0 File Offset: 0x0053D4B0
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

		// Token: 0x06002663 RID: 9827 RVA: 0x0053F2E4 File Offset: 0x0053D4E4
		public void SetSeedToRandom()
		{
			this.SetSeed(new UnifiedRandom().Next().ToString());
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x0053F309 File Offset: 0x0053D509
		public void SetSeedToRandomWithCurrentEvents()
		{
			this.SetSeedToRandom();
			if (Main.isHalloweenDateNow())
			{
				WorldGen.SecretSeed.Enable(WorldGen.SecretSeed.halloweenGen, false);
				this.SetSeed("pumpkinseason|" + this.SeedText);
			}
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x0053F33C File Offset: 0x0053D53C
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

		// Token: 0x06002666 RID: 9830 RVA: 0x0053F394 File Offset: 0x0053D594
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

		// Token: 0x06002667 RID: 9831 RVA: 0x0053F3E9 File Offset: 0x0053D5E9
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

		// Token: 0x06002668 RID: 9832 RVA: 0x0053F41C File Offset: 0x0053D61C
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

		// Token: 0x06002669 RID: 9833 RVA: 0x0053F46E File Offset: 0x0053D66E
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

		// Token: 0x04001E93 RID: 7827
		private const ulong GUID_IN_WORLD_FILE_VERSION = 777389080577UL;

		// Token: 0x04001E94 RID: 7828
		public static readonly int MAX_USER_SEED_TEXT_LENGTH = 40;

		// Token: 0x04001E95 RID: 7829
		public DateTime CreationTime;

		// Token: 0x04001E96 RID: 7830
		public DateTime LastPlayed;

		// Token: 0x04001E97 RID: 7831
		public int WorldSizeX;

		// Token: 0x04001E98 RID: 7832
		public int WorldSizeY;

		// Token: 0x04001E99 RID: 7833
		public ulong WorldGeneratorVersion;

		// Token: 0x04001E9A RID: 7834
		private string _seedText = "";

		// Token: 0x04001E9B RID: 7835
		private int _seed;

		// Token: 0x04001E9C RID: 7836
		public int LoadStatus = StatusID.Ok;

		// Token: 0x04001E9D RID: 7837
		public Exception LoadException;

		// Token: 0x04001E9E RID: 7838
		public Guid UniqueId;

		// Token: 0x04001E9F RID: 7839
		public int WorldId;

		// Token: 0x04001EA0 RID: 7840
		public LocalizedText _worldSizeName;

		// Token: 0x04001EA1 RID: 7841
		public int GameMode;

		// Token: 0x04001EA2 RID: 7842
		public bool DrunkWorld;

		// Token: 0x04001EA3 RID: 7843
		public bool NotTheBees;

		// Token: 0x04001EA4 RID: 7844
		public bool ForTheWorthy;

		// Token: 0x04001EA5 RID: 7845
		public bool Anniversary;

		// Token: 0x04001EA6 RID: 7846
		public bool DontStarve;

		// Token: 0x04001EA7 RID: 7847
		public bool RemixWorld;

		// Token: 0x04001EA8 RID: 7848
		public bool NoTrapsWorld;

		// Token: 0x04001EA9 RID: 7849
		public bool ZenithWorld;

		// Token: 0x04001EAA RID: 7850
		public bool SkyblockWorld;

		// Token: 0x04001EAB RID: 7851
		public bool HasCorruption = true;

		// Token: 0x04001EAC RID: 7852
		public bool IsHardMode;

		// Token: 0x04001EAD RID: 7853
		public bool DefeatedMoonlord;

		// Token: 0x04001EAE RID: 7854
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
