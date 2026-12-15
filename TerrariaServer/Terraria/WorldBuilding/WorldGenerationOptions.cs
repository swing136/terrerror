using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Terraria.IO;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000100 RID: 256
	public class WorldGenerationOptions
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x004F1796 File Offset: 0x004EF996
		public static IEnumerable<AWorldGenerationOption> Options
		{
			get
			{
				return WorldGenerationOptions._options;
			}
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x004F179D File Offset: 0x004EF99D
		public static T Get<T>() where T : AWorldGenerationOption
		{
			return WorldGenerationOptions.OptionStorage<T>.Instance;
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x004F17A4 File Offset: 0x004EF9A4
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

		// Token: 0x0600180B RID: 6155 RVA: 0x004F17E4 File Offset: 0x004EF9E4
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

		// Token: 0x0600180C RID: 6156 RVA: 0x004F1833 File Offset: 0x004EFA33
		public static void Reset()
		{
			WorldGenerationOptions.Get<WorldSeedOption_Normal>().Enabled = true;
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x004F1840 File Offset: 0x004EFA40
		public static void SelectOption(AWorldGenerationOption option)
		{
			WorldGenerationOptions.Reset();
			if (option != null)
			{
				option.Enabled = true;
			}
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x004F1854 File Offset: 0x004EFA54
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

		// Token: 0x0600180F RID: 6159 RVA: 0x004F1918 File Offset: 0x004EFB18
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

		// Token: 0x0400148A RID: 5258
		private static List<AWorldGenerationOption> _options = new List<AWorldGenerationOption>();

		// Token: 0x0400148B RID: 5259
		private const string _powerPermissionsLineHeader = "seed_";

		// Token: 0x02000101 RID: 257
		private class OptionStorage<T> where T : AWorldGenerationOption
		{
			// Token: 0x0400148C RID: 5260
			public static T Instance;
		}
	}
}
