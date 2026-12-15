using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Terraria.IO;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000162 RID: 354
	public class WorldGenerationOptions
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x005260F2 File Offset: 0x005242F2
		public static IEnumerable<AWorldGenerationOption> Options
		{
			get
			{
				return WorldGenerationOptions._options;
			}
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x005260F9 File Offset: 0x005242F9
		public static T Get<T>() where T : AWorldGenerationOption
		{
			return WorldGenerationOptions.OptionStorage<T>.Instance;
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x00526100 File Offset: 0x00524300
		static WorldGenerationOptions()
		{
			WorldGenerationOptions.Register<WorldSeedOption_Normal>();
			WorldGenerationOptions.Register<WorldSeedOption_NotTheBees>();
			WorldGenerationOptions.Register<WorldSeedOption_Drunk>();
			WorldGenerationOptions.Register<WorldSeedOption_Anniversary>();
			WorldGenerationOptions.Register<WorldSeedOption_DontStarve>();
			WorldGenerationOptions.Register<WorldSeedOption_ForTheWorthy>();
			WorldGenerationOptions.Register<WorldSeedOption_NoTraps>();
			WorldGenerationOptions.Register<WorldSeedOption_Remix>();
			WorldGenerationOptions.Register<WorldSeedOption_Everything>();
			WorldGenerationOptions.Register<WorldSeedOption_Skyblock>();
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00526140 File Offset: 0x00524340
		public static void Register<T>() where T : AWorldGenerationOption, new()
		{
			if (WorldGenerationOptions.OptionStorage<T>.Instance != null)
			{
				throw new ArgumentException(typeof(T) + " has already been registered");
			}
			T t = Activator.CreateInstance<T>();
			WorldGenerationOptions.OptionStorage<T>.Instance = t;
			WorldGenerationOptions._options.Add(t);
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0052618F File Offset: 0x0052438F
		public static void Reset()
		{
			WorldGenerationOptions.Get<WorldSeedOption_Normal>().Enabled = true;
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x0052619C File Offset: 0x0052439C
		public static void SelectOption(AWorldGenerationOption option)
		{
			WorldGenerationOptions.Reset();
			if (option != null)
			{
				option.Enabled = true;
			}
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x005261B0 File Offset: 0x005243B0
		public static AWorldGenerationOption GetOptionFromSeedText(string processedSeed)
		{
			int num = WorldFileData.TranslateSeed(processedSeed);
			string a = Regex.Replace(processedSeed.ToLower(), "[^a-z0-9]+", "");
			foreach (AWorldGenerationOption aworldGenerationOption in WorldGenerationOptions.Options)
			{
				foreach (int num2 in aworldGenerationOption.SpecialSeedValues)
				{
					if (num == num2)
					{
						return aworldGenerationOption;
					}
				}
				foreach (string b in aworldGenerationOption.SpecialSeedNames)
				{
					if (a == b)
					{
						return aworldGenerationOption;
					}
				}
			}
			return null;
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x00526274 File Offset: 0x00524474
		public static void TryEnablingFlagFrom(string line)
		{
			int length = "seed_".Length;
			if (line.Length < length)
			{
				return;
			}
			if (!line.ToLower().StartsWith("seed_"))
			{
				return;
			}
			string[] array = line.Substring(length).Split(new char[]
			{
				'='
			});
			if (array.Length != 2)
			{
				return;
			}
			int value;
			if (!int.TryParse(array[1].Trim(), out value))
			{
				return;
			}
			bool autoGenEnabled = Utils.Clamp<int>(value, 0, 1) == 1;
			string namePiece = array[0].Trim().ToLower();
			AWorldGenerationOption aworldGenerationOption = WorldGenerationOptions._options.FirstOrDefault((AWorldGenerationOption x) => x.ServerConfigName != null && x.ServerConfigName == namePiece);
			if (aworldGenerationOption == null)
			{
				return;
			}
			aworldGenerationOption.AutoGenEnabled = autoGenEnabled;
		}

		// Token: 0x0400176F RID: 5999
		private static List<AWorldGenerationOption> _options = new List<AWorldGenerationOption>();

		// Token: 0x04001770 RID: 6000
		private const string _powerPermissionsLineHeader = "seed_";

		// Token: 0x02000163 RID: 355
		private class OptionStorage<T> where T : AWorldGenerationOption
		{
			// Token: 0x04001771 RID: 6001
			public static T Instance;
		}
	}
}
