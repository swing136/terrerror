using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000080 RID: 128
	internal static class UnsafeNativeMethods
	{
		// Token: 0x02000081 RID: 129
		public static class AudioHelper
		{
			// Token: 0x1700013B RID: 315
			// (get) Token: 0x06000234 RID: 564 RVA: 0x0000F6D8 File Offset: 0x0000EAD8
			private static string AudioHelperPath
			{
				get
				{
					string text = Environment.GetEnvironmentVariable("XNAGSv4");
					if (string.IsNullOrEmpty(text))
					{
						text = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\XNA\\Game Studio\\v4.0", "InstallPath", string.Empty);
					}
					if (string.IsNullOrEmpty(text))
					{
						text = string.Empty;
					}
					else
					{
						text = Path.Combine(text, UnsafeNativeMethods.AudioHelper.audioHelperDirectory);
					}
					return Path.Combine(text, UnsafeNativeMethods.AudioHelper.audioHelperName);
				}
			}

			// Token: 0x06000235 RID: 565 RVA: 0x0000F73C File Offset: 0x0000EB3C
			internal static void LoadAudioHelper()
			{
				if (UnsafeNativeMethods.AudioHelper.handleAudioHelper == IntPtr.Zero)
				{
					UnsafeNativeMethods.AudioHelper.handleAudioHelper = UnsafeNativeMethods.AudioHelper.LoadLibrary(UnsafeNativeMethods.AudioHelper.AudioHelperPath);
				}
			}

			// Token: 0x06000236 RID: 566 RVA: 0x0000F76C File Offset: 0x0000EB6C
			internal static void FreeAudioHelper()
			{
				if (UnsafeNativeMethods.AudioHelper.handleAudioHelper != IntPtr.Zero)
				{
					UnsafeNativeMethods.AudioHelper.FreeLibrary(UnsafeNativeMethods.AudioHelper.handleAudioHelper);
					UnsafeNativeMethods.AudioHelper.handleAudioHelper = IntPtr.Zero;
				}
			}

			// Token: 0x06000237 RID: 567
			[DllImport("Kernel32.dll", CharSet = CharSet.Auto)]
			public static extern IntPtr LoadLibrary(string libraryname);

			// Token: 0x06000238 RID: 568
			[DllImport("Kernel32.dll", CharSet = CharSet.Auto)]
			public static extern uint FreeLibrary(IntPtr libraryhandle);

			// Token: 0x06000239 RID: 569
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
			public static extern uint OpenAudioFile(int type, string filename, ref IntPtr handle);

			// Token: 0x0600023A RID: 570
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint CloseAudioFile(IntPtr handle);

			// Token: 0x0600023B RID: 571
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
			public static extern uint ConvertFormat(IntPtr handle, int format, int quality, string targetFileName);

			// Token: 0x0600023C RID: 572
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "GetAudioFormatSize")]
			public static extern uint GetFormatSize(IntPtr handle, ref int formatSize);

			// Token: 0x0600023D RID: 573
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "GetAudioFormat")]
			public static extern uint GetFormat(IntPtr handle, byte[] formatBuffer, int bufferSize);

			// Token: 0x0600023E RID: 574
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint GetDataSize(IntPtr handle, ref int bufferSize);

			// Token: 0x0600023F RID: 575
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint GetDuration(IntPtr handle, ref int duration);

			// Token: 0x06000240 RID: 576
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint GetData(IntPtr handle, byte[] dataBuffer, int bufferSize);

			// Token: 0x06000241 RID: 577
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl)]
			public static extern uint GetLoopInfo(IntPtr handle, ref int loopStart, ref int loopLength);

			// Token: 0x06000242 RID: 578
			[DllImport("XnaMediaHelper_1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
			public static extern uint GetVideoFileMetadata(string filename, ref int durationInMs, ref int width, ref int height, ref int bitsPerSecond, ref float framesPerSecond);

			// Token: 0x04000175 RID: 373
			internal static IntPtr handleAudioHelper = IntPtr.Zero;

			// Token: 0x04000176 RID: 374
			private static string audioHelperName = "XnaMediaHelper_1.dll";

			// Token: 0x04000177 RID: 375
			private static string audioHelperDirectory = "Bin";
		}
	}
}
