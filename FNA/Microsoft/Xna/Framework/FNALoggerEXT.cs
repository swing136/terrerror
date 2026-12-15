using System;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using ObjCRuntime;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000017 RID: 23
	public static class FNALoggerEXT
	{
		// Token: 0x06000AB3 RID: 2739 RVA: 0x00009EC8 File Offset: 0x000080C8
		internal static void Initialize()
		{
			if (FNALoggerEXT.LogInfo == null)
			{
				FNALoggerEXT.LogInfo = new Action<string>(Console.WriteLine);
			}
			if (FNALoggerEXT.LogWarn == null)
			{
				FNALoggerEXT.LogWarn = new Action<string>(Console.WriteLine);
			}
			if (FNALoggerEXT.LogError == null)
			{
				FNALoggerEXT.LogError = new Action<string>(Console.WriteLine);
			}
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00009F20 File Offset: 0x00008120
		internal static void HookFNA3D()
		{
			try
			{
				FNA3D.FNA3D_HookLogFunctions(FNALoggerEXT.LogInfoFunc, FNALoggerEXT.LogWarnFunc, FNALoggerEXT.LogErrorFunc);
			}
			catch (DllNotFoundException)
			{
			}
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00009F58 File Offset: 0x00008158
		[MonoPInvokeCallback(typeof(FNA3D.FNA3D_LogFunc))]
		private static void FNA3DLogInfo(IntPtr msg)
		{
			FNALoggerEXT.LogInfo(FNALoggerEXT.UTF8_ToManaged(msg));
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00009F6A File Offset: 0x0000816A
		[MonoPInvokeCallback(typeof(FNA3D.FNA3D_LogFunc))]
		private static void FNA3DLogWarn(IntPtr msg)
		{
			FNALoggerEXT.LogWarn(FNALoggerEXT.UTF8_ToManaged(msg));
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00009F7C File Offset: 0x0000817C
		[MonoPInvokeCallback(typeof(FNA3D.FNA3D_LogFunc))]
		private static void FNA3DLogError(IntPtr msg)
		{
			string text = FNALoggerEXT.UTF8_ToManaged(msg);
			FNALoggerEXT.LogError(text);
			throw new InvalidOperationException(text);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00009FA4 File Offset: 0x000081A4
		private unsafe static string UTF8_ToManaged(IntPtr s)
		{
			byte* ptr = (byte*)((void*)s);
			while (*ptr != 0)
			{
				ptr++;
			}
			int num = (int)((long)((byte*)ptr - (byte*)((void*)s)));
			if (num == 0)
			{
				return string.Empty;
			}
			char* ptr2 = stackalloc char[checked(unchecked((UIntPtr)num) * 2)];
			int chars = Encoding.UTF8.GetChars((byte*)((void*)s), num, ptr2, num);
			return new string(ptr2, 0, chars);
		}

		// Token: 0x040004C6 RID: 1222
		public static Action<string> LogInfo;

		// Token: 0x040004C7 RID: 1223
		public static Action<string> LogWarn;

		// Token: 0x040004C8 RID: 1224
		public static Action<string> LogError;

		// Token: 0x040004C9 RID: 1225
		private static FNA3D.FNA3D_LogFunc LogInfoFunc = new FNA3D.FNA3D_LogFunc(FNALoggerEXT.FNA3DLogInfo);

		// Token: 0x040004CA RID: 1226
		private static FNA3D.FNA3D_LogFunc LogWarnFunc = new FNA3D.FNA3D_LogFunc(FNALoggerEXT.FNA3DLogWarn);

		// Token: 0x040004CB RID: 1227
		private static FNA3D.FNA3D_LogFunc LogErrorFunc = new FNA3D.FNA3D_LogFunc(FNALoggerEXT.FNA3DLogError);
	}
}
