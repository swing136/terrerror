using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using ReLogic.IO;
using ReLogic.Localization.IME;
using ReLogic.OS;
using Terraria.Initializers;
using Terraria.Localization;
using Terraria.Net.Sockets;
using Terraria.Social;
using Terraria.Utilities;

namespace Terraria
{
	// Token: 0x0200003C RID: 60
	public static class Program
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000258FE File Offset: 0x00023AFE
		public static float LoadedPercentage
		{
			get
			{
				if (Program.ThingsToLoad == 0)
				{
					return 1f;
				}
				return (float)Program.ThingsLoaded / (float)Program.ThingsToLoad;
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0002591A File Offset: 0x00023B1A
		public static void StartForceLoad()
		{
			if (!Main.SkipAssemblyLoad)
			{
				new Thread(new ParameterizedThreadStart(Program.ForceLoadThread))
				{
					IsBackground = true
				}.Start();
				return;
			}
			Program.LoadedEverything = true;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00025947 File Offset: 0x00023B47
		public static void ForceLoadThread(object threadContext)
		{
			Program.ForceLoadAssembly(Assembly.GetExecutingAssembly(), true);
			Program.LoadedEverything = true;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0002595C File Offset: 0x00023B5C
		private static void ForceJITOnAssembly(Assembly assembly)
		{
			foreach (Type type in assembly.GetTypes())
			{
				foreach (MethodInfo methodInfo in Program.IsMono ? type.GetMethods() : type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
				{
					if (!methodInfo.IsAbstract && !methodInfo.ContainsGenericParameters && methodInfo.GetMethodBody() != null)
					{
						if (Program.IsMono)
						{
							Program.JitForcedMethodCache = methodInfo.MethodHandle.GetFunctionPointer();
						}
						else
						{
							RuntimeHelpers.PrepareMethod(methodInfo.MethodHandle);
						}
					}
				}
				Program.ThingsLoaded++;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00025A0C File Offset: 0x00023C0C
		private static void ForceStaticInitializers(Assembly assembly)
		{
			foreach (Type type in assembly.GetTypes())
			{
				if (!type.IsGenericType)
				{
					RuntimeHelpers.RunClassConstructor(type.TypeHandle);
				}
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00025A45 File Offset: 0x00023C45
		private static void ForceLoadAssembly(Assembly assembly, bool initializeStaticMembers)
		{
			Program.ThingsToLoad = assembly.GetTypes().Length;
			Program.ForceJITOnAssembly(assembly);
			if (initializeStaticMembers)
			{
				Program.ForceStaticInitializers(assembly);
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00025A64 File Offset: 0x00023C64
		private static void ForceLoadAssembly(string name, bool initializeStaticMembers)
		{
			Assembly assembly = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				if (assemblies[i].GetName().Name.Equals(name))
				{
					assembly = assemblies[i];
					break;
				}
			}
			if (assembly == null)
			{
				assembly = Assembly.Load(name);
			}
			Program.ForceLoadAssembly(assembly, initializeStaticMembers);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00025AC0 File Offset: 0x00023CC0
		private static void SetupLogging()
		{
			if (Program.LaunchParameters.ContainsKey("-logfile"))
			{
				string text = Program.LaunchParameters["-logfile"];
				if (text == null || text.Trim() == "")
				{
					text = Path.Combine(Program.SavePath, "Logs", string.Format("Log_{0:yyyyMMddHHmmssfff}.log", DateTime.Now));
				}
				else
				{
					text = Path.Combine(text, string.Format("Log_{0:yyyyMMddHHmmssfff}.log", DateTime.Now));
				}
				ConsoleOutputMirror.ToFile(text);
			}
			CrashWatcher.Inititialize();
			CrashWatcher.DumpOnException = Program.LaunchParameters.ContainsKey("-minidump");
			CrashWatcher.LogAllExceptions = Program.LaunchParameters.ContainsKey("-logerrors");
			if (Program.LaunchParameters.ContainsKey("-fulldump"))
			{
				CrashDump.Options options = CrashDump.Options.WithFullMemory;
				Console.WriteLine("Full Dump logs enabled.");
				CrashWatcher.EnableCrashDumps(options);
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00025B98 File Offset: 0x00023D98
		private static void InitializeConsoleOutput()
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
				if (Platform.IsWindows)
				{
					Console.InputEncoding = Encoding.Unicode;
				}
				else
				{
					Console.InputEncoding = Encoding.UTF8;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00025BE4 File Offset: 0x00023DE4
		public static void LaunchGame(string[] args, bool monoArgs = false)
		{
			WindowsFnaIme.Init();
			Thread.CurrentThread.Name = "Main Thread";
			if (monoArgs)
			{
				args = Utils.ConvertMonoArgsToDotNet(args);
			}
			Program.LogFNANativeLibVersions();
			Program.LaunchParameters = Utils.ParseArguements(args);
			Program.SavePath = (Program.LaunchParameters.ContainsKey("-savedirectory") ? Program.LaunchParameters["-savedirectory"] : Platform.Get<IPathService>().GetStoragePath("Terraria"));
			ThreadPool.SetMinThreads(8, 8);
			Program.InitializeConsoleOutput();
			Program.SetupLogging();
			Platform.Get<IWindowService>().SetQuickEditEnabled(false);
			Program.RunGame();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00025C78 File Offset: 0x00023E78
		public static void RunGame()
		{
			Main.dedServ = true;
			LanguageManager.Instance.SetLanguage(GameCulture.DefaultCulture);
			if (Platform.IsOSX)
			{
				Main.OnEngineLoad += delegate()
				{
					Main.instance.IsMouseVisible = false;
				};
			}
			else if (Platform.IsWindows)
			{
				Main.OnEngineLoad += delegate()
				{
					IMouseNotifier mouseNotifier = Platform.Get<IMouseNotifier>();
					if (mouseNotifier != null)
					{
						mouseNotifier.AddMouseHandler(delegate(bool connected)
						{
							if (connected)
							{
								Main.instance.IsMouseVisible = true;
								Main.instance.ReHideCursor = true;
							}
						});
					}
				};
			}
			using (Main main = new Main())
			{
				try
				{
					Lang.InitializeLegacyLocalization();
					SocialAPI.Initialize(null);
					Main.OnTickForThirdPartySoftwareOnly += GNS_Socket.Update;
					LaunchInitializer.LoadParameters(main);
					Main.OnEnginePreload += Program.StartForceLoad;
					if (Main.dedServ)
					{
						main.DedServ();
					}
					main.Run();
				}
				catch (Exception e)
				{
					Program.DisplayException(e);
				}
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0001997E File Offset: 0x00017B7E
		private static void LogFNANativeLibVersions()
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00025D78 File Offset: 0x00023F78
		private static void DisplayException(Exception e)
		{
			try
			{
				string text = e.ToString();
				if (WorldGen.isGeneratingOrLoadingWorld)
				{
					try
					{
						text = string.Format("Creating world - Seed: {0} Width: {1}, Height: {2}, Evil: {3}, IsExpert: {4}\n{5}", new object[]
						{
							Main.ActiveWorldFileData.SeedText,
							Main.maxTilesX,
							Main.maxTilesY,
							WorldGen.WorldGenParam_Evil,
							Main.expertMode,
							text
						});
					}
					catch
					{
					}
				}
				using (StreamWriter streamWriter = new StreamWriter("client-crashlog.txt", true))
				{
					streamWriter.WriteLine(DateTime.Now);
					streamWriter.WriteLine(text);
					streamWriter.WriteLine("");
				}
				if (Main.dedServ)
				{
					Console.WriteLine(Language.GetTextValue("Error.ServerCrash"), DateTime.Now, text);
				}
				MessageBox.Show(text, "Terraria: Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			catch
			{
			}
		}

		// Token: 0x0400017F RID: 383
		public static bool IsXna = false;

		// Token: 0x04000180 RID: 384
		public static bool IsFna = true;

		// Token: 0x04000181 RID: 385
		public static bool IsMono = Type.GetType("Mono.Runtime") != null;

		// Token: 0x04000182 RID: 386
		public static Dictionary<string, string> LaunchParameters = new Dictionary<string, string>();

		// Token: 0x04000183 RID: 387
		public static string SavePath;

		// Token: 0x04000184 RID: 388
		public const string TerrariaSaveFolderPath = "Terraria";

		// Token: 0x04000185 RID: 389
		private static int ThingsToLoad;

		// Token: 0x04000186 RID: 390
		private static int ThingsLoaded;

		// Token: 0x04000187 RID: 391
		public static bool LoadedEverything;

		// Token: 0x04000188 RID: 392
		public static IntPtr JitForcedMethodCache;
	}
}
