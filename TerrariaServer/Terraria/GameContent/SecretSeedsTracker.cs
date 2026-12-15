using System;
using System.Collections.Generic;
using System.Linq;

namespace Terraria.GameContent
{
	// Token: 0x0200054F RID: 1359
	public static class SecretSeedsTracker
	{
		// Token: 0x060030DF RID: 12511 RVA: 0x005BB520 File Offset: 0x005B9720
		public static void SetstringsFromConfig(ICollection<string> seedStrings)
		{
			SecretSeedsTracker._seedsForConfig.AddRange(seedStrings);
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x005BB530 File Offset: 0x005B9730
		public static void PrepareInterface()
		{
			if (!SecretSeedsTracker._processedConfig)
			{
				SecretSeedsTracker._processedConfig = true;
				SecretSeedsTracker._seedsForInterface.Clear();
				using (List<string>.Enumerator enumerator = SecretSeedsTracker._seedsForConfig.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						WorldGen.SecretSeed item;
						if (SecretSeedsTracker.SeedHasSecret(enumerator.Current, out item))
						{
							SecretSeedsTracker._seedsForInterface.Add(item);
						}
					}
				}
				SecretSeedsTracker._seedsForInterface = SecretSeedsTracker._seedsForInterface.Distinct<WorldGen.SecretSeed>().ToList<WorldGen.SecretSeed>();
				SecretSeedsTracker._seedsForConfig.Clear();
				SecretSeedsTracker._seedsForConfig.AddRange(from x in SecretSeedsTracker._seedsForInterface
				select x.TextThatWasUsedToUnlock);
			}
			SecretSeedsTracker._seedsForConfig.Sort();
			SecretSeedsTracker._seedsForInterface.Sort((WorldGen.SecretSeed a, WorldGen.SecretSeed b) => a.TextThatWasUsedToUnlock.CompareTo(b.TextThatWasUsedToUnlock));
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x005BB62C File Offset: 0x005B982C
		private static bool SeedHasSecret(string seedString, out WorldGen.SecretSeed seed)
		{
			return WorldGen.SecretSeed.CheckInputForSecretSeed(seedString, out seed);
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x005BB638 File Offset: 0x005B9838
		public static void AddSeedToTrack(string seedString)
		{
			WorldGen.SecretSeed secretSeed;
			if (!SecretSeedsTracker.SeedHasSecret(seedString, out secretSeed))
			{
				return;
			}
			if (SecretSeedsTracker._seedsForInterface.Contains(secretSeed))
			{
				return;
			}
			SecretSeedsTracker._seedsForConfig.Add(secretSeed.TextThatWasUsedToUnlock);
			SecretSeedsTracker._seedsForInterface.Add(secretSeed);
			Main.SaveSettings();
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x005BB67F File Offset: 0x005B987F
		public static List<string> GetStringsToSave()
		{
			return SecretSeedsTracker._seedsForConfig;
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060030E4 RID: 12516 RVA: 0x005BB686 File Offset: 0x005B9886
		public static List<WorldGen.SecretSeed> SeedsForInterface
		{
			get
			{
				return SecretSeedsTracker._seedsForInterface;
			}
		}

		// Token: 0x04006086 RID: 24710
		private static List<string> _seedsForConfig = new List<string>();

		// Token: 0x04006087 RID: 24711
		private static List<WorldGen.SecretSeed> _seedsForInterface = new List<WorldGen.SecretSeed>();

		// Token: 0x04006088 RID: 24712
		private static bool _processedConfig = false;
	}
}
