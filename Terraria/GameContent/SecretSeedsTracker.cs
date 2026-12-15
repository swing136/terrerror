using System;
using System.Collections.Generic;
using System.Linq;

namespace Terraria.GameContent
{
	// Token: 0x02000531 RID: 1329
	public static class SecretSeedsTracker
	{
		// Token: 0x0600302F RID: 12335 RVA: 0x005B9AEC File Offset: 0x005B7CEC
		public static void SetstringsFromConfig(ICollection<string> seedStrings)
		{
			SecretSeedsTracker._seedsForConfig.AddRange(seedStrings);
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x005B9AFC File Offset: 0x005B7CFC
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

		// Token: 0x06003031 RID: 12337 RVA: 0x005B9BF8 File Offset: 0x005B7DF8
		private static bool SeedHasSecret(string seedString, out WorldGen.SecretSeed seed)
		{
			return WorldGen.SecretSeed.CheckInputForSecretSeed(seedString, out seed);
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x005B9C04 File Offset: 0x005B7E04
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

		// Token: 0x06003033 RID: 12339 RVA: 0x005B9C4B File Offset: 0x005B7E4B
		public static List<string> GetStringsToSave()
		{
			return SecretSeedsTracker._seedsForConfig;
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06003034 RID: 12340 RVA: 0x005B9C52 File Offset: 0x005B7E52
		public static List<WorldGen.SecretSeed> SeedsForInterface
		{
			get
			{
				return SecretSeedsTracker._seedsForInterface;
			}
		}

		// Token: 0x04006046 RID: 24646
		private static List<string> _seedsForConfig = new List<string>();

		// Token: 0x04006047 RID: 24647
		private static List<WorldGen.SecretSeed> _seedsForInterface = new List<WorldGen.SecretSeed>();

		// Token: 0x04006048 RID: 24648
		private static bool _processedConfig = false;
	}
}
