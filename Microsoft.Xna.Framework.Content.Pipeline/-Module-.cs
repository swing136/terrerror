using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Microsoft.Win32;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Interop;
using Microsoft.Xna.Framework.Graphics;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x00001C04 File Offset: 0x00001004
	internal unsafe static WindowsD3DXIncludeWrapper* {ctor}(WindowsD3DXIncludeWrapper* A_0, CompilerIncludeHandler pInclude)
	{
		*A_0 = ref <Module>.??_7WindowsD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@6B@;
		WindowsD3DXIncludeWrapper* ptr = A_0 + 4;
		*ptr = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		try
		{
			if (pInclude != null)
			{
				gcroot<Microsoft::Xna::Framework::Content::Pipeline::Interop::CompilerIncludeHandler\u0020^>* ptr2 = ptr;
				IntPtr value = new IntPtr(*ptr2);
				((GCHandle)value).Target = pInclude;
			}
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(gcroot<Microsoft::Xna::Framework::Content::Pipeline::Interop::CompilerIncludeHandler\u0020^>.{dtor}), A_0 + 4);
			throw;
		}
		return A_0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00001CBC File Offset: 0x000010BC
	internal unsafe static int Open(WindowsD3DXIncludeWrapper* A_0, _D3DXINCLUDE_TYPE __unnamed000, sbyte* pFileName, void* __unnamed002, void** ppData, uint* pBytes)
	{
		IntPtr value = new IntPtr(*(A_0 + 4));
		return ((GCHandle)value).Target.OpenInternal(pFileName, ppData, pBytes);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00001C88 File Offset: 0x00001088
	internal unsafe static int Close(WindowsD3DXIncludeWrapper* A_0, void* pData)
	{
		if (pData != null)
		{
			<Module>.delete((void*)pData);
		}
		return 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00001D0C File Offset: 0x0000110C
	internal unsafe static string GetEffectCompilerForWindowsFromSource(string effectSource, CompilerMacro[] preprocessorDefines, CompilerIncludeHandler includeHandler, CompilerOptions options, ID3DXEffectCompiler** ppCompiler)
	{
		_D3DXMACRO* ptr = null;
		uint dwCount = 0;
		sbyte* ptr2;
		if (effectSource != null)
		{
			ptr2 = (sbyte*)Marshal.StringToHGlobalAnsi(effectSource).ToPointer();
		}
		else
		{
			ptr2 = null;
		}
		sbyte* ptr3 = (sbyte*)ptr2;
		sbyte* ptr4 = ptr2;
		if (*(sbyte*)ptr2 != 0)
		{
			do
			{
				ptr4 += 1 / sizeof(sbyte);
			}
			while (*(sbyte*)ptr4 != 0);
		}
		uint num = ptr4 - ptr2 + 1;
		ID3DXBuffer* pBuffer = null;
		string result;
		try
		{
			CompilerMacro.AllocateNative(&ptr, &dwCount, preprocessorDefines);
			WindowsD3DXIncludeWrapper windowsD3DXIncludeWrapper;
			<Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.WindowsD3DXIncludeWrapper.{ctor}(ref windowsD3DXIncludeWrapper, includeHandler);
			string errorStringFromD3DXBuffer;
			try
			{
				WindowsD3DXIncludeWrapper* ptr5 = ref (includeHandler != null) ? ref windowsD3DXIncludeWrapper : 0;
				int hr = <Module>.D3DXCreateEffectCompiler((sbyte*)ptr2, num, (_D3DXMACRO*)ptr, (ID3DXInclude*)ptr5, options | (CompilerOptions)131072, ppCompiler, &pBuffer);
				errorStringFromD3DXBuffer = CompilerHelper.GetErrorStringFromD3DXBuffer(pBuffer, hr);
			}
			catch
			{
				<Module>.___CxxCallUnwindDtor(ldftn(Microsoft.Xna.Framework.Content.Pipeline.Interop.WindowsD3DXIncludeWrapper.{dtor}), (void*)(&windowsD3DXIncludeWrapper));
				throw;
			}
			<Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.WindowsD3DXIncludeWrapper.{dtor}(ref windowsD3DXIncludeWrapper);
			result = errorStringFromD3DXBuffer;
		}
		finally
		{
			if (ptr3 != null)
			{
				Marshal.FreeHGlobal((IntPtr)((void*)ptr3));
			}
			CompilerMacro.FreeNative(ptr, dwCount);
		}
		return result;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0000204C File Offset: 0x0000144C
	internal unsafe static void {dtor}(WindowsD3DXIncludeWrapper* A_0)
	{
		gcroot<Microsoft::Xna::Framework::Content::Pipeline::Interop::CompilerIncludeHandler\u0020^>* ptr = A_0 + 4;
		IntPtr value = new IntPtr(*ptr);
		((GCHandle)value).Free();
		*ptr = 0;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00001BD8 File Offset: 0x00000FD8
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<Microsoft::Xna::Framework::Content::Pipeline::Interop::CompilerIncludeHandler\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00001F74 File Offset: 0x00001374
	internal unsafe static XboxD3DXIncludeWrapper* {ctor}(XboxD3DXIncludeWrapper* A_0, CompilerIncludeHandler pInclude)
	{
		*A_0 = ref <Module>.??_7XboxD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@6B@;
		XboxD3DXIncludeWrapper* ptr = A_0 + 4;
		*ptr = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		try
		{
			if (pInclude != null)
			{
				gcroot<Microsoft::Xna::Framework::Content::Pipeline::Interop::CompilerIncludeHandler\u0020^>* ptr2 = ptr;
				IntPtr value = new IntPtr(*ptr2);
				((GCHandle)value).Target = pInclude;
			}
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(gcroot<Microsoft::Xna::Framework::Content::Pipeline::Interop::CompilerIncludeHandler\u0020^>.{dtor}), A_0 + 4);
			throw;
		}
		return A_0;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0000200C File Offset: 0x0000140C
	internal unsafe static int Open(XboxD3DXIncludeWrapper* A_0, uint __unnamed000, sbyte* pFileName, void** ppData, uint* pBytes)
	{
		IntPtr value = new IntPtr(*(A_0 + 4));
		return ((GCHandle)value).Target.OpenInternal(pFileName, ppData, pBytes);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00001C88 File Offset: 0x00001088
	internal unsafe static int Close(XboxD3DXIncludeWrapper* A_0, void* pData)
	{
		if (pData != null)
		{
			<Module>.delete((void*)pData);
		}
		return 0;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00001EC8 File Offset: 0x000012C8
	internal unsafe static void ImportCompilerMethods()
	{
		if (!<Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.?A0x14f28c93.gImportedCompilerMethods)
		{
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.CreateXBoxCompilerFromFileW), (sbyte*)(&<Module>.??_C@_0BM@EFGCMEEL@CreateXBoxCompilerFromFileW?$AA@));
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.CreateXBoxCompiler), (sbyte*)(&<Module>.??_C@_0BD@IDBKNCCN@CreateXBoxCompiler?$AA@));
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.CompileEffectForXbox), (sbyte*)(&<Module>.??_C@_0BF@PJGBEAAP@CompileEffectForXbox?$AA@));
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.CreateAssembleShaderFromFileForXbox), (sbyte*)(&<Module>.??_C@_0CE@OMAMDOAM@CreateAssembleShaderFromFileForX@));
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.CreateAssembleShaderFromSourceForXbox), (sbyte*)(&<Module>.??_C@_0CG@OCFLBPBG@CreateAssembleShaderFromSourceFo@));
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.CreateCompileShaderFromFileForXbox), (sbyte*)(&<Module>.??_C@_0CD@CHEBKHH@CreateCompileShaderFromFileForXb@));
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.CreateCompileShaderFromSourceForXbox), (sbyte*)(&<Module>.??_C@_0CF@BCJDLFIC@CreateCompileShaderFromSourceFor@));
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.FillXboxBuffer), (sbyte*)(&<Module>.??_C@_0P@GDOGINAB@FillXboxBuffer?$AA@));
			<Module>.ImportXnaNativeMethod((method*)(&<Module>.?A0x14f28c93.ReleaseCompiler), (sbyte*)(&<Module>.??_C@_0BA@MCFJOMCE@ReleaseCompiler?$AA@));
			<Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.?A0x14f28c93.gImportedCompilerMethods = true;
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002084 File Offset: 0x00001484
	internal unsafe static string GetEffectCompilerForXboxFromSource(string effectSource, CompilerMacro[] preprocessorDefines, CompilerIncludeHandler includeHandler, CompilerOptions options, void** ppCompiler)
	{
		_D3DXMACRO* ptr = null;
		uint dwCount = 0;
		sbyte* ptr2;
		if (effectSource != null)
		{
			ptr2 = (sbyte*)Marshal.StringToHGlobalAnsi(effectSource).ToPointer();
		}
		else
		{
			ptr2 = null;
		}
		sbyte* ptr3 = (sbyte*)ptr2;
		sbyte* ptr4 = ptr2;
		if (*(sbyte*)ptr2 != 0)
		{
			do
			{
				ptr4 += 1 / sizeof(sbyte);
			}
			while (*(sbyte*)ptr4 != 0);
		}
		uint num = ptr4 - ptr2 + 1;
		void* ptr5 = null;
		uint num2 = 0;
		string result;
		try
		{
			CompilerMacro.AllocateNative(&ptr, &dwCount, preprocessorDefines);
			XboxD3DXIncludeWrapper xboxD3DXIncludeWrapper;
			<Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.XboxD3DXIncludeWrapper.{ctor}(ref xboxD3DXIncludeWrapper, includeHandler);
			string errorStringFromD3DXBuffer;
			try
			{
				XboxD3DXIncludeWrapper* ptr6 = ref (includeHandler != null) ? ref xboxD3DXIncludeWrapper : 0;
				int hr = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.SByte modopt(System.Runtime.CompilerServices.IsSignUnspecifiedByte) modopt(System.Runtime.CompilerServices.IsConst)*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.Void*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),IXboxD3DXIncludeWrapper*,System.Void**,System.Void**,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)*), ptr2, num, ptr, options, ptr6, ppCompiler, ref ptr5, ref num2, <Module>.?A0x14f28c93.CreateXBoxCompiler);
				if (num2 <= 0)
				{
					goto IL_F2;
				}
				ID3DXBuffer* ptr7 = null;
				if (<Module>.D3DXCreateBuffer(num2, &ptr7) < 0)
				{
					goto IL_DB;
				}
				void* ptr8 = ptr5;
				ID3DXBuffer* ptr9 = ptr7;
				object obj = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr9, *(*(int*)ptr9 + 12));
				ID3DXBuffer* ptr10 = ptr7;
				object obj2 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*,System.Void*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)), ptr8, obj, calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr10, *(*(int*)ptr10 + 16)), <Module>.?A0x14f28c93.FillXboxBuffer);
				errorStringFromD3DXBuffer = CompilerHelper.GetErrorStringFromD3DXBuffer(ptr7, hr);
			}
			catch
			{
				<Module>.___CxxCallUnwindDtor(ldftn(Microsoft.Xna.Framework.Content.Pipeline.Interop.XboxD3DXIncludeWrapper.{dtor}), (void*)(&xboxD3DXIncludeWrapper));
				throw;
			}
			<Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.XboxD3DXIncludeWrapper.{dtor}(ref xboxD3DXIncludeWrapper);
			return errorStringFromD3DXBuffer;
			IL_DB:
			try
			{
				throw new InvalidOperationException();
			}
			catch
			{
				<Module>.___CxxCallUnwindDtor(ldftn(Microsoft.Xna.Framework.Content.Pipeline.Interop.XboxD3DXIncludeWrapper.{dtor}), (void*)(&xboxD3DXIncludeWrapper));
				throw;
			}
			IL_F2:
			string empty;
			try
			{
				empty = string.Empty;
			}
			catch
			{
				<Module>.___CxxCallUnwindDtor(ldftn(Microsoft.Xna.Framework.Content.Pipeline.Interop.XboxD3DXIncludeWrapper.{dtor}), (void*)(&xboxD3DXIncludeWrapper));
				throw;
			}
			<Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.XboxD3DXIncludeWrapper.{dtor}(ref xboxD3DXIncludeWrapper);
			result = empty;
		}
		finally
		{
			if (ptr3 != null)
			{
				Marshal.FreeHGlobal((IntPtr)((void*)ptr3));
			}
			CompilerMacro.FreeNative(ptr, dwCount);
		}
		return result;
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0000204C File Offset: 0x0000144C
	internal unsafe static void {dtor}(XboxD3DXIncludeWrapper* A_0)
	{
		gcroot<Microsoft::Xna::Framework::Content::Pipeline::Interop::CompilerIncludeHandler\u0020^>* ptr = A_0 + 4;
		IntPtr value = new IntPtr(*ptr);
		((GCHandle)value).Free();
		*ptr = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00009AF8 File Offset: 0x00008EF8
	internal static _D3DFORMAT ConvertXnaFormatToWindows(SurfaceFormat format)
	{
		switch (format)
		{
		case SurfaceFormat.Color:
			return (_D3DFORMAT)21;
		case SurfaceFormat.Bgr565:
			return (_D3DFORMAT)23;
		case SurfaceFormat.Bgra5551:
			return (_D3DFORMAT)25;
		case SurfaceFormat.Bgra4444:
			return (_D3DFORMAT)26;
		case SurfaceFormat.Dxt1:
			return (_D3DFORMAT)827611204;
		case SurfaceFormat.Dxt3:
			return (_D3DFORMAT)861165636;
		case SurfaceFormat.Dxt5:
			return (_D3DFORMAT)894720068;
		case SurfaceFormat.NormalizedByte2:
			return (_D3DFORMAT)60;
		case SurfaceFormat.NormalizedByte4:
			return (_D3DFORMAT)63;
		case SurfaceFormat.Rgba1010102:
			return (_D3DFORMAT)31;
		case SurfaceFormat.Rg32:
			return (_D3DFORMAT)34;
		case SurfaceFormat.Rgba64:
			return (_D3DFORMAT)36;
		case SurfaceFormat.Alpha8:
			return (_D3DFORMAT)28;
		case SurfaceFormat.Single:
			return (_D3DFORMAT)114;
		case SurfaceFormat.Vector2:
			return (_D3DFORMAT)115;
		case SurfaceFormat.Vector4:
			return (_D3DFORMAT)116;
		case SurfaceFormat.HalfSingle:
			return (_D3DFORMAT)111;
		case SurfaceFormat.HalfVector2:
			return (_D3DFORMAT)112;
		case SurfaceFormat.HalfVector4:
			return (_D3DFORMAT)113;
		case SurfaceFormat.HdrBlendable:
			return (_D3DFORMAT)113;
		default:
			return (_D3DFORMAT)0;
		}
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0000A78C File Offset: 0x00009B8C
	internal unsafe static void ImportXnaNativeMethod(method* method, sbyte* methodName)
	{
		string text = null;
		if (<Module>.?A0xbcdd9ced.hNativeDll == null)
		{
			text = string.Empty;
			try
			{
				text = (Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\XNA\\Framework\\v4.0", "NativeLibraryPath", string.Empty) as string);
				if (text == null)
				{
					text = string.Empty;
				}
			}
			catch (SecurityException)
			{
			}
			catch (IOException)
			{
			}
			ref byte ptr = Path.Combine(text, "XnaNative.dll");
			if (ref ptr != null)
			{
				ptr = RuntimeHelpers.OffsetToStringData + ref ptr;
			}
			ref ushort uint16_u0020modopt(IsConst)& = ref ptr;
			try
			{
				<Module>.?A0xbcdd9ced.hNativeDll = <Module>.LoadLibraryW(ref uint16_u0020modopt(IsConst)&);
				if (<Module>.?A0xbcdd9ced.hNativeDll == null)
				{
					throw new FileNotFoundException(string.Format(Resources.MissingNativeDependency, "XnaNative.dll"));
				}
			}
			catch
			{
				throw;
			}
		}
		method procAddress = <Module>.GetProcAddress(<Module>.?A0xbcdd9ced.hNativeDll, methodName);
		*(int*)method = procAddress;
		if (procAddress == null)
		{
			throw new FileNotFoundException(string.Format(Resources.MissingNativeDependency, "XnaNative.dll"));
		}
		try
		{
		}
		catch
		{
			throw;
		}
	}

	// Token: 0x0600000F RID: 15 RVA: 0x0000B318 File Offset: 0x0000A718
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsSafeForManagedCode()
	{
		if (((<Module>.__native_dllmain_reason != 4294967295U) ? 1 : 0) == 0)
		{
			return 1;
		}
		if (((<Module>.__native_vcclrit_reason != 4294967295U) ? 1 : 0) != 0)
		{
			return 1;
		}
		int num;
		if (((<Module>.__native_dllmain_reason == 1U) ? 1 : 0) == 0 && ((<Module>.__native_dllmain_reason == 0U) ? 1 : 0) == 0)
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0000BB2C File Offset: 0x0000AF2C
	internal static void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception innerException, Exception nestedException)
	{
		throw new ModuleLoadExceptionHandlerException("A nested exception occurred after the primary exception that caused the C++ module to fail to load.\n", innerException, nestedException);
	}

	// Token: 0x06000011 RID: 17 RVA: 0x0000B63C File Offset: 0x0000AA3C
	[SecuritySafeCritical]
	internal unsafe static Guid <CrtImplementationDetails>.FromGUID(_GUID* guid)
	{
		Guid result = new Guid((uint)(*guid), *(guid + 4), *(guid + 6), *(guid + 8), *(guid + 9), *(guid + 10), *(guid + 11), *(guid + 12), *(guid + 13), *(guid + 14), *(guid + 15));
		return result;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0000B688 File Offset: 0x0000AA88
	[SecurityCritical]
	internal unsafe static int __get_default_appdomain(IUnknown** ppUnk)
	{
		ICorRuntimeHost* ptr = null;
		int num;
		try
		{
			Guid riid = <Module>.<CrtImplementationDetails>.FromGUID(ref <Module>._GUID_cb2f6722_ab3a_11d2_9c40_00c04fa30a3e);
			Guid clsid = <Module>.<CrtImplementationDetails>.FromGUID(ref <Module>._GUID_cb2f6723_ab3a_11d2_9c40_00c04fa30a3e);
			ptr = (ICorRuntimeHost*)RuntimeEnvironment.GetRuntimeInterfaceAsIntPtr(clsid, riid).ToPointer();
			goto IL_3D;
		}
		catch (Exception e)
		{
			num = Marshal.GetHRForException(e);
		}
		if (num < 0)
		{
			return num;
		}
		IL_3D:
		num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,IUnknown**), ptr, ppUnk, *(*(int*)ptr + 52));
		ICorRuntimeHost* ptr2 = ptr;
		object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr2, *(*(int*)ptr2 + 8));
		return num;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0000B714 File Offset: 0x0000AB14
	[SecurityCritical]
	internal unsafe static AppDomain <CrtImplementationDetails>.GetDefaultDomain()
	{
		IUnknown* ptr = null;
		int num = <Module>.__get_default_appdomain(&ptr);
		if (num >= 0)
		{
			try
			{
				IntPtr pUnk = new IntPtr((void*)ptr);
				return (AppDomain)Marshal.GetObjectForIUnknown(pUnk);
			}
			finally
			{
				IUnknown* ptr2 = ptr;
				object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr2, *(*(int*)ptr2 + 8));
			}
		}
		Marshal.ThrowExceptionForHR(num);
		return null;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x0000B780 File Offset: 0x0000AB80
	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method function, void* cookie)
	{
		Guid riid = <Module>.<CrtImplementationDetails>.FromGUID(ref <Module>._GUID_90f1a06c_7712_4762_86b5_7a5eba6bdb02);
		ICLRRuntimeHost* ptr = (ICLRRuntimeHost*)RuntimeEnvironment.GetRuntimeInterfaceAsIntPtr(<Module>.<CrtImplementationDetails>.FromGUID(ref <Module>._GUID_90f1a06e_7712_4762_86b5_7a5eba6bdb02), riid).ToPointer();
		try
		{
			AppDomain appDomain = <Module>.<CrtImplementationDetails>.GetDefaultDomain();
			int num = *(int*)ptr + 32;
			int num2 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall) (System.Void*),System.Void*), ptr, appDomain.Id, function, cookie, *num);
			if (num2 < 0)
			{
				Marshal.ThrowExceptionForHR(num2);
			}
		}
		finally
		{
			ICLRRuntimeHost* ptr2 = ptr;
			object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr2, *(*(int*)ptr2 + 8));
		}
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0000B810 File Offset: 0x0000AC10
	[SecuritySafeCritical]
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000016 RID: 22 RVA: 0x0000B840 File Offset: 0x0000AC40
	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasPerProcess()
	{
		if (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.?A0xfd8b67b9.__xc_mp_a);
			if (ref <Module>.?A0xfd8b67b9.__xc_mp_a < ref <Module>.?A0xfd8b67b9.__xc_mp_z)
			{
				while (*(int*)ptr == 0)
				{
					ptr += 4 / sizeof(void*);
					if (ptr >= (void**)(&<Module>.?A0xfd8b67b9.__xc_mp_z))
					{
						goto IL_34;
					}
				}
				<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_34:
			<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)0;
			return 0;
		}
		return (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)(-1)) ? 1 : 0;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x0000B898 File Offset: 0x0000AC98
	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasNative()
	{
		if (<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.__xi_a);
			if (ref <Module>.__xi_a < ref <Module>.__xi_z)
			{
				while (*(int*)ptr == 0)
				{
					ptr += 4 / sizeof(void*);
					if (ptr >= (void**)(&<Module>.__xi_z))
					{
						goto IL_34;
					}
				}
				<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_34:
			void** ptr2 = (void**)(&<Module>.__xc_a);
			if (ref <Module>.__xc_a < ref <Module>.__xc_z)
			{
				while (*(int*)ptr2 == 0)
				{
					ptr2 += 4 / sizeof(void*);
					if (ptr2 >= (void**)(&<Module>.__xc_z))
					{
						goto IL_60;
					}
				}
				<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_60:
			<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)0;
			return 0;
		}
		return (<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)(-1)) ? 1 : 0;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0000B91C File Offset: 0x0000AD1C
	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsInitialization()
	{
		int num;
		if ((<Module>.<CrtImplementationDetails>.DefaultDomain.HasPerProcess() != null && !<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA) || (<Module>.<CrtImplementationDetails>.DefaultDomain.HasNative() != null && !<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA && <Module>.__native_startup_state == (__enative_startup_state)0))
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0000B95C File Offset: 0x0000AD5C
	[SecurityCritical]
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCGJPAX@Z, null);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00030D18 File Offset: 0x00030118
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00030D30 File Offset: 0x00030130
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00030D48 File Offset: 0x00030148
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00030D60 File Offset: 0x00030160
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00030D78 File Offset: 0x00030178
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00030D90 File Offset: 0x00030190
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00030DA8 File Offset: 0x000301A8
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0000BB88 File Offset: 0x0000AF88
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0xfd8b67b9.__xi_vt_a), (method*)(&<Module>.?A0xfd8b67b9.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0000BBC4 File Offset: 0x0000AFC4
	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0000BBE8 File Offset: 0x0000AFE8
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeNative(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during native initialization.\n");
		<Module>.__security_init_cookie();
		<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
		if (<Module>.<CrtImplementationDetails>.NativeDll.IsSafeForManagedCode() == null)
		{
			<Module>._amsg_exit(33);
		}
		if (<Module>.__native_startup_state == (__enative_startup_state)1)
		{
			<Module>._amsg_exit(33);
		}
		else if (<Module>.__native_startup_state == (__enative_startup_state)0)
		{
			<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
			<Module>.__native_startup_state = (__enative_startup_state)1;
			if (<Module>._initterm_e((method*)(&<Module>.__xi_a), (method*)(&<Module>.__xi_z)) != 0)
			{
				throw new ModuleLoadException(<Module>.gcroot<System::String\u0020^>..P$AAVString@System@@(A_0));
			}
			<Module>._initterm((method*)(&<Module>.__xc_a), (method*)(&<Module>.__xc_z));
			<Module>.__native_startup_state = (__enative_startup_state)2;
			<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
			<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		}
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0000BC8C File Offset: 0x0000B08C
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerProcess(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during process initialization.\n");
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_m();
		<Module>._initterm_m((method*)(&<Module>.?A0xfd8b67b9.__xc_mp_a), (method*)(&<Module>.?A0xfd8b67b9.__xc_mp_z));
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0000BCD4 File Offset: 0x0000B0D4
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0xfd8b67b9.__xc_ma_a), (method*)(&<Module>.?A0xfd8b67b9.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0000BD14 File Offset: 0x0000B114
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		EventHandler handler = new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload);
		ModuleUninitializer._ModuleUninitializer.AddHandler(handler);
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0000BD4C File Offset: 0x0000B14C
	[SecurityCritical]
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport._Initialize(LanguageSupport* A_0)
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = AppDomain.CurrentDomain.IsDefaultAppDomain();
		if (<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA)
		{
			<Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
		}
		void* ptr = <Module>._getFiberPtrId();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			while (num2 == 0)
			{
				try
				{
				}
				finally
				{
					IntPtr comparand = (IntPtr)0;
					IntPtr value = (IntPtr)ptr;
					IntPtr value2 = Interlocked.CompareExchange(ref <Module>.__native_startup_lock, value, comparand);
					void* ptr2 = (void*)value2;
					if (ptr2 == null)
					{
						num2 = 1;
					}
					else if (ptr2 == ptr)
					{
						num = 1;
						num2 = 1;
					}
				}
				if (num2 == 0)
				{
					<Module>.Sleep(1000);
				}
			}
			<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeVtables(A_0);
			if (<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeNative(A_0);
				<Module>.<CrtImplementationDetails>.LanguageSupport.InitializePerProcess(A_0);
			}
			else if (<Module>.<CrtImplementationDetails>.DefaultDomain.NeedsInitialization() != null)
			{
				num3 = 1;
			}
		}
		finally
		{
			if (num == 0)
			{
				IntPtr value3 = (IntPtr)0;
				Interlocked.Exchange(ref <Module>.__native_startup_lock, value3);
			}
		}
		if (num3 != 0)
		{
			<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(A_0);
		}
		<Module>.<CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(A_0);
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 1;
		<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(A_0);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x0000B97C File Offset: 0x0000AD7C
	[SecurityCritical]
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0000B994 File Offset: 0x0000AD94
	[SecurityCritical]
	internal unsafe static int <CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(void* cookie)
	{
		<Module>._exit_callback();
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		if (<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			<Module>._cexit();
			<Module>.__native_startup_state = (__enative_startup_state)0;
			<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		}
		<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		return 0;
	}

	// Token: 0x0600002A RID: 42 RVA: 0x0000B9E0 File Offset: 0x0000ADE0
	[SecurityCritical]
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain()
	{
		if (<Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			if (AppDomain.CurrentDomain.IsDefaultAppDomain())
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(null);
			}
			else
			{
				<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCGJPAX@Z, null);
			}
		}
	}

	// Token: 0x0600002B RID: 43 RVA: 0x0000BA1C File Offset: 0x0000AE1C
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[PrePrepareMethod]
	[SecurityCritical]
	internal static void <CrtImplementationDetails>.LanguageSupport.DomainUnload(object source, EventArgs arguments)
	{
		if (<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA != 0 && Interlocked.Exchange(ref <Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA, 1) == 0)
		{
			byte b = (Interlocked.Decrement(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0) ? 1 : 0;
			<Module>._app_exit_callback();
			if (b != 0)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
	}

	// Token: 0x0600002C RID: 44 RVA: 0x0000BE78 File Offset: 0x0000B278
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Cleanup(LanguageSupport* A_0, Exception innerException)
	{
		try
		{
			bool flag = ((Interlocked.Decrement(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0) ? 1 : 0) != 0;
			<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain();
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
		catch (Exception nestedException)
		{
			<Module>.<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, nestedException);
		}
		catch (object obj)
		{
			<Module>.<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, null);
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0000BEF4 File Offset: 0x0000B2F4
	[SecurityCritical]
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x0000BF18 File Offset: 0x0000B318
	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x0600002F RID: 47 RVA: 0x0000BF38 File Offset: 0x0000B338
	[SecurityCritical]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Initialize(LanguageSupport* A_0)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load.\n");
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Interlocked.Increment(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA);
				flag = true;
			}
			<Module>.<CrtImplementationDetails>.LanguageSupport._Initialize(A_0);
		}
		catch (Exception innerException)
		{
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.Cleanup(A_0, innerException);
			}
			throw new ModuleLoadException(<Module>.gcroot<System::String\u0020^>..P$AAVString@System@@(A_0), innerException);
		}
		catch (object obj)
		{
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.Cleanup(A_0, null);
			}
			throw new ModuleLoadException(<Module>.gcroot<System::String\u0020^>..P$AAVString@System@@(A_0), null);
		}
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0000C000 File Offset: 0x0000B400
	[SecurityCritical]
	[DebuggerStepThrough]
	static unsafe <Module>()
	{
		LanguageSupport languageSupport;
		<Module>.<CrtImplementationDetails>.LanguageSupport.{ctor}(ref languageSupport);
		try
		{
			<Module>.<CrtImplementationDetails>.LanguageSupport.Initialize(ref languageSupport);
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(<CrtImplementationDetails>.LanguageSupport.{dtor}), (void*)(&languageSupport));
			throw;
		}
		<Module>.gcroot<System::String\u0020^>.{dtor}(ref languageSupport);
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0000BA5C File Offset: 0x0000AE5C
	[SecuritySafeCritical]
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000032 RID: 50 RVA: 0x0000BA84 File Offset: 0x0000AE84
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0;
	}

	// Token: 0x06000033 RID: 51 RVA: 0x0000BAB0 File Offset: 0x0000AEB0
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0000BADC File Offset: 0x0000AEDC
	[SecuritySafeCritical]
	internal unsafe static string P$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0000C080 File Offset: 0x0000B480
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static void ___CxxCallUnwindDtor(method pDtor, void* pThis)
	{
		try
		{
			calli(System.Void(System.Void*), pThis, pDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000036 RID: 54 RVA: 0x0000C0CC File Offset: 0x0000B4CC
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static ValueType <CrtImplementationDetails>.AtExitLock._handle()
	{
		if (<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PAXA != null)
		{
			IntPtr value = new IntPtr(<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PAXA);
			return GCHandle.FromIntPtr(value);
		}
		return null;
	}

	// Token: 0x06000037 RID: 55 RVA: 0x0000C100 File Offset: 0x0000B500
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Set(object value)
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType == null)
		{
			valueType = GCHandle.Alloc(value);
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PAXA = GCHandle.ToIntPtr((GCHandle)valueType).ToPointer();
		}
		else
		{
			((GCHandle)valueType).Target = value;
		}
	}

	// Token: 0x06000038 RID: 56 RVA: 0x0000C154 File Offset: 0x0000B554
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static object <CrtImplementationDetails>.AtExitLock._lock_Get()
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType != null)
		{
			return ((GCHandle)valueType).Target;
		}
		return null;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0000C17C File Offset: 0x0000B57C
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Destruct()
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType != null)
		{
			((GCHandle)valueType).Free();
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PAXA = null;
		}
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0000C1A8 File Offset: 0x0000B5A8
	[DebuggerStepThrough]
	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x0000C378 File Offset: 0x0000B778
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void <CrtImplementationDetails>.AtExitLock.AddRef()
	{
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() == null)
		{
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PAXA = null;
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(new object());
			<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA = 0;
		}
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA++;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x0000C3B4 File Offset: 0x0000B7B4
	[SecurityCritical]
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x0600003D RID: 61 RVA: 0x0000C1C8 File Offset: 0x0000B5C8
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA--;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x0600003E RID: 62 RVA: 0x0000C1F4 File Offset: 0x0000B5F4
	[SecurityCritical]
	internal unsafe static void _exit_callback()
	{
		if (<Module>.?A0xc9f6eb9e.__exit_list_size != 0U)
		{
			method* ptr = (method*)<Module>.DecodePointer((void*)<Module>.?A0xc9f6eb9e.__onexitbegin_m);
			method* ptr2 = (method*)<Module>.DecodePointer((void*)<Module>.?A0xc9f6eb9e.__onexitend_m);
			if (ptr != -1 && ptr != null && ptr2 != null)
			{
				method* ptr3 = ptr;
				method* ptr4 = ptr2;
				for (;;)
				{
					ptr2 -= 4 / sizeof(method);
					if (ptr2 < ptr)
					{
						break;
					}
					if (*(int*)ptr2 != <Module>._encoded_null())
					{
						void* ptr5 = <Module>.DecodePointer(*(int*)ptr2);
						*(int*)ptr2 = <Module>._encoded_null();
						calli(System.Void(), ptr5);
						method* ptr6 = (method*)<Module>.DecodePointer((void*)<Module>.?A0xc9f6eb9e.__onexitbegin_m);
						method* ptr7 = (method*)<Module>.DecodePointer((void*)<Module>.?A0xc9f6eb9e.__onexitend_m);
						if (ptr3 != ptr6 || ptr4 != ptr7)
						{
							ptr3 = ptr6;
							ptr = ptr6;
							ptr4 = ptr7;
							ptr2 = ptr7;
						}
					}
				}
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
			}
			<Module>.?A0xc9f6eb9e.__dealloc_global_lock();
		}
	}

	// Token: 0x0600003F RID: 63 RVA: 0x0000C3D0 File Offset: 0x0000B7D0
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static int _initatexit_m()
	{
		int result = 0;
		if (<Module>.?A0xc9f6eb9e.__alloc_global_lock() == 1)
		{
			<Module>.?A0xc9f6eb9e.__onexitbegin_m = (method*)<Module>.EncodePointer(Marshal.AllocHGlobal(128).ToPointer());
			<Module>.?A0xc9f6eb9e.__onexitend_m = <Module>.?A0xc9f6eb9e.__onexitbegin_m;
			<Module>.?A0xc9f6eb9e.__exit_list_size = 32U;
			result = 1;
		}
		return result;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x0000C41C File Offset: 0x0000B81C
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static int _initatexit_app_domain()
	{
		if (<Module>.?A0xc9f6eb9e.__alloc_global_lock() == 1)
		{
			<Module>.__onexitbegin_app_domain = (method*)<Module>.EncodePointer(Marshal.AllocHGlobal(128).ToPointer());
			<Module>.__onexitend_app_domain = <Module>.__onexitbegin_app_domain;
			<Module>.__exit_list_size_app_domain = 32U;
		}
		return 1;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x0000C29C File Offset: 0x0000B69C
	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	internal unsafe static void _app_exit_callback()
	{
		if (<Module>.__exit_list_size_app_domain != 0U)
		{
			method* ptr = (method*)<Module>.DecodePointer((void*)<Module>.__onexitbegin_app_domain);
			method* ptr2 = (method*)<Module>.DecodePointer((void*)<Module>.__onexitend_app_domain);
			try
			{
				if (ptr != -1 && ptr != null && ptr2 != null)
				{
					method* ptr3 = ptr;
					method* ptr4 = ptr2;
					for (;;)
					{
						do
						{
							ptr2 -= 4 / sizeof(method);
						}
						while (ptr2 >= ptr && *(int*)ptr2 == <Module>._encoded_null());
						if (ptr2 < ptr)
						{
							break;
						}
						method system.Void_u0020() = <Module>.DecodePointer(*(int*)ptr2);
						*(int*)ptr2 = <Module>._encoded_null();
						calli(System.Void(), system.Void_u0020());
						method* ptr5 = (method*)<Module>.DecodePointer((void*)<Module>.__onexitbegin_app_domain);
						method* ptr6 = (method*)<Module>.DecodePointer((void*)<Module>.__onexitend_app_domain);
						if (ptr3 != ptr5 || ptr4 != ptr6)
						{
							ptr3 = ptr5;
							ptr = ptr5;
							ptr4 = ptr6;
							ptr2 = ptr6;
						}
					}
				}
			}
			finally
			{
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
				<Module>.?A0xc9f6eb9e.__dealloc_global_lock();
			}
		}
	}

	// Token: 0x06000042 RID: 66
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[DllImport("KERNEL32.dll")]
	public unsafe static extern void* DecodePointer(void* Ptr);

	// Token: 0x06000043 RID: 67
	[SuppressUnmanagedCodeSecurity]
	[SecurityCritical]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DllImport("MSVCR100.dll", CallingConvention = CallingConvention.Cdecl)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x06000044 RID: 68
	[SecurityCritical]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SuppressUnmanagedCodeSecurity]
	[DllImport("KERNEL32.dll")]
	public unsafe static extern void* EncodePointer(void* Ptr);

	// Token: 0x06000045 RID: 69 RVA: 0x0000C464 File Offset: 0x0000B864
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static int _initterm_e(method* pfbegin, method* pfend)
	{
		int num = 0;
		if (pfbegin < pfend)
		{
			while (num == 0)
			{
				uint num2 = (uint)(*(int*)pfbegin);
				if (num2 != 0U)
				{
					num = calli(System.Int32 modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num2);
				}
				pfbegin += 4 / sizeof(method);
				if (pfbegin >= pfend)
				{
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x0000C498 File Offset: 0x0000B898
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _initterm(method* pfbegin, method* pfend)
	{
		if (pfbegin < pfend)
		{
			do
			{
				uint num = (uint)(*(int*)pfbegin);
				if (num != 0U)
				{
					calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num);
				}
				pfbegin += 4 / sizeof(method);
			}
			while (pfbegin < pfend);
		}
	}

	// Token: 0x06000047 RID: 71 RVA: 0x0000C4C4 File Offset: 0x0000B8C4
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000048 RID: 72 RVA: 0x0000C51C File Offset: 0x0000B91C
	[DebuggerStepThrough]
	[SecurityCritical]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static void _initterm_m(method* pfbegin, method* pfend)
	{
		if (pfbegin < pfend)
		{
			do
			{
				uint num = (uint)(*(int*)pfbegin);
				if (num != 0U)
				{
					object obj = calli(System.Void modopt(System.Runtime.CompilerServices.IsConst)*(), <Module>.<CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(num));
				}
				pfbegin += 4 / sizeof(method);
			}
			while (pfbegin < pfend);
		}
	}

	// Token: 0x06000049 RID: 73 RVA: 0x0000C4EC File Offset: 0x0000B8EC
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x0600004A RID: 74 RVA: 0x0000C5C6 File Offset: 0x0000B9C6
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int memcpy_s(void*, uint, void*, uint);

	// Token: 0x0600004B RID: 75 RVA: 0x0000ACB4 File Offset: 0x0000A0B4
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void delete(void*);

	// Token: 0x0600004C RID: 76 RVA: 0x0000C5BA File Offset: 0x0000B9BA
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void* @new(uint);

	// Token: 0x0600004D RID: 77 RVA: 0x0000C5EA File Offset: 0x0000B9EA
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int D3DXCreateEffectCompiler(sbyte*, uint, _D3DXMACRO*, ID3DXInclude*, uint, ID3DXEffectCompiler**, ID3DXBuffer**);

	// Token: 0x0600004E RID: 78 RVA: 0x0000C5F6 File Offset: 0x0000B9F6
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int D3DXCreateBuffer(uint, ID3DXBuffer**);

	// Token: 0x0600004F RID: 79 RVA: 0x0000C602 File Offset: 0x0000BA02
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int D3DXLoadSurfaceFromMemory(IDirect3DSurface9*, tagPALETTEENTRY*, tagRECT*, void*, _D3DFORMAT, uint, tagPALETTEENTRY*, tagRECT*, uint, uint);

	// Token: 0x06000050 RID: 80 RVA: 0x0000C64A File Offset: 0x0000BA4A
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int SetRect(tagRECT*, int, int, int, int);

	// Token: 0x06000051 RID: 81 RVA: 0x0000C5AE File Offset: 0x0000B9AE
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int DeleteDC(HDC__*);

	// Token: 0x06000052 RID: 82 RVA: 0x0000C5A2 File Offset: 0x0000B9A2
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern uint GetGlyphIndicesW(HDC__*, ushort*, int, ushort*, uint);

	// Token: 0x06000053 RID: 83 RVA: 0x0000C596 File Offset: 0x0000B996
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int GetCharABCWidthsFloatW(HDC__*, uint, uint, _ABCFLOAT*);

	// Token: 0x06000054 RID: 84 RVA: 0x0000C57E File Offset: 0x0000B97E
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void* SelectObject(HDC__*, void*);

	// Token: 0x06000055 RID: 85 RVA: 0x0000C58A File Offset: 0x0000B98A
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern HDC__* CreateCompatibleDC(HDC__*);

	// Token: 0x06000056 RID: 86 RVA: 0x0000C626 File Offset: 0x0000BA26
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int D3DXOptimizeVertices(void*, uint, uint, int, uint*);

	// Token: 0x06000057 RID: 87 RVA: 0x0000C632 File Offset: 0x0000BA32
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int D3DXOptimizeFaces(void*, uint, uint, int, uint*);

	// Token: 0x06000058 RID: 88 RVA: 0x0000C60E File Offset: 0x0000BA0E
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int D3DXComputeTangentFrameEx(ID3DXMesh*, uint, uint, uint, uint, uint, uint, uint, uint, uint, uint*, float, float, float, ID3DXMesh**, ID3DXBuffer**);

	// Token: 0x06000059 RID: 89 RVA: 0x0000C61A File Offset: 0x0000BA1A
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int D3DXCreateMesh(uint, uint, uint, _D3DVERTEXELEMENT9*, IDirect3DDevice9*, ID3DXMesh**);

	// Token: 0x0600005A RID: 90 RVA: 0x0000C656 File Offset: 0x0000BA56
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int DestroyWindow(HWND__*);

	// Token: 0x0600005B RID: 91 RVA: 0x0000C63E File Offset: 0x0000BA3E
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern IDirect3D9* Direct3DCreate9(uint);

	// Token: 0x0600005C RID: 92 RVA: 0x0000C55A File Offset: 0x0000B95A
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int FreeLibrary(HINSTANCE__*);

	// Token: 0x0600005D RID: 93 RVA: 0x0000C566 File Offset: 0x0000B966
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern method GetProcAddress(HINSTANCE__*, sbyte*);

	// Token: 0x0600005E RID: 94 RVA: 0x0000C572 File Offset: 0x0000B972
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern HINSTANCE__* LoadLibraryW(ushort*);

	// Token: 0x0600005F RID: 95 RVA: 0x0000C662 File Offset: 0x0000BA62
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern HWND__* CreateWindowExW(uint, ushort*, ushort*, uint, int, int, int, int, HWND__*, HMENU__*, HINSTANCE__*, void*);

	// Token: 0x06000060 RID: 96 RVA: 0x0000B372 File Offset: 0x0000A772
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void* _getFiberPtrId();

	// Token: 0x06000061 RID: 97 RVA: 0x0000B02A File Offset: 0x0000A42A
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void _amsg_exit(int);

	// Token: 0x06000062 RID: 98 RVA: 0x0000B0F8 File Offset: 0x0000A4F8
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal static extern void __security_init_cookie();

	// Token: 0x06000063 RID: 99 RVA: 0x0000C54E File Offset: 0x0000B94E
	[DllImport("", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void Sleep(uint);

	// Token: 0x06000064 RID: 100 RVA: 0x0000C5D2 File Offset: 0x0000B9D2
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void _cexit();

	// Token: 0x06000065 RID: 101 RVA: 0x0000C5DE File Offset: 0x0000B9DE
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x04000001 RID: 1 RVA: 0x000311DC File Offset: 0x000303DC
	internal static $ArrayType$$$BY0BJ@$$CBD ??_C@_0BJ@MEKNMIIB@CreateCompressionContext?$AA@;

	// Token: 0x04000002 RID: 2 RVA: 0x000311C0 File Offset: 0x000303C0
	internal static $ArrayType$$$BY0BK@$$CBD ??_C@_0BK@BKGGEKLC@DestroyCompressionContext?$AA@;

	// Token: 0x04000003 RID: 3 RVA: 0x000311B4 File Offset: 0x000303B4
	internal static $ArrayType$$$BY08$$CBD ??_C@_08MLCOAOMC@Compress?$AA@;

	// Token: 0x04000004 RID: 4 RVA: 0x000851F8 File Offset: 0x000839F8
	internal static bool gImportedCompressionMethods;

	// Token: 0x04000005 RID: 5 RVA: 0x000851EC File Offset: 0x000839EC
	internal static method Compress;

	// Token: 0x04000006 RID: 6 RVA: 0x000851F0 File Offset: 0x000839F0
	internal static method DestroyCompressionContext;

	// Token: 0x04000007 RID: 7 RVA: 0x000851F4 File Offset: 0x000839F4
	internal static method CreateCompressionContext;

	// Token: 0x04000008 RID: 8 RVA: 0x00083C58 File Offset: 0x00082E58
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2WindowsD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@8;

	// Token: 0x04000009 RID: 9 RVA: 0x00083CAC File Offset: 0x00082EAC
	internal static $_s__RTTIBaseClassArray$_extraBytes_4 ??_R2ID3DXInclude@@8;

	// Token: 0x0400000A RID: 10 RVA: 0x00083C64 File Offset: 0x00082E64
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@WindowsD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@8;

	// Token: 0x0400000B RID: 11 RVA: 0x00083C80 File Offset: 0x00082E80
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@ID3DXInclude@@8;

	// Token: 0x0400000C RID: 12 RVA: 0x00083C48 File Offset: 0x00082E48
	internal static _s__RTTIClassHierarchyDescriptor ??_R3WindowsD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@8;

	// Token: 0x0400000D RID: 13 RVA: 0x00085010 File Offset: 0x00083810
	internal static $_TypeDescriptor$_extraBytes_81 ??_R0?AVWindowsD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@@8;

	// Token: 0x0400000E RID: 14 RVA: 0x00083C9C File Offset: 0x00082E9C
	internal static _s__RTTIClassHierarchyDescriptor ??_R3ID3DXInclude@@8;

	// Token: 0x0400000F RID: 15 RVA: 0x0008506C File Offset: 0x0008386C
	internal static $_TypeDescriptor$_extraBytes_19 ??_R0?AUID3DXInclude@@@8;

	// Token: 0x04000010 RID: 16 RVA: 0x00083C34 File Offset: 0x00082E34
	internal static _s__RTTICompleteObjectLocator ??_R4WindowsD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@6B@;

	// Token: 0x04000011 RID: 17 RVA: 0x00085004 File Offset: 0x00083804
	internal static $ArrayType$$$BY02Q6AXXZ ??_7WindowsD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@6B@;

	// Token: 0x04000012 RID: 18 RVA: 0x000312DC File Offset: 0x000304DC
	internal static $ArrayType$$$BY0BM@$$CBD ??_C@_0BM@EFGCMEEL@CreateXBoxCompilerFromFileW?$AA@;

	// Token: 0x04000013 RID: 19 RVA: 0x000312C8 File Offset: 0x000304C8
	internal static $ArrayType$$$BY0BD@$$CBD ??_C@_0BD@IDBKNCCN@CreateXBoxCompiler?$AA@;

	// Token: 0x04000014 RID: 20 RVA: 0x000312B0 File Offset: 0x000304B0
	internal static $ArrayType$$$BY0BF@$$CBD ??_C@_0BF@PJGBEAAP@CompileEffectForXbox?$AA@;

	// Token: 0x04000015 RID: 21 RVA: 0x0003128C File Offset: 0x0003048C
	internal static $ArrayType$$$BY0CE@$$CBD ??_C@_0CE@OMAMDOAM@CreateAssembleShaderFromFileForX@;

	// Token: 0x04000016 RID: 22 RVA: 0x00031264 File Offset: 0x00030464
	internal static $ArrayType$$$BY0CG@$$CBD ??_C@_0CG@OCFLBPBG@CreateAssembleShaderFromSourceFo@;

	// Token: 0x04000017 RID: 23 RVA: 0x00031240 File Offset: 0x00030440
	internal static $ArrayType$$$BY0CD@$$CBD ??_C@_0CD@CHEBKHH@CreateCompileShaderFromFileForXb@;

	// Token: 0x04000018 RID: 24 RVA: 0x00031218 File Offset: 0x00030418
	internal static $ArrayType$$$BY0CF@$$CBD ??_C@_0CF@BCJDLFIC@CreateCompileShaderFromSourceFor@;

	// Token: 0x04000019 RID: 25 RVA: 0x00031208 File Offset: 0x00030408
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GDOGINAB@FillXboxBuffer?$AA@;

	// Token: 0x0400001A RID: 26 RVA: 0x000311F8 File Offset: 0x000303F8
	internal static $ArrayType$$$BY0BA@$$CBD ??_C@_0BA@MCFJOMCE@ReleaseCompiler?$AA@;

	// Token: 0x0400001B RID: 27 RVA: 0x00083CD8 File Offset: 0x00082ED8
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2XboxD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@8;

	// Token: 0x0400001C RID: 28 RVA: 0x00083D2C File Offset: 0x00082F2C
	internal static $_s__RTTIBaseClassArray$_extraBytes_4 ??_R2IXboxD3DXIncludeWrapper@@8;

	// Token: 0x0400001D RID: 29 RVA: 0x00083CE4 File Offset: 0x00082EE4
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@XboxD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@8;

	// Token: 0x0400001E RID: 30 RVA: 0x00083D00 File Offset: 0x00082F00
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@IXboxD3DXIncludeWrapper@@8;

	// Token: 0x0400001F RID: 31 RVA: 0x00083CC8 File Offset: 0x00082EC8
	internal static _s__RTTIClassHierarchyDescriptor ??_R3XboxD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@8;

	// Token: 0x04000020 RID: 32 RVA: 0x000850A0 File Offset: 0x000838A0
	internal static $_TypeDescriptor$_extraBytes_78 ??_R0?AVXboxD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@@8;

	// Token: 0x04000021 RID: 33 RVA: 0x00083D1C File Offset: 0x00082F1C
	internal static _s__RTTIClassHierarchyDescriptor ??_R3IXboxD3DXIncludeWrapper@@8;

	// Token: 0x04000022 RID: 34 RVA: 0x000850F8 File Offset: 0x000838F8
	internal static $_TypeDescriptor$_extraBytes_30 ??_R0?AUIXboxD3DXIncludeWrapper@@@8;

	// Token: 0x04000023 RID: 35 RVA: 0x00083CB4 File Offset: 0x00082EB4
	internal static _s__RTTICompleteObjectLocator ??_R4XboxD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@6B@;

	// Token: 0x04000024 RID: 36 RVA: 0x000852CD File Offset: 0x00083ACD
	internal static bool gImportedCompilerMethods;

	// Token: 0x04000025 RID: 37 RVA: 0x00085094 File Offset: 0x00083894
	internal static $ArrayType$$$BY02Q6AXXZ ??_7XboxD3DXIncludeWrapper@Interop@Pipeline@Content@Framework@Xna@Microsoft@@6B@;

	// Token: 0x04000026 RID: 38 RVA: 0x00085294 File Offset: 0x00083A94
	internal static method ReleaseCompiler;

	// Token: 0x04000027 RID: 39 RVA: 0x00085298 File Offset: 0x00083A98
	internal static method FillXboxBuffer;

	// Token: 0x04000028 RID: 40 RVA: 0x0008529C File Offset: 0x00083A9C
	internal static method CreateCompileShaderFromSourceForXbox;

	// Token: 0x04000029 RID: 41 RVA: 0x000852A0 File Offset: 0x00083AA0
	internal static method CreateCompileShaderFromFileForXbox;

	// Token: 0x0400002A RID: 42 RVA: 0x000852A4 File Offset: 0x00083AA4
	internal static method CreateAssembleShaderFromSourceForXbox;

	// Token: 0x0400002B RID: 43 RVA: 0x000852A8 File Offset: 0x00083AA8
	internal static method CreateAssembleShaderFromFileForXbox;

	// Token: 0x0400002C RID: 44 RVA: 0x000852AC File Offset: 0x00083AAC
	internal static method CompileEffectForXbox;

	// Token: 0x0400002D RID: 45 RVA: 0x000852B0 File Offset: 0x00083AB0
	internal static method CreateXBoxCompiler;

	// Token: 0x0400002E RID: 46 RVA: 0x000852B4 File Offset: 0x00083AB4
	internal static method CreateXBoxCompilerFromFileW;

	// Token: 0x0400002F RID: 47 RVA: 0x00085128 File Offset: 0x00083928
	internal static int ?tangentOffset@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4HA;

	// Token: 0x04000030 RID: 48 RVA: 0x0008512C File Offset: 0x0008392C
	internal static int ?binormalOffset@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4HA;

	// Token: 0x04000031 RID: 49 RVA: 0x00085130 File Offset: 0x00083930
	internal static int ?vbStride@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4HA;

	// Token: 0x04000032 RID: 50 RVA: 0x00085134 File Offset: 0x00083934
	internal static $ArrayType$$$BY05U_D3DVERTEXELEMENT9@@ ?elements@?1??GenerateTangentFrame@MeshInterop@Interop@Pipeline@Content@Framework@Xna@Microsoft@@SMXP$AAU?$IList@VVector3@Framework@Xna@Microsoft@@@Generic@Collections@System@@P$AAU?$IList@H@Generic@Collections@System@@0P$AAU?$IList@VVector2@Framework@Xna@Microsoft@@@Generic@Collections@System@@MMMA$CAP$01AH3A$CAP$01AVVector3@678@4@Z@4PAU_D3DVERTEXELEMENT9@@A;

	// Token: 0x04000033 RID: 51 RVA: 0x00031320 File Offset: 0x00030520
	internal static $ArrayType$$$BY0P@$$CBG ??_C@_1BO@FDMEMKAM@?$AAX?$AAn?$AAa?$AAD?$AAu?$AAm?$AAm?$AAy?$AAW?$AAi?$AAn?$AAd?$AAo?$AAw?$AA?$AA@;

	// Token: 0x04000034 RID: 52 RVA: 0x00031340 File Offset: 0x00030540
	internal static $ArrayType$$$BY06$$CBG ??_C@_1O@MOBNNEMB@?$AAB?$AAU?$AAT?$AAT?$AAO?$AAN?$AA?$AA@;

	// Token: 0x04000035 RID: 53 RVA: 0x0003130C File Offset: 0x0003050C
	internal static $ArrayType$$$BY08$$CBG ??_C@_1BC@LLFFMIOK@?$AAd?$AA3?$AAd?$AA9?$AA?4?$AAd?$AAl?$AAl?$AA?$AA@;

	// Token: 0x04000036 RID: 54 RVA: 0x000312F8 File Offset: 0x000304F8
	internal static $ArrayType$$$BY0BC@$$CBD ??_C@_0BC@FONNBJAG@Direct3DCreate9Ex?$AA@;

	// Token: 0x04000037 RID: 55 RVA: 0x000853E4 File Offset: 0x00083BE4
	internal static int __@@_PchSym_@00@UcmzPurcvwUthEiBPigdUyrmzirvhUrmgvinvwrzgvUcmzPurcvwUthEiBPigdUkirezgvUxlmgvmgkrkvormvUrmgvilkUlyqBiUcIGUhgwzucOlyq@;

	// Token: 0x04000038 RID: 56 RVA: 0x000855D4 File Offset: 0x00083DD4
	internal unsafe static HINSTANCE__* hNativeDll;

	// Token: 0x04000039 RID: 57 RVA: 0x00031384 File Offset: 0x00030584
	internal static __s_GUID _GUID_90f1a06e_7712_4762_86b5_7a5eba6bdb02;

	// Token: 0x0400003A RID: 58 RVA: 0x00031374 File Offset: 0x00030574
	internal static __s_GUID _GUID_cb2f6722_ab3a_11d2_9c40_00c04fa30a3e;

	// Token: 0x0400003B RID: 59 RVA: 0x0003113C File Offset: 0x0003033C
	internal static $ArrayType$$$BY00Q6MPBXXZ __xc_mp_z;

	// Token: 0x0400003C RID: 60
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400003D RID: 61 RVA: 0x0003111C File Offset: 0x0003031C
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZA;

	// Token: 0x0400003E RID: 62 RVA: 0x00031140 File Offset: 0x00030340
	internal static $ArrayType$$$BY00Q6MPBXXZ __xi_vt_a;

	// Token: 0x0400003F RID: 63
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000040 RID: 64 RVA: 0x00031130 File Offset: 0x00030330
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZA;

	// Token: 0x04000041 RID: 65
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000042 RID: 66 RVA: 0x00031120 File Offset: 0x00030320
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZA;

	// Token: 0x04000043 RID: 67 RVA: 0x00031114 File Offset: 0x00030314
	internal static $ArrayType$$$BY00Q6MPBXXZ __xc_ma_a;

	// Token: 0x04000044 RID: 68
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000045 RID: 69 RVA: 0x00031128 File Offset: 0x00030328
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZA;

	// Token: 0x04000046 RID: 70
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000047 RID: 71 RVA: 0x00031118 File Offset: 0x00030318
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZA;

	// Token: 0x04000048 RID: 72 RVA: 0x00031134 File Offset: 0x00030334
	internal static $ArrayType$$$BY00Q6MPBXXZ __xc_ma_z;

	// Token: 0x04000049 RID: 73
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400004A RID: 74 RVA: 0x00031124 File Offset: 0x00030324
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZA;

	// Token: 0x0400004B RID: 75 RVA: 0x00031364 File Offset: 0x00030564
	internal static __s_GUID _GUID_cb2f6723_ab3a_11d2_9c40_00c04fa30a3e;

	// Token: 0x0400004C RID: 76 RVA: 0x00031144 File Offset: 0x00030344
	internal static $ArrayType$$$BY00Q6MPBXXZ __xi_vt_z;

	// Token: 0x0400004D RID: 77
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400004E RID: 78 RVA: 0x0003112C File Offset: 0x0003032C
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZA;

	// Token: 0x0400004F RID: 79 RVA: 0x00085A8B File Offset: 0x0008428B
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000050 RID: 80 RVA: 0x00085A88 File Offset: 0x00084288
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000051 RID: 81 RVA: 0x00085A89 File Offset: 0x00084289
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000052 RID: 82 RVA: 0x00085A84 File Offset: 0x00084284
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000053 RID: 83 RVA: 0x0008519C File Offset: 0x0008399C
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x04000054 RID: 84 RVA: 0x00085198 File Offset: 0x00083998
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x04000055 RID: 85 RVA: 0x00085A8A File Offset: 0x0008428A
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000056 RID: 86 RVA: 0x00031138 File Offset: 0x00030338
	internal static $ArrayType$$$BY00Q6MPBXXZ __xc_mp_a;

	// Token: 0x04000057 RID: 87 RVA: 0x00031394 File Offset: 0x00030594
	internal static __s_GUID _GUID_90f1a06c_7712_4762_86b5_7a5eba6bdb02;

	// Token: 0x04000058 RID: 88 RVA: 0x000313A4 File Offset: 0x000305A4
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCGJPAX@Z;

	// Token: 0x04000059 RID: 89 RVA: 0x000313A8 File Offset: 0x000305A8
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCGJPAX@Z;

	// Token: 0x0400005A RID: 90
	[FixedAddressValueType]
	internal static uint __exit_list_size_app_domain;

	// Token: 0x0400005B RID: 91
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x0400005C RID: 92 RVA: 0x00085C10 File Offset: 0x00084410
	internal static uint __exit_list_size;

	// Token: 0x0400005D RID: 93
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x0400005E RID: 94 RVA: 0x00085C08 File Offset: 0x00084408
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x0400005F RID: 95 RVA: 0x00085C0C File Offset: 0x0008440C
	internal unsafe static method* __onexitend_m;

	// Token: 0x04000060 RID: 96
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PAXA;

	// Token: 0x04000061 RID: 97
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x04000062 RID: 98 RVA: 0x00031354 File Offset: 0x00030554
	internal static $ArrayType$$$BY01Q6AXXZ ??_7type_info@@6B@;

	// Token: 0x04000063 RID: 99 RVA: 0x00031104 File Offset: 0x00030304
	internal static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x04000064 RID: 100 RVA: 0x00085180 File Offset: 0x00083980
	internal static volatile uint __native_vcclrit_reason;

	// Token: 0x04000065 RID: 101 RVA: 0x00031100 File Offset: 0x00030300
	internal static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x04000066 RID: 102 RVA: 0x00031108 File Offset: 0x00030308
	internal static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x04000067 RID: 103 RVA: 0x00085C38 File Offset: 0x00084438
	internal static volatile __enative_startup_state __native_startup_state;

	// Token: 0x04000068 RID: 104 RVA: 0x00031110 File Offset: 0x00030310
	internal static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x04000069 RID: 105 RVA: 0x00085C3C File Offset: 0x0008443C
	internal unsafe static volatile void* __native_startup_lock;

	// Token: 0x0400006A RID: 106 RVA: 0x0008517C File Offset: 0x0008397C
	internal static volatile uint __native_dllmain_reason;
}
