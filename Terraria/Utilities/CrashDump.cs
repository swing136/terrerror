using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using ReLogic.OS;

namespace Terraria.Utilities
{
	// Token: 0x02000217 RID: 535
	public static class CrashDump
	{
		// Token: 0x06001F40 RID: 8000 RVA: 0x0052F1A5 File Offset: 0x0052D3A5
		public static bool WriteException(CrashDump.Options options, string outputDirectory = ".")
		{
			return CrashDump.Write(options, CrashDump.ExceptionInfo.Present, outputDirectory);
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x0052F1AF File Offset: 0x0052D3AF
		public static bool Write(CrashDump.Options options, string outputDirectory = ".")
		{
			return CrashDump.Write(options, CrashDump.ExceptionInfo.None, outputDirectory);
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x0052F1BC File Offset: 0x0052D3BC
		private static string CreateDumpName()
		{
			DateTime dateTime = DateTime.Now.ToLocalTime();
			return string.Format("{0}_{1}_{2}_{3}.dmp", new object[]
			{
				Main.dedServ ? "TerrariaServer" : "Terraria",
				Main.versionNumber,
				dateTime.ToString("MM-dd-yy_HH-mm-ss-ffff", CultureInfo.InvariantCulture),
				Thread.CurrentThread.ManagedThreadId
			});
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x0052F22C File Offset: 0x0052D42C
		private static bool Write(CrashDump.Options options, CrashDump.ExceptionInfo exceptionInfo, string outputDirectory)
		{
			if (!Platform.IsWindows)
			{
				return false;
			}
			string path = Path.Combine(outputDirectory, CrashDump.CreateDumpName());
			if (!Utils.TryCreatingDirectory(outputDirectory))
			{
				return false;
			}
			bool result;
			using (FileStream fileStream = File.Create(path))
			{
				result = CrashDump.Write(fileStream.SafeFileHandle, options, exceptionInfo);
			}
			return result;
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x0052F28C File Offset: 0x0052D48C
		private static bool Write(SafeHandle fileHandle, CrashDump.Options options, CrashDump.ExceptionInfo exceptionInfo)
		{
			if (!Platform.IsWindows)
			{
				return false;
			}
			Process currentProcess = Process.GetCurrentProcess();
			IntPtr handle = currentProcess.Handle;
			uint id = (uint)currentProcess.Id;
			CrashDump.MiniDumpExceptionInformation miniDumpExceptionInformation;
			miniDumpExceptionInformation.ThreadId = CrashDump.GetCurrentThreadId();
			miniDumpExceptionInformation.ClientPointers = false;
			miniDumpExceptionInformation.ExceptionPointers = IntPtr.Zero;
			if (exceptionInfo == CrashDump.ExceptionInfo.Present)
			{
				miniDumpExceptionInformation.ExceptionPointers = Marshal.GetExceptionPointers();
			}
			bool result;
			if (miniDumpExceptionInformation.ExceptionPointers == IntPtr.Zero)
			{
				result = CrashDump.MiniDumpWriteDump(handle, id, fileHandle, (uint)options, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			}
			else
			{
				result = CrashDump.MiniDumpWriteDump(handle, id, fileHandle, (uint)options, ref miniDumpExceptionInformation, IntPtr.Zero, IntPtr.Zero);
			}
			return result;
		}

		// Token: 0x06001F45 RID: 8005
		[DllImport("dbghelp.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		private static extern bool MiniDumpWriteDump(IntPtr hProcess, uint processId, SafeHandle hFile, uint dumpType, ref CrashDump.MiniDumpExceptionInformation expParam, IntPtr userStreamParam, IntPtr callbackParam);

		// Token: 0x06001F46 RID: 8006
		[DllImport("dbghelp.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		private static extern bool MiniDumpWriteDump(IntPtr hProcess, uint processId, SafeHandle hFile, uint dumpType, IntPtr expParam, IntPtr userStreamParam, IntPtr callbackParam);

		// Token: 0x06001F47 RID: 8007
		[DllImport("kernel32.dll", ExactSpelling = true)]
		private static extern uint GetCurrentThreadId();

		// Token: 0x02000218 RID: 536
		[Flags]
		public enum Options : uint
		{
			// Token: 0x04001969 RID: 6505
			Normal = 0U,
			// Token: 0x0400196A RID: 6506
			WithDataSegs = 1U,
			// Token: 0x0400196B RID: 6507
			WithFullMemory = 2U,
			// Token: 0x0400196C RID: 6508
			WithHandleData = 4U,
			// Token: 0x0400196D RID: 6509
			FilterMemory = 8U,
			// Token: 0x0400196E RID: 6510
			ScanMemory = 16U,
			// Token: 0x0400196F RID: 6511
			WithUnloadedModules = 32U,
			// Token: 0x04001970 RID: 6512
			WithIndirectlyReferencedMemory = 64U,
			// Token: 0x04001971 RID: 6513
			FilterModulePaths = 128U,
			// Token: 0x04001972 RID: 6514
			WithProcessThreadData = 256U,
			// Token: 0x04001973 RID: 6515
			WithPrivateReadWriteMemory = 512U,
			// Token: 0x04001974 RID: 6516
			WithoutOptionalData = 1024U,
			// Token: 0x04001975 RID: 6517
			WithFullMemoryInfo = 2048U,
			// Token: 0x04001976 RID: 6518
			WithThreadInfo = 4096U,
			// Token: 0x04001977 RID: 6519
			WithCodeSegs = 8192U,
			// Token: 0x04001978 RID: 6520
			WithoutAuxiliaryState = 16384U,
			// Token: 0x04001979 RID: 6521
			WithFullAuxiliaryState = 32768U,
			// Token: 0x0400197A RID: 6522
			WithPrivateWriteCopyMemory = 65536U,
			// Token: 0x0400197B RID: 6523
			IgnoreInaccessibleMemory = 131072U,
			// Token: 0x0400197C RID: 6524
			ValidTypeFlags = 262143U
		}

		// Token: 0x02000219 RID: 537
		private enum ExceptionInfo
		{
			// Token: 0x0400197E RID: 6526
			None,
			// Token: 0x0400197F RID: 6527
			Present
		}

		// Token: 0x0200021A RID: 538
		[StructLayout(LayoutKind.Sequential, Pack = 4)]
		private struct MiniDumpExceptionInformation
		{
			// Token: 0x04001980 RID: 6528
			public uint ThreadId;

			// Token: 0x04001981 RID: 6529
			public IntPtr ExceptionPointers;

			// Token: 0x04001982 RID: 6530
			[MarshalAs(UnmanagedType.Bool)]
			public bool ClientPointers;
		}
	}
}
