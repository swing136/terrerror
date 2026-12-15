using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000004 RID: 4
	internal class RefDevice : IDisposable
	{
		// Token: 0x0600006A RID: 106 RVA: 0x0000A434 File Offset: 0x00009834
		public unsafe RefDevice()
		{
			if (RefDeviceCache.CacheEnabled())
			{
				this.device = RefDeviceCache.GetCachedDevice();
			}
			else
			{
				HWND__* ptr = <Module>.CreateWindowExW(128, (ushort*)(&<Module>.??_C@_1O@MOBNNEMB@?$AAB?$AAU?$AAT?$AAT?$AAO?$AAN?$AA?$AA@), (ushort*)(&<Module>.??_C@_1BO@FDMEMKAM@?$AAX?$AAn?$AAa?$AAD?$AAu?$AAm?$AAm?$AAy?$AAW?$AAi?$AAn?$AAd?$AAo?$AAw?$AA?$AA@), 134217728, int.MinValue, int.MinValue, 100, 100, null, null, null, null);
				this.hWnd = ptr;
				if (ptr == null)
				{
					throw new Exception(Resources.InteropFailedCreateDummyWindow);
				}
				_D3DPRESENT_PARAMETERS_ d3DPRESENT_PARAMETERS_;
				initblk(ref d3DPRESENT_PARAMETERS_, 0, 56);
				*(ref d3DPRESENT_PARAMETERS_ + 32) = 1;
				*(ref d3DPRESENT_PARAMETERS_ + 24) = 3;
				HINSTANCE__* ptr2 = <Module>.LoadLibraryW((ushort*)(&<Module>.??_C@_1BC@LLFFMIOK@?$AAd?$AA3?$AAd?$AA9?$AA?4?$AAd?$AAl?$AAl?$AA?$AA@));
				this.d3dLibraryHandle = ptr2;
				if (ptr2 != null)
				{
					method procAddress = <Module>.GetProcAddress(ptr2, (sbyte*)(&<Module>.??_C@_0BC@FONNBJAG@Direct3DCreate9Ex?$AA@));
					IDirect3D9Ex* ptr3;
					if (procAddress != null && calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.UInt32,IDirect3D9Ex**), 32, ref ptr3, procAddress) >= 0)
					{
						IDirect3DDevice9Ex* ptr4;
						if (calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32,_D3DDEVTYPE,HWND__*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),_D3DPRESENT_PARAMETERS_*,D3DDISPLAYMODEEX*,IDirect3DDevice9Ex**), ptr3, 0, 4, this.hWnd, 38, ref d3DPRESENT_PARAMETERS_, 0, ref ptr4, *(*(int*)ptr3 + 80)) >= 0)
						{
							this.d3d = (IDirect3D9*)ptr3;
							this.device = (IDirect3DDevice9*)ptr4;
							return;
						}
						if (ptr3 != null)
						{
							IDirect3D9Ex* ptr5 = ptr3;
							object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr5, *(*(int*)ptr5 + 8));
						}
					}
					<Module>.FreeLibrary(this.d3dLibraryHandle);
					this.d3dLibraryHandle = null;
				}
				IDirect3D9* ptr6 = <Module>.Direct3DCreate9(32U);
				this.d3d = ptr6;
				if (null == ptr6)
				{
					<Module>.DestroyWindow(this.hWnd);
					this.hWnd = null;
					throw new Exception(Resources.InteropFailedCreateD3D);
				}
				IDirect3DDevice9* ptr7;
				int num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32,_D3DDEVTYPE,HWND__*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),_D3DPRESENT_PARAMETERS_*,IDirect3DDevice9**), ptr6, 0, 4, this.hWnd, 38, ref d3DPRESENT_PARAMETERS_, ref ptr7, *(*(int*)ptr6 + 64));
				if (num < 0)
				{
					IDirect3D9* ptr8 = this.d3d;
					if (ptr8 != null)
					{
						IDirect3D9* ptr9 = ptr8;
						object obj2 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr9, *(*(int*)ptr9 + 8));
						this.d3d = null;
					}
					<Module>.DestroyWindow(this.hWnd);
					this.hWnd = null;
					throw new Exception(string.Format(Resources.InteropFailedCreateD3DDevice, InternalHelper.GetErrorString(num)));
				}
				this.device = ptr7;
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000A5E8 File Offset: 0x000099E8
		private unsafe void ~RefDevice()
		{
			if (!RefDeviceCache.CacheEnabled())
			{
				IDirect3DDevice9* ptr = this.device;
				if (ptr != null)
				{
					IDirect3DDevice9* ptr2 = ptr;
					object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr2, *(*(int*)ptr2 + 8));
					this.device = null;
				}
				IDirect3D9* ptr3 = this.d3d;
				if (ptr3 != null)
				{
					IDirect3D9* ptr4 = ptr3;
					object obj2 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr4, *(*(int*)ptr4 + 8));
					this.d3d = null;
				}
				HWND__* ptr5 = this.hWnd;
				if (ptr5 != null)
				{
					<Module>.DestroyWindow(ptr5);
					this.hWnd = null;
				}
				HINSTANCE__* ptr6 = this.d3dLibraryHandle;
				if (ptr6 != null)
				{
					<Module>.FreeLibrary(ptr6);
					this.d3dLibraryHandle = null;
				}
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000978C File Offset: 0x00008B8C
		public unsafe IDirect3DDevice9* D3DDevice()
		{
			return this.device;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000A718 File Offset: 0x00009B18
		public unsafe void* GetDevice()
		{
			return (void*)this.device;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000A730 File Offset: 0x00009B30
		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				this.~RefDevice();
			}
			else
			{
				base.Finalize();
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000A76C File Offset: 0x00009B6C
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400006B RID: 107
		private unsafe HWND__* hWnd;

		// Token: 0x0400006C RID: 108
		private unsafe IDirect3D9* d3d;

		// Token: 0x0400006D RID: 109
		private unsafe IDirect3DDevice9* device;

		// Token: 0x0400006E RID: 110
		private unsafe HINSTANCE__* d3dLibraryHandle;
	}
}
