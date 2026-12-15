using System;
using System.Collections.Generic;
using System.Diagnostics;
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
	// Token: 0x020000AF RID: 175
	public static class Program
	{
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0036A797 File Offset: 0x00368997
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

		// Token: 0x06000E0D RID: 3597 RVA: 0x0036A7B3 File Offset: 0x003689B3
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

		// Token: 0x06000E0E RID: 3598 RVA: 0x0036A7E0 File Offset: 0x003689E0
		public static void ForceLoadThread(object threadContext)
		{
			Program.ForceLoadAssembly(Assembly.GetExecutingAssembly(), true);
			Program.LoadedEverything = true;
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0036A7F4 File Offset: 0x003689F4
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

		// Token: 0x06000E10 RID: 3600 RVA: 0x0036A8A4 File Offset: 0x00368AA4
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

		// Token: 0x06000E11 RID: 3601 RVA: 0x0036A8DD File Offset: 0x00368ADD
		private static void ForceLoadAssembly(Assembly assembly, bool initializeStaticMembers)
		{
			Program.ThingsToLoad = assembly.GetTypes().Length;
			Program.ForceJITOnAssembly(assembly);
			if (initializeStaticMembers)
			{
				Program.ForceStaticInitializers(assembly);
			}
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0036A8FC File Offset: 0x00368AFC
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

		// Token: 0x06000E13 RID: 3603 RVA: 0x0036A958 File Offset: 0x00368B58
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

		// Token: 0x06000E14 RID: 3604 RVA: 0x0036AA30 File Offset: 0x00368C30
		private static void InitializeConsoleOutput()
		{
			if (Debugger.IsAttached)
			{
				return;
			}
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

		// Token: 0x06000E15 RID: 3605 RVA: 0x0036AA84 File Offset: 0x00368C84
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

		// Token: 0x06000E16 RID: 3606 RVA: 0x0036AB18 File Offset: 0x00368D18
		public static void RunGame()
		{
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

		// Token: 0x06000E17 RID: 3607 RVA: 0x0000B7AA File Offset: 0x000099AA
		private static void LogFNANativeLibVersions()
		{
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0036AC10 File Offset: 0x00368E10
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

		// Token: 0x04000C62 RID: 3170
		public static bool IsXna = false;

		// Token: 0x04000C63 RID: 3171
		public static bool IsFna = true;

		// Token: 0x04000C64 RID: 3172
		public static bool IsMono = Type.GetType("Mono.Runtime") != null;

		// Token: 0x04000C65 RID: 3173
		public static Dictionary<string, string> LaunchParameters = new Dictionary<string, string>();

		// Token: 0x04000C66 RID: 3174
		public static string SavePath;

		// Token: 0x04000C67 RID: 3175
		public const string TerrariaSaveFolderPath = "Terraria";

		// Token: 0x04000C68 RID: 3176
		private static int ThingsToLoad;

		// Token: 0x04000C69 RID: 3177
		private static int ThingsLoaded;

		// Token: 0x04000C6A RID: 3178
		public static bool LoadedEverything;

		// Token: 0x04000C6B RID: 3179
		public static IntPtr JitForcedMethodCache;
	}
}
