using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Microsoft.Xna.Framework.Content.Pipeline.Tasks
{
	// Token: 0x020000A0 RID: 160
	internal class XapParser
	{
		// Token: 0x0600034D RID: 845 RVA: 0x00014BC4 File Offset: 0x00013FC4
		public XapParser()
		{
			this.sectionMap.Add("Global Settings", XapParser.Section.GlobalSettings);
			this.sectionMap.Add("Sound Bank", XapParser.Section.SoundBank);
			this.sectionMap.Add("Wave Bank", XapParser.Section.WaveBank);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00014C28 File Offset: 0x00014028
		public void Parse(string filename, string outputDirectory)
		{
			this.outputDir = outputDirectory;
			this.signature = null;
			this.version = null;
			this.winTargetFiles = new List<XapParser.TargetFile>();
			this.xboxTargetFiles = new List<XapParser.TargetFile>();
			this.waveBanks = new List<XapParser.WaveBankInfo>();
			this.waveFiles = new List<string>();
			this.intermediate = new XapIntermediate();
			this.projectDir = Path.GetDirectoryName(Path.GetFullPath(filename));
			this.section = XapParser.Section.Root;
			using (StreamReader streamReader = new StreamReader(filename))
			{
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					Match match = this.re.Match(text);
					if (match.Success)
					{
						this.ParseLine(match);
					}
					if (this.section == XapParser.Section.WaveBank)
					{
						XapParser.WaveBankInfo waveBankInfo = this.waveBanks[this.waveBanks.Count - 1];
						waveBankInfo.sectionBody = waveBankInfo.sectionBody + text + "\n";
					}
				}
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00014D28 File Offset: 0x00014128
		private void ParseLine(Match mc)
		{
			Group group = mc.Groups["Section"];
			if (group.Success)
			{
				if (this.section == XapParser.Section.WaveBank)
				{
					XapParser.WaveBankInfo waveBankInfo = this.waveBanks[this.waveBanks.Count - 1];
					this.intermediate.AddWaveBankSection(waveBankInfo.name, waveBankInfo.sectionBody);
				}
				this.section = this.sectionMap[group.Value];
				if (this.section == XapParser.Section.WaveBank)
				{
					this.waveBanks.Add(new XapParser.WaveBankInfo());
					return;
				}
			}
			else
			{
				string value = mc.Groups["Name"].Value;
				string text = mc.Groups["Value"].Value.Trim();
				switch (this.section)
				{
				case XapParser.Section.Root:
					if (string.Compare(value, "Signature", true, CultureInfo.InvariantCulture) == 0)
					{
						this.signature = text;
						return;
					}
					if (string.Compare(value, "Content Version", true, CultureInfo.InvariantCulture) == 0)
					{
						this.contentversion = text;
						return;
					}
					if (string.Compare(value, "Version", true, CultureInfo.InvariantCulture) == 0)
					{
						this.version = text;
						return;
					}
					break;
				case XapParser.Section.SoundBank:
					this.ParseTargetFiles(value, text);
					return;
				case XapParser.Section.WaveBank:
					this.ParseTargetFiles(value, text);
					if (string.Compare(value, "File", true, CultureInfo.InvariantCulture) == 0)
					{
						this.waveFiles.Add(XapParser.GetFullPath(this.projectDir, text));
						return;
					}
					if (string.Compare(value, "Name", true, CultureInfo.InvariantCulture) == 0 && string.IsNullOrEmpty(this.waveBanks[this.waveBanks.Count - 1].name))
					{
						this.waveBanks[this.waveBanks.Count - 1].name = text;
					}
					break;
				case XapParser.Section.GlobalSettings:
					this.ParseTargetFiles(value, text);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00014EFC File Offset: 0x000142FC
		private static string GetFullPath(string rootDir, string filename)
		{
			return Path.Combine(rootDir, filename);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00014F10 File Offset: 0x00014310
		private static BuildXactCoordinator.BuildTargets GetTarget(XapParser.Section sectionArg)
		{
			BuildXactCoordinator.BuildTargets result = BuildXactCoordinator.BuildTargets.None;
			switch (sectionArg)
			{
			case XapParser.Section.SoundBank:
				result = BuildXactCoordinator.BuildTargets.SoundBank;
				break;
			case XapParser.Section.WaveBank:
				result = BuildXactCoordinator.BuildTargets.WaveBank;
				break;
			case XapParser.Section.GlobalSettings:
				result = BuildXactCoordinator.BuildTargets.GlobalSettings;
				break;
			}
			return result;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00014F44 File Offset: 0x00014344
		private void ParseTargetFiles(string name, string value)
		{
			if (string.Compare(name, "Windows File", true, CultureInfo.InvariantCulture) == 0)
			{
				string fullPath = XapParser.GetFullPath(this.outputDir, Path.IsPathRooted(value) ? value : Path.GetFileName(value));
				this.winTargetFiles.Add(new XapParser.TargetFile(fullPath, XapParser.GetTarget(this.section)));
				if (this.section == XapParser.Section.WaveBank)
				{
					this.waveBanks[this.waveBanks.Count - 1].winWaveBankFilename = fullPath;
					return;
				}
			}
			else if (string.Compare(name, "Xbox File", true, CultureInfo.InvariantCulture) == 0)
			{
				string fullPath2 = XapParser.GetFullPath(this.outputDir, Path.IsPathRooted(value) ? value : Path.GetFileName(value));
				this.xboxTargetFiles.Add(new XapParser.TargetFile(fullPath2, XapParser.GetTarget(this.section)));
				if (this.section == XapParser.Section.WaveBank)
				{
					this.waveBanks[this.waveBanks.Count - 1].xboxWaveBankFilename = fullPath2;
				}
			}
		}

		// Token: 0x0400021E RID: 542
		private Regex re = new Regex("(?:^\\s*(?<Section>Global Settings|Wave Bank|Sound Bank)\\s*)|(?:\\s*(?<Name>Name|Xbox File|Windows File|File|Signature|Version|Content Version)\\s*=\\s*(?<Value>[^;]+))");

		// Token: 0x0400021F RID: 543
		internal string signature;

		// Token: 0x04000220 RID: 544
		internal string version;

		// Token: 0x04000221 RID: 545
		internal string contentversion;

		// Token: 0x04000222 RID: 546
		internal string projectDir;

		// Token: 0x04000223 RID: 547
		internal string outputDir;

		// Token: 0x04000224 RID: 548
		internal List<XapParser.TargetFile> winTargetFiles;

		// Token: 0x04000225 RID: 549
		internal List<XapParser.TargetFile> xboxTargetFiles;

		// Token: 0x04000226 RID: 550
		internal List<string> waveFiles;

		// Token: 0x04000227 RID: 551
		internal List<XapParser.WaveBankInfo> waveBanks;

		// Token: 0x04000228 RID: 552
		internal XapIntermediate intermediate;

		// Token: 0x04000229 RID: 553
		private XapParser.Section section;

		// Token: 0x0400022A RID: 554
		private Dictionary<string, XapParser.Section> sectionMap = new Dictionary<string, XapParser.Section>();

		// Token: 0x020000A1 RID: 161
		internal class TargetFile
		{
			// Token: 0x06000353 RID: 851 RVA: 0x0001503C File Offset: 0x0001443C
			public TargetFile(string filepath, BuildXactCoordinator.BuildTargets targetType)
			{
				this.FilePath = filepath;
				this.TargetType = targetType;
			}

			// Token: 0x0400022B RID: 555
			public string FilePath;

			// Token: 0x0400022C RID: 556
			public BuildXactCoordinator.BuildTargets TargetType;
		}

		// Token: 0x020000A2 RID: 162
		internal class WaveBankInfo
		{
			// Token: 0x0400022D RID: 557
			public string name;

			// Token: 0x0400022E RID: 558
			public string winWaveBankFilename;

			// Token: 0x0400022F RID: 559
			public string xboxWaveBankFilename;

			// Token: 0x04000230 RID: 560
			public string sectionBody = string.Empty;
		}

		// Token: 0x020000A3 RID: 163
		private enum Section
		{
			// Token: 0x04000232 RID: 562
			Root,
			// Token: 0x04000233 RID: 563
			SoundBank,
			// Token: 0x04000234 RID: 564
			WaveBank,
			// Token: 0x04000235 RID: 565
			GlobalSettings
		}
	}
}
