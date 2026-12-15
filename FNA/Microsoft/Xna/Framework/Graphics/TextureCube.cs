using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000CE RID: 206
	public class TextureCube : Texture
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x00034083 File Offset: 0x00032283
		// (set) Token: 0x06001526 RID: 5414 RVA: 0x0003408B File Offset: 0x0003228B
		public int Size { get; private set; }

		// Token: 0x06001527 RID: 5415 RVA: 0x00034094 File Offset: 0x00032294
		public TextureCube(GraphicsDevice graphicsDevice, int size, bool mipMap, SurfaceFormat format)
		{
			if (graphicsDevice == null)
			{
				throw new ArgumentNullException("graphicsDevice");
			}
			base.GraphicsDevice = graphicsDevice;
			this.Size = size;
			base.LevelCount = (mipMap ? Texture.CalculateMipLevels(size, 0, 0) : 1);
			if (this is IRenderTarget)
			{
				if (format == SurfaceFormat.ColorSrgbEXT)
				{
					if (FNA3D.FNA3D_SupportsSRGBRenderTargets(base.GraphicsDevice.GLDevice) == 0)
					{
						base.Format = SurfaceFormat.Color;
					}
					else
					{
						base.Format = format;
					}
				}
				else if (format != SurfaceFormat.Color && format != SurfaceFormat.Rgba1010102 && format != SurfaceFormat.Rg32 && format != SurfaceFormat.Rgba64 && format != SurfaceFormat.Single && format != SurfaceFormat.Vector2 && format != SurfaceFormat.Vector4 && format != SurfaceFormat.HalfSingle && format != SurfaceFormat.HalfVector2 && format != SurfaceFormat.HalfVector4 && format != SurfaceFormat.HdrBlendable)
				{
					base.Format = SurfaceFormat.Color;
				}
				else
				{
					base.Format = format;
				}
			}
			else
			{
				base.Format = format;
			}
			this.texture = FNA3D.FNA3D_CreateTextureCube(base.GraphicsDevice.GLDevice, base.Format, this.Size, base.LevelCount, (this is IRenderTarget) ? 1 : 0);
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x00034198 File Offset: 0x00032398
		public void SetData<T>(CubeMapFace cubeMapFace, T[] data) where T : struct
		{
			this.SetData<T>(cubeMapFace, 0, null, data, 0, data.Length);
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x000341BC File Offset: 0x000323BC
		public void SetData<T>(CubeMapFace cubeMapFace, T[] data, int startIndex, int elementCount) where T : struct
		{
			this.SetData<T>(cubeMapFace, 0, null, data, startIndex, elementCount);
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x000341E0 File Offset: 0x000323E0
		public void SetData<T>(CubeMapFace cubeMapFace, int level, Rectangle? rect, T[] data, int startIndex, int elementCount) where T : struct
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			int x;
			int y;
			int w;
			int h;
			if (rect != null)
			{
				x = rect.Value.X;
				y = rect.Value.Y;
				w = rect.Value.Width;
				h = rect.Value.Height;
			}
			else
			{
				x = 0;
				y = 0;
				w = Math.Max(1, this.Size >> level);
				h = Math.Max(1, this.Size >> level);
			}
			int num = MarshalHelper.SizeOf<T>();
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_SetTextureDataCube(base.GraphicsDevice.GLDevice, this.texture, x, y, w, h, cubeMapFace, level, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount * num);
			gchandle.Free();
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x000342B0 File Offset: 0x000324B0
		public void SetDataPointerEXT(CubeMapFace cubeMapFace, int level, Rectangle? rect, IntPtr data, int dataLength)
		{
			if (data == IntPtr.Zero)
			{
				throw new ArgumentNullException("data");
			}
			int x;
			int y;
			int w;
			int h;
			if (rect != null)
			{
				x = rect.Value.X;
				y = rect.Value.Y;
				w = rect.Value.Width;
				h = rect.Value.Height;
			}
			else
			{
				x = 0;
				y = 0;
				w = Math.Max(1, this.Size >> level);
				h = Math.Max(1, this.Size >> level);
			}
			FNA3D.FNA3D_SetTextureDataCube(base.GraphicsDevice.GLDevice, this.texture, x, y, w, h, cubeMapFace, level, data, dataLength);
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x00034360 File Offset: 0x00032560
		public void GetData<T>(CubeMapFace cubeMapFace, T[] data) where T : struct
		{
			this.GetData<T>(cubeMapFace, 0, null, data, 0, data.Length);
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x00034384 File Offset: 0x00032584
		public void GetData<T>(CubeMapFace cubeMapFace, T[] data, int startIndex, int elementCount) where T : struct
		{
			this.GetData<T>(cubeMapFace, 0, null, data, startIndex, elementCount);
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x000343A8 File Offset: 0x000325A8
		public void GetData<T>(CubeMapFace cubeMapFace, int level, Rectangle? rect, T[] data, int startIndex, int elementCount) where T : struct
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
			int x;
			int y;
			int w;
			int h;
			if (rect == null)
			{
				x = 0;
				y = 0;
				w = this.Size >> level;
				h = this.Size >> level;
			}
			else
			{
				x = rect.Value.X;
				y = rect.Value.Y;
				w = rect.Value.Width;
				h = rect.Value.Height;
			}
			int num = MarshalHelper.SizeOf<T>();
			Texture.ValidateGetDataFormat(base.Format, num);
			GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			FNA3D.FNA3D_GetTextureDataCube(base.GraphicsDevice.GLDevice, this.texture, x, y, w, h, cubeMapFace, level, gchandle.AddrOfPinnedObject() + startIndex * num, elementCount * num);
			gchandle.Free();
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x000344CC File Offset: 0x000326CC
		public static TextureCube DDSFromStreamEXT(GraphicsDevice graphicsDevice, Stream stream)
		{
			TextureCube textureCube;
			using (BinaryReader binaryReader = new BinaryReader(stream))
			{
				SurfaceFormat format;
				int num;
				int num2;
				int num3;
				bool flag;
				Texture.ParseDDS(binaryReader, out format, out num, out num2, out num3, out flag);
				if (!flag)
				{
					throw new FormatException("This file does not contain cube data!");
				}
				textureCube = new TextureCube(graphicsDevice, num, num3 > 1, format);
				byte[] array = null;
				if (stream is MemoryStream && ((MemoryStream)stream).TryGetBuffer(out array))
				{
					for (int i = 0; i < 6; i++)
					{
						for (int j = 0; j < num3; j++)
						{
							int num4 = Texture.CalculateDDSLevelSize(num >> j, num >> j, format);
							textureCube.SetData<byte>((CubeMapFace)i, j, null, array, (int)stream.Seek(0L, SeekOrigin.Current), num4);
							stream.Seek((long)num4, SeekOrigin.Current);
						}
					}
				}
				else
				{
					for (int k = 0; k < 6; k++)
					{
						for (int l = 0; l < num3; l++)
						{
							array = binaryReader.ReadBytes(Texture.CalculateDDSLevelSize(num >> l, num >> l, format));
							textureCube.SetData<byte>((CubeMapFace)k, l, null, array, 0, array.Length);
						}
					}
				}
			}
			return textureCube;
		}
	}
}
