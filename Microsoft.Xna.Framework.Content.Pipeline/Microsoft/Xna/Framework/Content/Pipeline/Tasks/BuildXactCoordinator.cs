using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Microsoft.Xna.Framework.Content.Pipeline.Tasks
{
	// Token: 0x0200009B RID: 155
	internal class BuildXactCoordinator
	{
		// Token: 0x06000322 RID: 802 RVA: 0x00013B80 File Offset: 0x00012F80
		public BuildXactCoordinator(MSBuildLogger buildLogger, BuildCoordinatorSettings settings)
		{
			settings.InitializePaths();
			buildLogger.LoggerRootDirectory = settings.LoggerRootDirectory;
			this.buildLogger = buildLogger;
			this.settings = settings;
			this.xactBuildExecutePath = BuildXactCoordinator.GetXactBuildExecutePath();
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00013C14 File Offset: 0x00013014
		public bool Build(string xapPath, string xapName)
		{
			this.buildLogger.PushFile(xapPath);
			if (this.settings.TargetPlatform == TargetPlatform.WindowsPhone)
			{
				throw new PipelineException(Resources.MobileNoXact);
			}
			try
			{
				this.xactProjectFilePath = xapPath;
				this.xactProjectRelativePath = this.GetRelativePath(xapPath);
				this.xactProjectItemName = xapName;
				this.xactProjectFilename = Path.GetFileName(this.xactProjectFilePath);
				string ouputDirectory = this.GetOuputDirectory(this.settings.IntermediateDirectory);
				this.intermediateFilePath = Path.Combine(ouputDirectory, Path.GetFileNameWithoutExtension(this.xactProjectFilename) + ".xml");
				this.xactOutputDirectory = this.GetOuputDirectory(this.settings.OutputDirectory);
				this.buildLogger.LogMessage(string.Format(CultureInfo.CurrentCulture, Resources.XactProcessing, new object[]
				{
					this.xactProjectRelativePath
				}), new object[0]);
				PathUtils.CreateDirectory(ouputDirectory);
				PathUtils.CreateDirectory(this.xactOutputDirectory);
				if (!File.Exists(this.xactProjectFilePath))
				{
					throw new PipelineException(Resources.XactProjectFileNotFound);
				}
				this.xapParser.Parse(this.xactProjectFilePath, this.xactOutputDirectory);
				this.Validate();
				this.intermediateFiles.Add(this.intermediateFilePath);
				BuildXactCoordinator.BuildTargets targets;
				if ((targets = this.CheckDependencies()) == BuildXactCoordinator.BuildTargets.None)
				{
					this.buildLogger.LogMessage(string.Format(CultureInfo.CurrentCulture, Resources.XactSkipBuild, new object[0]), new object[0]);
					return true;
				}
				this.xapParser.intermediate.Save(this.intermediateFilePath);
				this.buildLogger.LogMessage(string.Format(CultureInfo.CurrentCulture, Resources.XactSerializing, new object[]
				{
					this.GetRelativePath(this.intermediateFilePath)
				}), new object[0]);
				this.ExecuteXactBuild(targets);
			}
			catch (CancelBuildException)
			{
				return false;
			}
			this.buildLogger.PopFile();
			return true;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00013E04 File Offset: 0x00013204
		private void ExecuteXactBuild(BuildXactCoordinator.BuildTargets targets)
		{
			string text = this.GenerateXactBuildOptions(targets);
			string arguments = string.Concat(new string[]
			{
				text,
				" \"",
				this.xactProjectFilePath,
				"\" \"",
				this.xactOutputDirectory.TrimEnd(this.trimChars),
				"\""
			});
			Process process = new Process();
			process.StartInfo = new ProcessStartInfo(this.xactBuildExecutePath, arguments);
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.CreateNoWindow = true;
			process.StartInfo.RedirectStandardOutput = true;
			List<string> outputMessages = new List<string>();
			process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
			{
				string data = e.Data;
				if (data != null && !string.IsNullOrEmpty(data.Trim()))
				{
					outputMessages.Add(data);
				}
			};
			process.Start();
			process.BeginOutputReadLine();
			process.WaitForExit();
			if (process.ExitCode >= 0)
			{
				using (List<string>.Enumerator enumerator = outputMessages.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string input = enumerator.Current;
						Match match = this.re.Match(input);
						if (match.Success)
						{
							string value = match.Groups["output"].Value;
							this.rebuiltFiles.Add(value);
							this.buildLogger.LogImportantMessage(string.Format(CultureInfo.CurrentCulture, Resources.XactBuilding, new object[]
							{
								this.xactProjectRelativePath,
								this.GetRelativePath(value)
							}), new object[0]);
						}
					}
					return;
				}
			}
			string text2 = "";
			bool flag = true;
			foreach (string text3 in outputMessages)
			{
				if (flag)
				{
					flag = false;
					text2 += text3;
				}
				else
				{
					text2 = text2 + "\n" + text3;
				}
			}
			throw new PipelineException("{0}\n{1}", new object[]
			{
				Resources.XactBuildFailed,
				text2
			});
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0001404C File Offset: 0x0001344C
		private static string GetXactBuildExecutePath()
		{
			string text = Environment.GetEnvironmentVariable("XNAGSv4");
			if (string.IsNullOrEmpty(text))
			{
				string keyName = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\XNA\\Game Studio\\v4.0";
				text = (Registry.GetValue(keyName, "InstallPath", null) as string);
			}
			text = Path.Combine(text, "Tools\\XactBld3.exe");
			return "\"" + text + "\"";
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000140A0 File Offset: 0x000134A0
		private string GenerateXactBuildOptions(BuildXactCoordinator.BuildTargets targets)
		{
			string text = "/L /F /X:CUELIST /X:HEADER";
			if ((targets & BuildXactCoordinator.BuildTargets.SoundBank) != BuildXactCoordinator.BuildTargets.SoundBank)
			{
				text += " /X:SOUNDBANK";
			}
			if ((targets & BuildXactCoordinator.BuildTargets.WaveBank) != BuildXactCoordinator.BuildTargets.WaveBank)
			{
				text += " /X:WAVEBANK";
			}
			if (this.settings.TargetPlatform == TargetPlatform.Windows)
			{
				text += " /Win32";
			}
			return text;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000140F4 File Offset: 0x000134F4
		private void Validate()
		{
			bool flag = false;
			if (string.Compare(this.xapParser.signature, "XACT3") == 0 && Convert.ToInt32(this.xapParser.version) == BuildXactCoordinator.supportedXactVersion)
			{
				flag = true;
			}
			if (!flag)
			{
				throw new PipelineException(Resources.XactWrongVersion);
			}
			foreach (string text in this.xapParser.waveFiles)
			{
				if (!File.Exists(text))
				{
					throw new PipelineException(Resources.XactMissingWaveFile, new object[]
					{
						text
					});
				}
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000141B0 File Offset: 0x000135B0
		private BuildXactCoordinator.BuildTargets CheckDependencies()
		{
			List<XapParser.TargetFile> list = (this.settings.TargetPlatform == TargetPlatform.Windows) ? this.xapParser.winTargetFiles : this.xapParser.xboxTargetFiles;
			foreach (XapParser.TargetFile targetFile in list)
			{
				this.outputFiles.Add(targetFile.FilePath);
			}
			if (this.settings.RebuildAll)
			{
				return BuildXactCoordinator.BuildTargets.All;
			}
			BuildXactCoordinator.BuildTargets buildTargets = BuildXactCoordinator.BuildTargets.None;
			Dictionary<BuildXactCoordinator.BuildTargets, DateTime> dictionary = new Dictionary<BuildXactCoordinator.BuildTargets, DateTime>();
			foreach (XapParser.TargetFile targetFile2 in list)
			{
				if (File.Exists(targetFile2.FilePath))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(targetFile2.FilePath);
					DateTime t;
					if (!dictionary.TryGetValue(targetFile2.TargetType, out t))
					{
						dictionary.Add(targetFile2.TargetType, lastWriteTimeUtc);
					}
					else if (lastWriteTimeUtc < t)
					{
						dictionary[targetFile2.TargetType] = lastWriteTimeUtc;
					}
				}
				else
				{
					buildTargets |= targetFile2.TargetType;
				}
			}
			foreach (XapParser.WaveBankInfo waveBankInfo in this.xapParser.waveBanks)
			{
				string path = (this.settings.TargetPlatform == TargetPlatform.Windows) ? waveBankInfo.winWaveBankFilename : waveBankInfo.xboxWaveBankFilename;
				if (!File.Exists(path))
				{
					buildTargets |= BuildXactCoordinator.BuildTargets.WaveBank;
					break;
				}
			}
			if ((buildTargets & BuildXactCoordinator.BuildTargets.WaveBank) != BuildXactCoordinator.BuildTargets.WaveBank)
			{
				DateTime t2 = dictionary[BuildXactCoordinator.BuildTargets.WaveBank];
				foreach (string path2 in this.xapParser.waveFiles)
				{
					if (File.GetLastWriteTimeUtc(path2) > t2)
					{
						buildTargets |= BuildXactCoordinator.BuildTargets.WaveBank;
						break;
					}
				}
			}
			DateTime lastWriteTimeUtc2 = File.GetLastWriteTimeUtc(this.xactProjectFilePath);
			foreach (BuildXactCoordinator.BuildTargets buildTargets2 in dictionary.Keys)
			{
				if (buildTargets2 != BuildXactCoordinator.BuildTargets.WaveBank && dictionary[buildTargets2] < lastWriteTimeUtc2)
				{
					buildTargets |= buildTargets2;
				}
			}
			if (File.Exists(this.intermediateFilePath))
			{
				if (lastWriteTimeUtc2 > File.GetLastWriteTimeUtc(this.intermediateFilePath))
				{
					XapIntermediate other = XapIntermediate.Load(this.intermediateFilePath);
					if (!this.xapParser.intermediate.Equals(other))
					{
						buildTargets |= BuildXactCoordinator.BuildTargets.WaveBank;
					}
				}
			}
			else
			{
				buildTargets |= BuildXactCoordinator.BuildTargets.WaveBank;
			}
			return buildTargets;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000144A8 File Offset: 0x000138A8
		private string GetOuputDirectory(string outputRootDir)
		{
			string result = string.Empty;
			if (string.IsNullOrEmpty(this.xactProjectItemName))
			{
				if (!Path.IsPathRooted(this.xactProjectRelativePath))
				{
					string directoryName = Path.GetDirectoryName(this.xactProjectRelativePath);
					if (!string.IsNullOrEmpty(directoryName))
					{
						outputRootDir = outputRootDir + directoryName + Path.DirectorySeparatorChar;
					}
				}
				result = Path.GetFullPath(outputRootDir);
			}
			else
			{
				string directoryName2 = Path.GetDirectoryName(this.xactProjectItemName);
				result = Path.GetFullPath(outputRootDir + directoryName2);
			}
			return result;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00014520 File Offset: 0x00013920
		public string GetRelativePath(string path)
		{
			return this.settings.GetRelativePath(path);
		}

		// Token: 0x040001F6 RID: 502
		private const string XactSignature = "XACT3";

		// Token: 0x040001F7 RID: 503
		private static int supportedXactVersion = 18;

		// Token: 0x040001F8 RID: 504
		private MSBuildLogger buildLogger;

		// Token: 0x040001F9 RID: 505
		private BuildCoordinatorSettings settings;

		// Token: 0x040001FA RID: 506
		private string xactBuildExecutePath;

		// Token: 0x040001FB RID: 507
		private string xactProjectItemName;

		// Token: 0x040001FC RID: 508
		private string xactProjectFilePath;

		// Token: 0x040001FD RID: 509
		private string xactProjectFilename;

		// Token: 0x040001FE RID: 510
		private string xactProjectRelativePath;

		// Token: 0x040001FF RID: 511
		private string xactOutputDirectory;

		// Token: 0x04000200 RID: 512
		private string intermediateFilePath;

		// Token: 0x04000201 RID: 513
		public XapParser xapParser = new XapParser();

		// Token: 0x04000202 RID: 514
		public List<string> outputFiles = new List<string>();

		// Token: 0x04000203 RID: 515
		public List<string> rebuiltFiles = new List<string>();

		// Token: 0x04000204 RID: 516
		public List<string> intermediateFiles = new List<string>();

		// Token: 0x04000205 RID: 517
		private Regex re = new Regex("Building (?:global settings file|wave bank|sound bank) (?'output'.*)");

		// Token: 0x04000206 RID: 518
		private char[] trimChars = new char[]
		{
			Path.DirectorySeparatorChar
		};

		// Token: 0x0200009C RID: 156
		[Flags]
		internal enum BuildTargets
		{
			// Token: 0x04000208 RID: 520
			None = 0,
			// Token: 0x04000209 RID: 521
			GlobalSettings = 1,
			// Token: 0x0400020A RID: 522
			SoundBank = 2,
			// Token: 0x0400020B RID: 523
			WaveBank = 4,
			// Token: 0x0400020C RID: 524
			All = 7
		}
	}
}
