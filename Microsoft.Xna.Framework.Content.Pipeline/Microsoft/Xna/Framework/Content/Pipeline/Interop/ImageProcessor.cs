using System;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x0200004B RID: 75
	internal static class ImageProcessor
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x000097A4 File Offset: 0x00008BA4
		public unsafe static void Convert(int sourceWidth, int sourceHeight, SurfaceFormat sourceFormat, Rectangle? sourceRegion, byte[] sourcePixels, int destinationWidth, int destinationHeight, SurfaceFormat destinationFormat, Rectangle? destinationRedion, byte[] destinationPixels)
		{
			RefDevice refDevice = null;
			RefDevice refDevice2 = new RefDevice();
			try
			{
				refDevice = refDevice2;
				IDirect3DTexture9* ptr = null;
				IDirect3DSurface9* ptr2 = null;
				try
				{
					tagRECT tagRECT;
					if (sourceRegion != null)
					{
						Rectangle value = sourceRegion.Value;
						Rectangle value2 = sourceRegion.Value;
						Rectangle value3 = sourceRegion.Value;
						<Module>.SetRect(&tagRECT, sourceRegion.Value.Left, value3.Top, value2.Right, value.Bottom);
					}
					else
					{
						<Module>.SetRect(&tagRECT, 0, 0, sourceWidth, sourceHeight);
					}
					tagRECT tagRECT2;
					if (destinationRedion != null)
					{
						Rectangle value4 = destinationRedion.Value;
						Rectangle value5 = destinationRedion.Value;
						Rectangle value6 = destinationRedion.Value;
						<Module>.SetRect(&tagRECT2, destinationRedion.Value.Left, value6.Top, value5.Right, value4.Bottom);
					}
					else
					{
						<Module>.SetRect(&tagRECT2, 0, 0, destinationWidth, destinationHeight);
					}
					int num;
					if (tagRECT2 == null && *(ref tagRECT2 + 4) == 0 && *(ref tagRECT2 + 8) == destinationWidth && *(ref tagRECT2 + 12) == destinationHeight)
					{
						num = 0;
					}
					else
					{
						num = 1;
					}
					bool flag = (byte)num != 0;
					int pitch = ImageProcessor.GetPitch(destinationHeight, destinationPixels.Length, destinationFormat);
					int pitch2 = ImageProcessor.GetPitch(sourceHeight, sourcePixels.Length, sourceFormat);
					int num2 = (ImageProcessor.IsDxtFormat(destinationFormat) != 0) ? 4 : 1;
					int num3 = num2;
					IDirect3DDevice9* ptr3 = refDevice.D3DDevice();
					int num4 = *(int*)ptr3 + 92;
					uint num5 = (uint)(~(uint)(num2 - 1));
					int num6 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32,System.UInt32,System.UInt32,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),_D3DFORMAT,_D3DPOOL,IDirect3DTexture9**,System.Void**), ptr3, destinationWidth + num2 - 1 & (int)num5, destinationHeight + num2 - 1 & (int)num5, 1, 512, InternalHelper.GetD3DFormat(destinationFormat), 2, ref ptr, 0, *num4);
					if (num6 < 0)
					{
						throw ExceptionHelper.GetExceptionFromResult(num6);
					}
					_D3DLOCKED_RECT d3DLOCKED_RECT;
					if (flag)
					{
						object obj = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32,_D3DLOCKED_RECT*,tagRECT modopt(System.Runtime.CompilerServices.IsConst)*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)), ptr, 0, ref d3DLOCKED_RECT, 0, 8192, *(*(int*)ptr + 76));
						byte* ptr4 = *(ref d3DLOCKED_RECT + 4);
						int num7 = 0;
						int i = 0;
						while (i < destinationHeight)
						{
							IntPtr destination = (IntPtr)((void*)ptr4);
							Marshal.Copy(destinationPixels, num7, destination, pitch);
							i = num3 + i;
							num7 = pitch + num7;
							ptr4 = d3DLOCKED_RECT + ptr4;
						}
						object obj2 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32), ptr, 0, *(*(int*)ptr + 80));
					}
					object obj3 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,System.UInt32,IDirect3DSurface9**), ptr, 0, ref ptr2, *(*(int*)ptr + 72));
					ref void void& = ref sourcePixels[0];
					try
					{
						int num8 = <Module>.D3DXLoadSurfaceFromMemory(ptr2, null, (tagRECT*)(&tagRECT2), ref void&, InternalHelper.GetD3DFormat(sourceFormat), (uint)pitch2, null, (tagRECT*)(&tagRECT), 983044, 0);
						if (num8 < 0)
						{
							throw ExceptionHelper.GetExceptionFromResult(num8);
						}
						object obj4 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr,_D3DLOCKED_RECT*,tagRECT modopt(System.Runtime.CompilerServices.IsConst)*,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)), ptr2, ref d3DLOCKED_RECT, 0, 16, *(*(int*)ptr2 + 52));
						byte* ptr5 = *(ref d3DLOCKED_RECT + 4);
						int num9 = 0;
						int j = 0;
						while (j < destinationHeight)
						{
							IntPtr source = (IntPtr)((void*)ptr5);
							Marshal.Copy(source, destinationPixels, num9, pitch);
							j = num3 + j;
							num9 = pitch + num9;
							ptr5 = d3DLOCKED_RECT + ptr5;
						}
						IDirect3DSurface9* ptr6 = ptr2;
						object obj5 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr6, *(*(int*)ptr6 + 56));
					}
					catch
					{
						throw;
					}
				}
				finally
				{
					if (ptr2 != null)
					{
						IDirect3DSurface9* ptr7 = ptr2;
						object obj6 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr7, *(*(int*)ptr7 + 8));
						ptr2 = null;
					}
					if (ptr != null)
					{
						IDirect3DTexture9* ptr8 = ptr;
						object obj7 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvStdcall)(System.IntPtr), ptr8, *(*(int*)ptr8 + 8));
						ptr = null;
					}
				}
			}
			catch
			{
				((IDisposable)refDevice).Dispose();
				throw;
			}
			((IDisposable)refDevice).Dispose();
			try
			{
			}
			catch
			{
				((IDisposable)refDevice).Dispose();
				throw;
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00009760 File Offset: 0x00008B60
		public static int GetPitch(int height, int imageSize, SurfaceFormat format)
		{
			if (format == SurfaceFormat.Dxt1 || format == SurfaceFormat.Dxt3 || format == SurfaceFormat.Dxt5)
			{
				return imageSize / (height + 3 >> 2);
			}
			return imageSize / height;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00009738 File Offset: 0x00008B38
		public static int IsDxtFormat(SurfaceFormat format)
		{
			int result;
			if (format != SurfaceFormat.Dxt1 && format != SurfaceFormat.Dxt3 && format != SurfaceFormat.Dxt5)
			{
				result = 0;
			}
			else
			{
				result = 1;
			}
			return result;
		}
	}
}
