using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using ReLogic.OS;

namespace Terraria.Utilities
{
	// Token: 0x0200019A RID: 410
	public static class CrashDump
	{
		// Token: 0x06001A4E RID: 6734 RVA: 0x004F851D File Offset: 0x004F671D
		public static bool WriteException(CrashDump.Options options, string outputDirectory = ".")
		{
			return CrashDump.Write(options, CrashDump.ExceptionInfo.Present, outputDirectory);
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x004F8527 File Offset: 0x004F6727
		public static bool Write(CrashDump.Options options, string outputDirectory = ".")
		{
			return CrashDump.Write(options, CrashDump.ExceptionInfo.None, outputDirectory);
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x004F8534 File Offset: 0x004F6734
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

		// Token: 0x06001A51 RID: 6737 RVA: 0x004F85A4 File Offset: 0x004F67A4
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

		// Token: 0x06001A52 RID: 6738 RVA: 0x004F8604 File Offset: 0x004F6804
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

		// Token: 0x06001A53 RID: 6739
		[DllImport("dbghelp.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		private static extern bool MiniDumpWriteDump(IntPtr hProcess, uint processId, SafeHandle hFile, uint dumpType, ref CrashDump.MiniDumpExceptionInformation expParam, IntPtr userStreamParam, IntPtr callbackParam);

		// Token: 0x06001A54 RID: 6740
		[DllImport("dbghelp.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		private static extern bool MiniDumpWriteDump(IntPtr hProcess, uint processId, SafeHandle hFile, uint dumpType, IntPtr expParam, IntPtr userStreamParam, IntPtr callbackParam);

		// Token: 0x06001A55 RID: 6741
		[DllImport("kernel32.dll", ExactSpelling = true)]
		private static extern uint GetCurrentThreadId();

		// Token: 0x0200019B RID: 411
		[Flags]
		public enum Options : uint
		{
			// Token: 0x0400162E RID: 5678
			Normal = 0U,
			// Token: 0x0400162F RID: 5679
			WithDataSegs = 1U,
			// Token: 0x04001630 RID: 5680
			WithFullMemory = 2U,
			// Token: 0x04001631 RID: 5681
			WithHandleData = 4U,
			// Token: 0x04001632 RID: 5682
			FilterMemory = 8U,
			// Token: 0x04001633 RID: 5683
			ScanMemory = 16U,
			// Token: 0x04001634 RID: 5684
			WithUnloadedModules = 32U,
			// Token: 0x04001635 RID: 5685
			WithIndirectlyReferencedMemory = 64U,
			// Token: 0x04001636 RID: 5686
			FilterModulePaths = 128U,
			// Token: 0x04001637 RID: 5687
			WithProcessThreadData = 256U,
			// Token: 0x04001638 RID: 5688
			WithPrivateReadWriteMemory = 512U,
			// Token: 0x04001639 RID: 5689
			WithoutOptionalData = 1024U,
			// Token: 0x0400163A RID: 5690
			WithFullMemoryInfo = 2048U,
			// Token: 0x0400163B RID: 5691
			WithThreadInfo = 4096U,
			// Token: 0x0400163C RID: 5692
			WithCodeSegs = 8192U,
			// Token: 0x0400163D RID: 5693
			WithoutAuxiliaryState = 16384U,
			// Token: 0x0400163E RID: 5694
			WithFullAuxiliaryState = 32768U,
			// Token: 0x0400163F RID: 5695
			WithPrivateWriteCopyMemory = 65536U,
			// Token: 0x04001640 RID: 5696
			IgnoreInaccessibleMemory = 131072U,
			// Token: 0x04001641 RID: 5697
			ValidTypeFlags = 262143U
		}

		// Token: 0x0200019C RID: 412
		private enum ExceptionInfo
		{
			// Token: 0x04001643 RID: 5699
			None,
			// Token: 0x04001644 RID: 5700
			Present
		}

		// Token: 0x0200019D RID: 413
		[StructLayout(LayoutKind.Sequential, Pack = 4)]
		private struct MiniDumpExceptionInformation
		{
			// Token: 0x04001645 RID: 5701
			public uint ThreadId;

			// Token: 0x04001646 RID: 5702
			public IntPtr ExceptionPointers;

			// Token: 0x04001647 RID: 5703
			[MarshalAs(UnmanagedType.Bool)]
			public bool ClientPointers;
		}
	}
}
