using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;
using ReLogic.OS;

namespace Terraria.Testing
{
	// Token: 0x020002CC RID: 716
	public class WindowsPerformanceDiagnostics
	{
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600241E RID: 9246 RVA: 0x0054F050 File Offset: 0x0054D250
		public static bool Supported
		{
			get
			{
				return Platform.IsWindows;
			}
		}

		// Token: 0x0600241F RID: 9247
		[DllImport("Kernel32.dll")]
		private static extern int GetCurrentProcessorNumber();

		// Token: 0x06002420 RID: 9248
		[DllImport("Pdh.dll", SetLastError = true)]
		private static extern int PdhOpenQuery(IntPtr dataSource, IntPtr userData, out IntPtr query);

		// Token: 0x06002421 RID: 9249
		[DllImport("Pdh.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int PdhAddCounter(IntPtr query, string counterPath, IntPtr userData, out IntPtr counter);

		// Token: 0x06002422 RID: 9250
		[DllImport("Pdh.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int PdhRemoveCounter(IntPtr counter);

		// Token: 0x06002423 RID: 9251
		[DllImport("Pdh.dll", SetLastError = true)]
		private static extern int PdhCollectQueryData(IntPtr query);

		// Token: 0x06002424 RID: 9252
		[DllImport("Pdh.dll", SetLastError = true)]
		private static extern int PdhGetFormattedCounterValue(IntPtr counter, uint format, out uint type, out WindowsPerformanceDiagnostics.PDH_FMT_COUNTERVALUE value);

		// Token: 0x06002425 RID: 9253
		[DllImport("Pdh.dll", SetLastError = true)]
		private static extern int PdhCloseQuery(IntPtr query);

		// Token: 0x06002426 RID: 9254
		[DllImport("kernel32.dll")]
		private static extern IntPtr GetCurrentThread();

		// Token: 0x06002427 RID: 9255
		[DllImport("kernel32.dll")]
		private static extern bool SetThreadAffinityMask(IntPtr hThread, uint dwThreadAffinityMask);

		// Token: 0x06002428 RID: 9256
		[DllImport("kernel32.dll")]
		private static extern uint SetThreadIdealProcessor(IntPtr hThread, uint dwIdealProcessor);

		// Token: 0x06002429 RID: 9257 RVA: 0x0054F058 File Offset: 0x0054D258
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

		// Token: 0x0600242A RID: 9258 RVA: 0x0054F130 File Offset: 0x0054D330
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

		// Token: 0x0600242B RID: 9259 RVA: 0x0054F1D8 File Offset: 0x0054D3D8
		public static void SetCore0Affinity(bool pin)
		{
			WindowsPerformanceDiagnostics.SetThreadAffinityMask(WindowsPerformanceDiagnostics.GetCurrentThread(), pin ? 1U : uint.MaxValue);
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x0054F1EC File Offset: 0x0054D3EC
		private static string GetMainThreadCounterIdentifier()
		{
			return string.Format("\\Thread({0}/0{1})", WindowsPerformanceDiagnostics.ProcessName, (WindowsPerformanceDiagnostics.ProcessCopyNumber == 0) ? "" : ("#" + WindowsPerformanceDiagnostics.ProcessCopyNumber));
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x0054F21F File Offset: 0x0054D41F
		private static bool AddCounter(string name, ref IntPtr handle)
		{
			if (handle != IntPtr.Zero)
			{
				WindowsPerformanceDiagnostics.PdhRemoveCounter(handle);
			}
			return WindowsPerformanceDiagnostics.PdhAddCounter(WindowsPerformanceDiagnostics.queryHandle, name, IntPtr.Zero, out handle) != 0;
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x0054F24C File Offset: 0x0054D44C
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

		// Token: 0x0600242F RID: 9263 RVA: 0x0054F280 File Offset: 0x0054D480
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

		// Token: 0x06002430 RID: 9264 RVA: 0x0054F2B8 File Offset: 0x0054D4B8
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

		// Token: 0x06002431 RID: 9265 RVA: 0x0054F428 File Offset: 0x0054D628
		private static void LowPassUpdate(ref double? filtered, double? newValue, float rate)
		{
			if (filtered == null || newValue == null)
			{
				filtered = newValue;
				return;
			}
			filtered = filtered * (double)(1f - rate) + newValue * (double)rate;
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x0054F4E4 File Offset: 0x0054D6E4
		private static void RecreateCoreCounters()
		{
			string str = (WindowsPerformanceDiagnostics.MonitoringCoreNumber < 0) ? "_Total" : WindowsPerformanceDiagnostics.MonitoringCoreNumber.ToString();
			WindowsPerformanceDiagnostics.AddCounter("\\Processor Information(0," + str + ")\\% Processor Performance", ref WindowsPerformanceDiagnostics.processorPerformanceHandle);
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x0054F526 File Offset: 0x0054D726
		private static void RecreateThreadCounters()
		{
			WindowsPerformanceDiagnostics.AddCounter(WindowsPerformanceDiagnostics.GetMainThreadCounterIdentifier() + "\\% Processor Time", ref WindowsPerformanceDiagnostics.threadProcessorTimeHandle);
			WindowsPerformanceDiagnostics.AddCounter(WindowsPerformanceDiagnostics.GetMainThreadCounterIdentifier() + "\\ID Process", ref WindowsPerformanceDiagnostics.threadProcessIdHandle);
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x0054F55C File Offset: 0x0054D75C
		public static WindowsPerformanceDiagnostics.DisplayData GetDisplayData()
		{
			WindowsPerformanceDiagnostics._displayData.RefreshRate = WindowsPerformanceDiagnostics.QueryRefreshRate();
			if (DetailedFPS.NonRepeatedFrameCount % 60U == 0U)
			{
				WindowsPerformanceDiagnostics.QuerySystemSettings();
			}
			return WindowsPerformanceDiagnostics._displayData;
		}

		// Token: 0x06002435 RID: 9269
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref WindowsPerformanceDiagnostics.DEVMODE devMode);

		// Token: 0x06002436 RID: 9270 RVA: 0x0054F584 File Offset: 0x0054D784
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

		// Token: 0x06002437 RID: 9271 RVA: 0x0054F5F0 File Offset: 0x0054D7F0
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

		// Token: 0x06002438 RID: 9272 RVA: 0x0054F66C File Offset: 0x0054D86C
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

		// Token: 0x04001DED RID: 7661
		private static readonly uint PDH_FMT_DOUBLE = 512U;

		// Token: 0x04001DEE RID: 7662
		private static Thread _monitorThread;

		// Token: 0x04001DEF RID: 7663
		private static object _lock = new object();

		// Token: 0x04001DF0 RID: 7664
		private static WindowsPerformanceDiagnostics.Data _data;

		// Token: 0x04001DF1 RID: 7665
		private static readonly float ContentionPerfDropThreshold = 0.8f;

		// Token: 0x04001DF2 RID: 7666
		private static readonly int ConsecutiveContentionChecksBeforeUnpin = 20;

		// Token: 0x04001DF3 RID: 7667
		private static int _unpinHintCount = 0;

		// Token: 0x04001DF4 RID: 7668
		private static IntPtr queryHandle = IntPtr.Zero;

		// Token: 0x04001DF5 RID: 7669
		private static IntPtr processorPerformanceHandle = IntPtr.Zero;

		// Token: 0x04001DF6 RID: 7670
		private static IntPtr processorQueueLengthHandle = IntPtr.Zero;

		// Token: 0x04001DF7 RID: 7671
		private static IntPtr threadProcessorTimeHandle = IntPtr.Zero;

		// Token: 0x04001DF8 RID: 7672
		private static IntPtr threadProcessIdHandle = IntPtr.Zero;

		// Token: 0x04001DF9 RID: 7673
		private static readonly string ProcessName = Process.GetCurrentProcess().ProcessName;

		// Token: 0x04001DFA RID: 7674
		private static readonly int PID = Process.GetCurrentProcess().Id;

		// Token: 0x04001DFB RID: 7675
		private static int ProcessCopyNumber = 0;

		// Token: 0x04001DFC RID: 7676
		private static int MonitoringCoreNumber = 0;

		// Token: 0x04001DFD RID: 7677
		private static WindowsPerformanceDiagnostics.DisplayData _displayData;

		// Token: 0x04001DFE RID: 7678
		private const int ENUM_CURRENT_SETTINGS = -1;

		// Token: 0x020002CD RID: 717
		public struct Data
		{
			// Token: 0x04001DFF RID: 7679
			public double? ProcessorThrottlePercent;

			// Token: 0x04001E00 RID: 7680
			public double? MainThreadCPUPercent;

			// Token: 0x04001E01 RID: 7681
			public double ExpectedCPUPercent;

			// Token: 0x04001E02 RID: 7682
			public long? ContentionQueueLength;

			// Token: 0x04001E03 RID: 7683
			public int CurrentProcessor;

			// Token: 0x04001E04 RID: 7684
			public bool PinnedToProcessor;

			// Token: 0x04001E05 RID: 7685
			public bool RecommendUnpinning;
		}

		// Token: 0x020002CE RID: 718
		private struct PDH_FMT_COUNTERVALUE
		{
			// Token: 0x04001E06 RID: 7686
			public int CStatus;

			// Token: 0x04001E07 RID: 7687
			public double doubleValue;
		}

		// Token: 0x020002CF RID: 719
		public struct DisplayData
		{
			// Token: 0x04001E08 RID: 7688
			public int? RefreshRate;

			// Token: 0x04001E09 RID: 7689
			public bool? VRREnabled;

			// Token: 0x04001E0A RID: 7690
			public bool? MPOEnabled;

			// Token: 0x04001E0B RID: 7691
			public bool? HagsEnabled;

			// Token: 0x04001E0C RID: 7692
			public bool? WindowedGameOptimizationsEnabled;
		}

		// Token: 0x020002D0 RID: 720
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		private struct DEVMODE
		{
			// Token: 0x04001E0D RID: 7693
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmDeviceName;

			// Token: 0x04001E0E RID: 7694
			public short dmSpecVersion;

			// Token: 0x04001E0F RID: 7695
			public short dmDriverVersion;

			// Token: 0x04001E10 RID: 7696
			public short dmSize;

			// Token: 0x04001E11 RID: 7697
			public short dmDriverExtra;

			// Token: 0x04001E12 RID: 7698
			public int dmFields;

			// Token: 0x04001E13 RID: 7699
			public int dmPositionX;

			// Token: 0x04001E14 RID: 7700
			public int dmPositionY;

			// Token: 0x04001E15 RID: 7701
			public int dmDisplayOrientation;

			// Token: 0x04001E16 RID: 7702
			public int dmDisplayFixedOutput;

			// Token: 0x04001E17 RID: 7703
			public short dmColor;

			// Token: 0x04001E18 RID: 7704
			public short dmDuplex;

			// Token: 0x04001E19 RID: 7705
			public short dmYResolution;

			// Token: 0x04001E1A RID: 7706
			public short dmTTOption;

			// Token: 0x04001E1B RID: 7707
			public short dmCollate;

			// Token: 0x04001E1C RID: 7708
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmFormName;

			// Token: 0x04001E1D RID: 7709
			public short dmLogPixels;

			// Token: 0x04001E1E RID: 7710
			public int dmBitsPerPel;

			// Token: 0x04001E1F RID: 7711
			public int dmPelsWidth;

			// Token: 0x04001E20 RID: 7712
			public int dmPelsHeight;

			// Token: 0x04001E21 RID: 7713
			public int dmDisplayFlags;

			// Token: 0x04001E22 RID: 7714
			public int dmDisplayFrequency;

			// Token: 0x04001E23 RID: 7715
			public int dmICMMethod;

			// Token: 0x04001E24 RID: 7716
			public int dmICMIntent;

			// Token: 0x04001E25 RID: 7717
			public int dmMediaType;

			// Token: 0x04001E26 RID: 7718
			public int dmDitherType;

			// Token: 0x04001E27 RID: 7719
			public int dmReserved1;

			// Token: 0x04001E28 RID: 7720
			public int dmReserved2;

			// Token: 0x04001E29 RID: 7721
			public int dmPanningWidth;

			// Token: 0x04001E2A RID: 7722
			public int dmPanningHeight;
		}
	}
}
