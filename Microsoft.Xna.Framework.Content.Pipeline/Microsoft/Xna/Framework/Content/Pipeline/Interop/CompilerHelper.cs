using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000015 RID: 21
	internal class CompilerHelper
	{
		// Token: 0x0600008F RID: 143 RVA: 0x00002230 File Offset: 0x00001630
		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool CompileEffectFromSourceForXBox(string effectSource, CompilerMacro[] preprocessorDefines, CompilerIncludeHandler includeHandler, CompilerOptions options, out byte[] pEffectCode, out string pErrorsAndWarnings)
		{
			<Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.?A0x14f28c93.ImportCompilerMethods();
			void* ptr = null;
			void* ptr2 = null;
			void* ptr3 = null;
			uint num = 0;
			uint num2 = 0;
			byte result;
			try
			{
				string text = <Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.GetEffectCompilerForXboxFromSource(effectSource, preprocessorDefines, includeHandler, options, &ptr);
				pErrorsAndWarnings = text;
				if (!string.IsNullOrEmpty(text) && pErrorsAndWarnings.Contains("error"))
				{
					pEffectCode = null;
					result = 0;
				}
				else
				{
					int num3 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.Void**,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)*,System.Void**,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)*), ptr, options, ref ptr2, ref num, ref ptr3, ref num2, <Module>.?A0x14f28c93.CompileEffectForXbox);
					ID3DXBuffer* ptr4 = null;
					ID3DXBuffer* ptr5 = null;
					if (num > 0)
					{
						num3 = <Module>.D3DXCreateBuffer(num, &ptr4);
						if (num3 >= 0)
						{
							void* ptr6 = ptr2;
							ID3DXBuffer* ptr7 = ptr4;
							object obj = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr7, *(*(int*)ptr7 + 12));
							ID3DXBuffer* ptr8 = ptr4;
							object obj2 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*,System.Void*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)), ptr6, obj, calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr8, *(*(int*)ptr8 + 16)), <Module>.?A0x14f28c93.FillXboxBuffer);
						}
					}
					if (num2 > 0)
					{
						num3 = <Module>.D3DXCreateBuffer(num2, &ptr5);
						if (num3 >= 0)
						{
							void* ptr9 = ptr3;
							ID3DXBuffer* ptr10 = ptr5;
							object obj3 = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr10, *(*(int*)ptr10 + 12));
							ID3DXBuffer* ptr11 = ptr5;
							object obj4 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*,System.Void*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)), ptr9, obj3, calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr11, *(*(int*)ptr11 + 16)), <Module>.?A0x14f28c93.FillXboxBuffer);
						}
					}
					pEffectCode = CompilerHelper.GetShaderArrayFromD3DXBuffer(ptr4);
					string text2 = pErrorsAndWarnings + CompilerHelper.GetErrorStringFromD3DXBuffer(ptr5, num3);
					pErrorsAndWarnings = text2;
					result = (CompilerHelper.GetCompilationSuccessful(text2) ? 1 : 0);
				}
			}
			finally
			{
				object obj5 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*), ptr, <Module>.?A0x14f28c93.ReleaseCompiler);
			}
			return result != 0;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00001E0C File Offset: 0x0000120C
		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool CompileEffectFromSourceForWindows(string effectSource, CompilerMacro[] preprocessorDefines, CompilerIncludeHandler includeHandler, CompilerOptions options, out byte[] pEffectCode, out string pErrorsAndWarnings)
		{
			ID3DXEffectCompiler* ptr = null;
			ID3DXBuffer* pBuffer = null;
			ID3DXBuffer* pBuffer2 = null;
			byte result;
			try
			{
				string text = <Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.GetEffectCompilerForWindowsFromSource(effectSource, preprocessorDefines, includeHandler, options, &ptr);
				pErrorsAndWarnings = text;
				if (!string.IsNullOrEmpty(text) && pErrorsAndWarnings.Contains("error"))
				{
					pEffectCode = null;
					result = 0;
				}
				else
				{
					int hr = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),ID3DXBuffer**,ID3DXBuffer**), ptr, options, ref pBuffer, ref pBuffer2, *(*(int*)ptr + 236));
					pEffectCode = CompilerHelper.GetShaderArrayFromD3DXBuffer(pBuffer);
					string text2 = pErrorsAndWarnings + CompilerHelper.GetErrorStringFromD3DXBuffer(pBuffer2, hr);
					pErrorsAndWarnings = text2;
					result = (CompilerHelper.GetCompilationSuccessful(text2) ? 1 : 0);
				}
			}
			finally
			{
				if (ptr != null)
				{
					ID3DXEffectCompiler* ptr2 = ptr;
					object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr2, *(*(int*)ptr2 + 8));
					ptr = null;
				}
			}
			return result != 0;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000177C File Offset: 0x00000B7C
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool GetCompilationSuccessful(string pString)
		{
			if (string.IsNullOrEmpty(pString))
			{
				return true;
			}
			int num;
			if (!pString.Contains("error") && !pString.Contains("failed"))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00001B38 File Offset: 0x00000F38
		public unsafe static string GetErrorStringFromD3DXBuffer(ID3DXBuffer* pBuffer, int hr)
		{
			string result;
			try
			{
				string text = string.Empty;
				if (pBuffer != null && calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), pBuffer, *(*(int*)pBuffer + 16)) > 0)
				{
					IntPtr ptr = (IntPtr)calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), pBuffer, *(*(int*)pBuffer + 12));
					text = Marshal.PtrToStringAnsi(ptr);
				}
				if (hr < 0 && string.IsNullOrEmpty(text))
				{
					throw ExceptionHelper.GetExceptionFromResult(hr);
				}
				result = text.Replace(CompilerHelper.BadErrorString, string.Empty);
			}
			finally
			{
				if (pBuffer != null)
				{
					object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), pBuffer, *(*(int*)pBuffer + 8));
				}
			}
			return result;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000017BC File Offset: 0x00000BBC
		public unsafe static byte[] GetShaderArrayFromD3DXBuffer(ID3DXBuffer* pBuffer)
		{
			byte[] array = null;
			byte[] result;
			try
			{
				if (pBuffer != null)
				{
					uint num = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), pBuffer, *(*(int*)pBuffer + 16));
					if ((num & 3) != null)
					{
						throw new InvalidOperationException();
					}
					array = new byte[num];
					ref void void& = ref array[0];
					try
					{
						<Module>.memcpy_s(ref void&, num, calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), pBuffer, *(*(int*)pBuffer + 12)), num);
					}
					catch
					{
						throw;
					}
				}
				result = array;
			}
			finally
			{
				if (pBuffer != null)
				{
					object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), pBuffer, *(*(int*)pBuffer + 8));
				}
			}
			return result;
		}

		// Token: 0x0400007B RID: 123
		public static readonly string BadErrorString = "Please send your HLSL code to xboxds@xbox.com.";
	}
}
