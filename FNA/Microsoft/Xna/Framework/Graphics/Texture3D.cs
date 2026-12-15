using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000CC RID: 204
	public class Texture3D : Texture
	{
		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001513 RID: 5395 RVA: 0x00033CF8 File Offset: 0x00031EF8
		// (set) Token: 0x06001514 RID: 5396 RVA: 0x00033D00 File Offset: 0x00031F00
		public int Width { get; private set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x00033D09 File Offset: 0x00031F09
		// (set) Token: 0x06001516 RID: 5398 RVA: 0x00033D11 File Offset: 0x00031F11
		public int Height { get; private set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x00033D1A File Offset: 0x00031F1A
		// (set) Token: 0x06001518 RID: 5400 RVA: 0x00033D22 File Offset: 0x00031F22
		public int Depth { get; private set; }

		// Token: 0x06001519 RID: 5401 RVA: 0x00033D2C File Offset: 0x00031F2C
		public Texture3D(GraphicsDevice graphicsDevice, int width, int height, int depth, bool mipMap, SurfaceFormat format)
		{
			if (graphicsDevice == null)
			{
				throw new ArgumentNullException("graphicsDevice");
			}
			base.GraphicsDevice = graphicsDevice;
			this.Width = width;
			this.Height = height;
			this.Depth = depth;
			base.LevelCount = (mipMap ? Texture.CalculateMipLevels(width, height, 0) : 1);
			base.Format = format;
			this.texture = FNA3D.FNA3D_CreateTexture3D(base.GraphicsDevice.GLDevice, base.Format, this.Width, this.Height, this.Depth, base.LevelCount);
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x00033DBB File Offset: 0x00031FBB
		public void SetData<T>(T[] data) where T : struct
		{
			this.SetData<T>(data, 0, data.Length);
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x00033DC8 File Offset: 0x00031FC8
		public void SetData<T>(T[] data, int startIndex, int elementCount) where T : struct
		{
			this.SetData<T>(0, 0, 0, this.Width, this.Height, 0, this.Depth, data, startIndex, elementCount);
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00033DF4 File Offset: 0x00031FF4
		public void SetData<T>(int level, int left, int top, int right, int bottom, int front, int back, T[] data, int startIndex, int elementCount) where T : struct
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			int num = MarshalHelper.SizeOf<T>();
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetTextureData3D(base.GraphicsDevice.GLDevice, this.texture, left, top, front, right - left, bottom - top, back - front, level, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount * num);
			gchandle.Free();
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x00033E64 File Offset: 0x00032064
		public void SetDataPointerEXT(int level, int left, int top, int right, int bottom, int front, int back, IntPtr data, int dataLength)
		{
			if (data == IntPtr.Zero)
			{
				throw new ArgumentNullException("data");
			}
			FNA3D.FNA3D_SetTextureData3D(base.GraphicsDevice.GLDevice, this.texture, left, top, front, right - left, bottom - top, back - front, level, data, dataLength);
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x00033EB6 File Offset: 0x000320B6
		public void GetData<T>(T[] data) where T : struct
		{
			this.GetData<T>(data, 0, data.Length);
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x00033EC4 File Offset: 0x000320C4
		public void GetData<T>(T[] data, int startIndex, int elementCount) where T : struct
		{
			this.GetData<T>(0, 0, 0, this.Width, this.Height, 0, this.Depth, data, startIndex, elementCount);
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x00033EF0 File Offset: 0x000320F0
		public void GetData<T>(int level, int left, int top, int right, int bottom, int front, int back, T[] data, int startIndex, int elementCount) where T : struct
		{
			if (data == null || data.Length == 0)
			{
				throw new ArgumentException("data cannot be null");
			}
			if (data.Length < startIndex + elementCount)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"The data passed has a length of ",
					data.Length.ToString(),
					" but ",
					elementCount.ToString(),
					" pixels have been requested."
				}));
			}
			if (left < 0 || left >= right || top < 0 || top >= bottom || front < 0 || front >= back)
			{
				throw new ArgumentException("Neither box size nor box position can be negative");
			}
			int num = MarshalHelper.SizeOf<T>();
			Texture.ValidateGetDataFormat(base.Format, num);
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_GetTextureData3D(base.GraphicsDevice.GLDevice, this.texture, left, top, front, right - left, bottom - top, back - front, level, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount * num);
			gchandle.Free();
		}
	}
}
