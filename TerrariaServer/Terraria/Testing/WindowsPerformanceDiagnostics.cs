using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;
using ReLogic.OS;

namespace Terraria.Testing
{
	// Token: 0x02000284 RID: 644
	public class WindowsPerformanceDiagnostics
	{
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x00528B41 File Offset: 0x00526D41
		public static bool Supported
		{
			get
			{
				return Platform.IsWindows;
			}
		}

		// Token: 0x060020AD RID: 8365
		[DllImport("Kernel32.dll")]
		private static extern int GetCurrentProcessorNumber();

		// Token: 0x060020AE RID: 8366
		[DllImport("Pdh.dll", SetLastError = true)]
		private static extern int PdhOpenQuery(IntPtr dataSource, IntPtr userData, out IntPtr query);

		// Token: 0x060020AF RID: 8367
		[DllImport("Pdh.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int PdhAddCounter(IntPtr query, string counterPath, IntPtr userData, out IntPtr counter);

		// Token: 0x060020B0 RID: 8368
		[DllImport("Pdh.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int PdhRemoveCounter(IntPtr counter);

		// Token: 0x060020B1 RID: 8369
		[DllImport("Pdh.dll", SetLastError = true)]
		private static extern int PdhCollectQueryData(IntPtr query);

		// Token: 0x060020B2 RID: 8370
		[DllImport("Pdh.dll", SetLastError = true)]
		private static extern int PdhGetFormattedCounterValue(IntPtr counter, uint format, out uint type, out WindowsPerformanceDiagnostics.PDH_FMT_COUNTERVALUE value);

		// Token: 0x060020B3 RID: 8371
		[DllImport("Pdh.dll", SetLastError = true)]
		private static extern int PdhCloseQuery(IntPtr query);

		// Token: 0x060020B4 RID: 8372
		[DllImport("kernel32.dll")]
		private static extern IntPtr GetCurrentThread();

		// Token: 0x060020B5 RID: 8373
		[DllImport("kernel32.dll")]
		private static extern bool SetThreadAffinityMask(IntPtr hThread, uint dwThreadAffinityMask);

		// Token: 0x060020B6 RID: 8374
		[DllImport("kernel32.dll")]
		private static extern uint SetThreadIdealProcessor(IntPtr hThread, uint dwIdealProcessor);

		// Token: 0x060020B7 RID: 8375 RVA: 0x00528B48 File Offset: 0x00526D48
		public static WindowsPerformanceDiagnostics.Data GetData()
		{
			object @lock = WindowsPerformanceDiagnostics._lock;
			WindowsPerformanceDiagnostics.Data data;
			lock (@lock)
			{
				if (WindowsPerformanceDiagnostics._monitorThread == null)
				{
					WindowsPerformanceDiagnostics._data.PinnedToProcessor = true;
					WindowsPerformanceDiagnostics._data.CurrentProcessor = WindowsPerformanceDiagnostics.GetCurrentProcessorNumber();
					WindowsPerformanceDiagnostics._monitorThread = new Thread(new ThreadStart(WindowsPerformanceDiagnostics.MonitorPerformanceCounters))
					{
						IsBackground = true,
						Name = "Perf Counter Monitoring"
					};
					WindowsPerformanceDiagnostics._monitorThread.Start();
				}
				else
				{
					int currentProcessorNumber = WindowsPerformanceDiagnostics.GetCurrentProcessorNumber();
					if (WindowsPerformanceDiagnostics._data.CurrentProcessor != currentProcessorNumber)
					{
						WindowsPerformanceDiagnostics._data.PinnedToProcessor = false;
					}
					WindowsPerformanceDiagnostics._data.CurrentProcessor = currentProcessorNumber;
				}
				WindowsPerformanceDiagnostics._data.ExpectedCPUPercent = (double)(DetailedFPS.GetCPUUtilization(60) * 100f);
				data = WindowsPerformanceDiagnostics._data;
			}
			return data;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x00528C20 File Offset: 0x00526E20
		private static bool ShouldRecommendUnpinning()
		{
			if (Environment.ProcessorCount < 4)
			{
				return false;
			}
			bool flag;
			if (WindowsPerformanceDiagnostics._data.PinnedToProcessor && WindowsPerformanceDiagnostics._data.CurrentProcessor == 0)
			{
				long? contentionQueueLength = WindowsPerformanceDiagnostics._data.ContentionQueueLength;
				long num = 0L;
				if (contentionQueueLength.GetValueOrDefault() > num & contentionQueueLength != null)
				{
					double? mainThreadCPUPercent = WindowsPerformanceDiagnostics._data.MainThreadCPUPercent;
					double num2 = WindowsPerformanceDiagnostics._data.ExpectedCPUPercent * (double)WindowsPerformanceDiagnostics.ContentionPerfDropThreshold;
					flag = (mainThreadCPUPercent.GetValueOrDefault() < num2 & mainThreadCPUPercent != null);
					goto IL_76;
				}
			}
			flag = false;
			IL_76:
			if (flag)
			{
				WindowsPerformanceDiagnostics._unpinHintCount++;
			}
			else
			{
				WindowsPerformanceDiagnostics._unpinHintCount = 0;
			}
			return WindowsPerformanceDiagnostics._unpinHintCount >= WindowsPerformanceDiagnostics.ConsecutiveContentionChecksBeforeUnpin;
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x00528CC8 File Offset: 0x00526EC8
		public static void SetCore0Affinity(bool pin)
		{
			WindowsPerformanceDiagnostics.SetThreadAffinityMask(WindowsPerformanceDiagnostics.GetCurrentThread(), pin ? 1U : uint.MaxValue);
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x00528CDC File Offset: 0x00526EDC
		private static string GetMainThreadCounterIdentifier()
		{
			return string.Format("\\Thread({0}/0{1})", WindowsPerformanceDiagnostics.ProcessName, (WindowsPerformanceDiagnostics.ProcessCopyNumber == 0) ? "" : ("#" + WindowsPerformanceDiagnostics.ProcessCopyNumber));
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x00528D0F File Offset: 0x00526F0F
		private static bool AddCounter(string name, ref IntPtr handle)
		{
			if (handle != IntPtr.Zero)
			{
				WindowsPerformanceDiagnostics.PdhRemoveCounter(handle);
			}
			return WindowsPerformanceDiagnostics.PdhAddCounter(WindowsPerformanceDiagnostics.queryHandle, name, IntPtr.Zero, out handle) != 0;
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x00528D3C File Offset: 0x00526F3C
		private static bool ReadCounter(IntPtr handle, out double value)
		{
			uint num;
			WindowsPerformanceDiagnostics.PDH_FMT_COUNTERVALUE pdh_FMT_COUNTERVALUE;
			if (WindowsPerformanceDiagnostics.PdhGetFormattedCounterValue(handle, WindowsPerformanceDiagnostics.PDH_FMT_DOUBLE, out num, out pdh_FMT_COUNTERVALUE) == 0)
			{
				value = pdh_FMT_COUNTERVALUE.doubleValue;
				return true;
			}
			value = 0.0;
			return false;
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x00528D70 File Offset: 0x00526F70
		private static void ReadCounter(IntPtr handle, out double? value)
		{
			double value2;
			if (handle != IntPtr.Zero && WindowsPerformanceDiagnostics.ReadCounter(handle, out value2))
			{
				value = new double?(value2);
				return;
			}
			value = null;
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x00528DA8 File Offset: 0x00526FA8
		private static void MonitorPerformanceCounters()
		{
			if (WindowsPerformanceDiagnostics.PdhOpenQuery(IntPtr.Zero, IntPtr.Zero, out WindowsPerformanceDiagnostics.queryHandle) != 0)
			{
				return;
			}
			WindowsPerformanceDiagnostics.AddCounter("\\System\\Processor Queue Length", ref WindowsPerformanceDiagnostics.processorQueueLengthHandle);
			WindowsPerformanceDiagnostics.RecreateCoreCounters();
			WindowsPerformanceDiagnostics.RecreateThreadCounters();
			for (;;)
			{
				int num = WindowsPerformanceDiagnostics._data.PinnedToProcessor ? WindowsPerformanceDiagnostics._data.CurrentProcessor : -1;
				if (num != WindowsPerformanceDiagnostics.MonitoringCoreNumber)
				{
					WindowsPerformanceDiagnostics.MonitoringCoreNumber = num;
					WindowsPerformanceDiagnostics.RecreateCoreCounters();
				}
				Thread.Sleep(250);
				WindowsPerformanceDiagnostics.PdhCollectQueryData(WindowsPerformanceDiagnostics.queryHandle);
				double? processorThrottlePercent;
				WindowsPerformanceDiagnostics.ReadCounter(WindowsPerformanceDiagnostics.processorPerformanceHandle, out processorThrottlePercent);
				double? num2;
				WindowsPerformanceDiagnostics.ReadCounter(WindowsPerformanceDiagnostics.processorQueueLengthHandle, out num2);
				double num3;
				if (!WindowsPerformanceDiagnostics.ReadCounter(WindowsPerformanceDiagnostics.threadProcessIdHandle, out num3))
				{
					WindowsPerformanceDiagnostics.ProcessCopyNumber = 0;
					WindowsPerformanceDiagnostics.RecreateThreadCounters();
				}
				else if (num3 != (double)WindowsPerformanceDiagnostics.PID)
				{
					WindowsPerformanceDiagnostics.ProcessCopyNumber++;
					WindowsPerformanceDiagnostics.RecreateThreadCounters();
				}
				else
				{
					double? newValue;
					WindowsPerformanceDiagnostics.ReadCounter(WindowsPerformanceDiagnostics.threadProcessorTimeHandle, out newValue);
					object @lock = WindowsPerformanceDiagnostics._lock;
					lock (@lock)
					{
						WindowsPerformanceDiagnostics._data.ProcessorThrottlePercent = processorThrottlePercent;
						WindowsPerformanceDiagnostics._data.ContentionQueueLength = ((num2 != null) ? new long?((long)num2.Value) : null);
						WindowsPerformanceDiagnostics.LowPassUpdate(ref WindowsPerformanceDiagnostics._data.MainThreadCPUPercent, newValue, 0.25f);
						WindowsPerformanceDiagnostics._data.RecommendUnpinning = WindowsPerformanceDiagnostics.ShouldRecommendUnpinning();
					}
				}
			}
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x00528F18 File Offset: 0x00527118
		private static void LowPassUpdate(ref double? filtered, double? newValue, float rate)
		{
			if (filtered == null || newValue == null)
			{
				filtered = newValue;
				return;
			}
			filtered = filtered * (double)(1f - rate) + newValue * (double)rate;
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x00528FD4 File Offset: 0x005271D4
		private static void RecreateCoreCounters()
		{
			string str = (WindowsPerformanceDiagnostics.MonitoringCoreNumber < 0) ? "_Total" : WindowsPerformanceDiagnostics.MonitoringCoreNumber.ToString();
			WindowsPerformanceDiagnostics.AddCounter("\\Processor Information(0," + str + ")\\% Processor Performance", ref WindowsPerformanceDiagnostics.processorPerformanceHandle);
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x00529016 File Offset: 0x00527216
		private static void RecreateThreadCounters()
		{
			WindowsPerformanceDiagnostics.AddCounter(WindowsPerformanceDiagnostics.GetMainThreadCounterIdentifier() + "\\% Processor Time", ref WindowsPerformanceDiagnostics.threadProcessorTimeHandle);
			WindowsPerformanceDiagnostics.AddCounter(WindowsPerformanceDiagnostics.GetMainThreadCounterIdentifier() + "\\ID Process", ref WindowsPerformanceDiagnostics.threadProcessIdHandle);
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x0052904C File Offset: 0x0052724C
		public static WindowsPerformanceDiagnostics.DisplayData GetDisplayData()
		{
			WindowsPerformanceDiagnostics._displayData.RefreshRate = WindowsPerformanceDiagnostics.QueryRefreshRate();
			if (DetailedFPS.NonRepeatedFrameCount % 60U == 0U)
			{
				WindowsPerformanceDiagnostics.QuerySystemSettings();
			}
			return WindowsPerformanceDiagnostics._displayData;
		}

		// Token: 0x060020C3 RID: 8387
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref WindowsPerformanceDiagnostics.DEVMODE devMode);

		// Token: 0x060020C4 RID: 8388 RVA: 0x00529074 File Offset: 0x00527274
		private static int? QueryRefreshRate()
		{
			string deviceName = Main.instance.GraphicsDevice.Adapter.DeviceName;
			WindowsPerformanceDiagnostics.DEVMODE devmode = new WindowsPerformanceDiagnostics.DEVMODE
			{
				dmSize = (short)Marshal.SizeOf(typeof(WindowsPerformanceDiagnostics.DEVMODE))
			};
			if (WindowsPerformanceDiagnostics.EnumDisplaySettings(deviceName, -1, ref devmode) && devmode.dmDisplayFrequency > 1)
			{
				return new int?(devmode.dmDisplayFrequency);
			}
			return null;
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x005290E0 File Offset: 0x005272E0
		private static T QueryRegValue<T>(RegistryKey rootKey, string key, string value)
		{
			try
			{
				using (RegistryKey registryKey = rootKey.OpenSubKey(key))
				{
					if (registryKey == null)
					{
						return default(T);
					}
					object value2 = registryKey.GetValue(value);
					return (value2 is T) ? ((T)((object)value2)) : default(T);
				}
			}
			catch
			{
			}
			return default(T);
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x0052915C File Offset: 0x0052735C
		private static void QuerySystemSettings()
		{
			int? num = WindowsPerformanceDiagnostics.QueryRegValue<int?>(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers", "HwSchMode");
			int? num2 = num;
			int num3 = 2;
			bool? hagsEnabled;
			if (!(num2.GetValueOrDefault() == num3 & num2 != null))
			{
				num2 = num;
				num3 = 1;
				hagsEnabled = ((num2.GetValueOrDefault() == num3 & num2 != null) ? new bool?(false) : null);
			}
			else
			{
				hagsEnabled = new bool?(true);
			}
			WindowsPerformanceDiagnostics._displayData.HagsEnabled = hagsEnabled;
			int? num4 = WindowsPerformanceDiagnostics.QueryRegValue<int?>(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows\\Dwm", "OverlayTestMode");
			num2 = num4;
			num3 = 5;
			WindowsPerformanceDiagnostics._displayData.MPOEnabled = ((num2.GetValueOrDefault() == num3 & num2 != null) ? new bool?(false) : null);
			string text = WindowsPerformanceDiagnostics.QueryRegValue<string>(Registry.CurrentUser, "Software\\Microsoft\\DirectX\\UserGpuPreferences", "DirectXUserGlobalSettings");
			if (text != null)
			{
				WindowsPerformanceDiagnostics._displayData.VRREnabled = new bool?(text.Contains("VRROptimizeEnable=1"));
				WindowsPerformanceDiagnostics._displayData.WindowedGameOptimizationsEnabled = new bool?(text.Contains("SwapEffectUpgradeEnable=1"));
			}
		}

		// Token: 0x04001BBD RID: 7101
		private static readonly uint PDH_FMT_DOUBLE = 512U;

		// Token: 0x04001BBE RID: 7102
		private static Thread _monitorThread;

		// Token: 0x04001BBF RID: 7103
		private static object _lock = new object();

		// Token: 0x04001BC0 RID: 7104
		private static WindowsPerformanceDiagnostics.Data _data;

		// Token: 0x04001BC1 RID: 7105
		private static readonly float ContentionPerfDropThreshold = 0.8f;

		// Token: 0x04001BC2 RID: 7106
		private static readonly int ConsecutiveContentionChecksBeforeUnpin = 20;

		// Token: 0x04001BC3 RID: 7107
		private static int _unpinHintCount = 0;

		// Token: 0x04001BC4 RID: 7108
		private static IntPtr queryHandle = IntPtr.Zero;

		// Token: 0x04001BC5 RID: 7109
		private static IntPtr processorPerformanceHandle = IntPtr.Zero;

		// Token: 0x04001BC6 RID: 7110
		private static IntPtr processorQueueLengthHandle = IntPtr.Zero;

		// Token: 0x04001BC7 RID: 7111
		private static IntPtr threadProcessorTimeHandle = IntPtr.Zero;

		// Token: 0x04001BC8 RID: 7112
		private static IntPtr threadProcessIdHandle = IntPtr.Zero;

		// Token: 0x04001BC9 RID: 7113
		private static readonly string ProcessName = Process.GetCurrentProcess().ProcessName;

		// Token: 0x04001BCA RID: 7114
		private static readonly int PID = Process.GetCurrentProcess().Id;

		// Token: 0x04001BCB RID: 7115
		private static int ProcessCopyNumber = 0;

		// Token: 0x04001BCC RID: 7116
		private static int MonitoringCoreNumber = 0;

		// Token: 0x04001BCD RID: 7117
		private static WindowsPerformanceDiagnostics.DisplayData _displayData;

		// Token: 0x04001BCE RID: 7118
		private const int ENUM_CURRENT_SETTINGS = -1;

		// Token: 0x02000285 RID: 645
		public struct Data
		{
			// Token: 0x04001BCF RID: 7119
			public double? ProcessorThrottlePercent;

			// Token: 0x04001BD0 RID: 7120
			public double? MainThreadCPUPercent;

			// Token: 0x04001BD1 RID: 7121
			public double ExpectedCPUPercent;

			// Token: 0x04001BD2 RID: 7122
			public long? ContentionQueueLength;

			// Token: 0x04001BD3 RID: 7123
			public int CurrentProcessor;

			// Token: 0x04001BD4 RID: 7124
			public bool PinnedToProcessor;

			// Token: 0x04001BD5 RID: 7125
			public bool RecommendUnpinning;
		}

		// Token: 0x02000286 RID: 646
		private struct PDH_FMT_COUNTERVALUE
		{
			// Token: 0x04001BD6 RID: 7126
			public int CStatus;

			// Token: 0x04001BD7 RID: 7127
			public double doubleValue;
		}

		// Token: 0x02000287 RID: 647
		public struct DisplayData
		{
			// Token: 0x04001BD8 RID: 7128
			public int? RefreshRate;

			// Token: 0x04001BD9 RID: 7129
			public bool? VRREnabled;

			// Token: 0x04001BDA RID: 7130
			public bool? MPOEnabled;

			// Token: 0x04001BDB RID: 7131
			public bool? HagsEnabled;

			// Token: 0x04001BDC RID: 7132
			public bool? WindowedGameOptimizationsEnabled;
		}

		// Token: 0x02000288 RID: 648
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		private struct DEVMODE
		{
			// Token: 0x04001BDD RID: 7133
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmDeviceName;

			// Token: 0x04001BDE RID: 7134
			public short dmSpecVersion;

			// Token: 0x04001BDF RID: 7135
			public short dmDriverVersion;

			// Token: 0x04001BE0 RID: 7136
			public short dmSize;

			// Token: 0x04001BE1 RID: 7137
			public short dmDriverExtra;

			// Token: 0x04001BE2 RID: 7138
			public int dmFields;

			// Token: 0x04001BE3 RID: 7139
			public int dmPositionX;

			// Token: 0x04001BE4 RID: 7140
			public int dmPositionY;

			// Token: 0x04001BE5 RID: 7141
			public int dmDisplayOrientation;

			// Token: 0x04001BE6 RID: 7142
			public int dmDisplayFixedOutput;

			// Token: 0x04001BE7 RID: 7143
			public short dmColor;

			// Token: 0x04001BE8 RID: 7144
			public short dmDuplex;

			// Token: 0x04001BE9 RID: 7145
			public short dmYResolution;

			// Token: 0x04001BEA RID: 7146
			public short dmTTOption;

			// Token: 0x04001BEB RID: 7147
			public short dmCollate;

			// Token: 0x04001BEC RID: 7148
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmFormName;

			// Token: 0x04001BED RID: 7149
			public short dmLogPixels;

			// Token: 0x04001BEE RID: 7150
			public int dmBitsPerPel;

			// Token: 0x04001BEF RID: 7151
			public int dmPelsWidth;

			// Token: 0x04001BF0 RID: 7152
			public int dmPelsHeight;

			// Token: 0x04001BF1 RID: 7153
			public int dmDisplayFlags;

			// Token: 0x04001BF2 RID: 7154
			public int dmDisplayFrequency;

			// Token: 0x04001BF3 RID: 7155
			public int dmICMMethod;

			// Token: 0x04001BF4 RID: 7156
			public int dmICMIntent;

			// Token: 0x04001BF5 RID: 7157
			public int dmMediaType;

			// Token: 0x04001BF6 RID: 7158
			public int dmDitherType;

			// Token: 0x04001BF7 RID: 7159
			public int dmReserved1;

			// Token: 0x04001BF8 RID: 7160
			public int dmReserved2;

			// Token: 0x04001BF9 RID: 7161
			public int dmPanningWidth;

			// Token: 0x04001BFA RID: 7162
			public int dmPanningHeight;
		}
	}
}
