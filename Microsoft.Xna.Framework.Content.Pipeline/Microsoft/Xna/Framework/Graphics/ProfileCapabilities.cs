using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020001BD RID: 445
	internal class ProfileCapabilities
	{
		// Token: 0x0600099C RID: 2460 RVA: 0x0002EA98 File Offset: 0x0002DE98
		internal static ProfileCapabilities GetInstance(GraphicsProfile graphicsProfile)
		{
			switch (graphicsProfile)
			{
			case GraphicsProfile.Reach:
				return ProfileCapabilities.Reach;
			case GraphicsProfile.HiDef:
				return ProfileCapabilities.HiDef;
			default:
				throw new ArgumentOutOfRangeException("graphicsProfile");
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0002EAD0 File Offset: 0x0002DED0
		internal void ThrowNotSupportedException(string message)
		{
			throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, message, new object[]
			{
				this.Profile
			}));
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0002EB04 File Offset: 0x0002DF04
		internal void ThrowNotSupportedException(string message, object arg1)
		{
			throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, message, new object[]
			{
				this.Profile,
				arg1
			}));
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0002EB3C File Offset: 0x0002DF3C
		internal void ThrowNotSupportedException(string message, object arg1, object arg2)
		{
			throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, message, new object[]
			{
				this.Profile,
				arg1,
				arg2
			}));
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0002EB78 File Offset: 0x0002DF78
		internal void ThrowNotSupportedException(string message, object arg1, object arg2, object arg3)
		{
			throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, message, new object[]
			{
				this.Profile,
				arg1,
				arg2,
				arg3
			}));
		}

		// Token: 0x040003F3 RID: 1011
		internal GraphicsProfile Profile;

		// Token: 0x040003F4 RID: 1012
		internal uint VertexShaderVersion;

		// Token: 0x040003F5 RID: 1013
		internal uint PixelShaderVersion;

		// Token: 0x040003F6 RID: 1014
		internal bool OcclusionQuery;

		// Token: 0x040003F7 RID: 1015
		internal bool GetBackBufferData;

		// Token: 0x040003F8 RID: 1016
		internal bool SeparateAlphaBlend;

		// Token: 0x040003F9 RID: 1017
		internal bool DestBlendSrcAlphaSat;

		// Token: 0x040003FA RID: 1018
		internal bool MinMaxSrcDestBlend;

		// Token: 0x040003FB RID: 1019
		internal int MaxPrimitiveCount;

		// Token: 0x040003FC RID: 1020
		internal bool IndexElementSize32;

		// Token: 0x040003FD RID: 1021
		internal int MaxVertexStreams;

		// Token: 0x040003FE RID: 1022
		internal int MaxStreamStride;

		// Token: 0x040003FF RID: 1023
		internal int MaxVertexBufferSize;

		// Token: 0x04000400 RID: 1024
		internal int MaxIndexBufferSize;

		// Token: 0x04000401 RID: 1025
		internal int MaxTextureSize;

		// Token: 0x04000402 RID: 1026
		internal int MaxCubeSize;

		// Token: 0x04000403 RID: 1027
		internal int MaxVolumeExtent;

		// Token: 0x04000404 RID: 1028
		internal int MaxTextureAspectRatio;

		// Token: 0x04000405 RID: 1029
		internal int MaxSamplers;

		// Token: 0x04000406 RID: 1030
		internal int MaxVertexSamplers;

		// Token: 0x04000407 RID: 1031
		internal int MaxRenderTargets;

		// Token: 0x04000408 RID: 1032
		internal bool NonPow2Unconditional;

		// Token: 0x04000409 RID: 1033
		internal bool NonPow2Cube;

		// Token: 0x0400040A RID: 1034
		internal bool NonPow2Volume;

		// Token: 0x0400040B RID: 1035
		internal List<SurfaceFormat> ValidTextureFormats = new List<SurfaceFormat>();

		// Token: 0x0400040C RID: 1036
		internal List<SurfaceFormat> ValidCubeFormats = new List<SurfaceFormat>();

		// Token: 0x0400040D RID: 1037
		internal List<SurfaceFormat> ValidVolumeFormats = new List<SurfaceFormat>();

		// Token: 0x0400040E RID: 1038
		internal List<SurfaceFormat> ValidVertexTextureFormats = new List<SurfaceFormat>();

		// Token: 0x0400040F RID: 1039
		internal List<SurfaceFormat> InvalidFilterFormats = new List<SurfaceFormat>();

		// Token: 0x04000410 RID: 1040
		internal List<SurfaceFormat> InvalidBlendFormats = new List<SurfaceFormat>();

		// Token: 0x04000411 RID: 1041
		internal List<DepthFormat> ValidDepthFormats = new List<DepthFormat>();

		// Token: 0x04000412 RID: 1042
		internal List<VertexElementFormat> ValidVertexFormats = new List<VertexElementFormat>();

		// Token: 0x04000413 RID: 1043
		internal static readonly ProfileCapabilities Reach = new ProfileCapabilities
		{
			Profile = GraphicsProfile.Reach,
			VertexShaderVersion = 512U,
			PixelShaderVersion = 512U,
			OcclusionQuery = false,
			GetBackBufferData = false,
			SeparateAlphaBlend = false,
			DestBlendSrcAlphaSat = false,
			MinMaxSrcDestBlend = false,
			MaxPrimitiveCount = 65535,
			IndexElementSize32 = false,
			MaxVertexStreams = 16,
			MaxStreamStride = 255,
			MaxVertexBufferSize = 67108863,
			MaxIndexBufferSize = 67108863,
			MaxTextureSize = 2048,
			MaxCubeSize = 512,
			MaxVolumeExtent = 0,
			MaxTextureAspectRatio = 2048,
			MaxSamplers = 16,
			MaxVertexSamplers = 0,
			MaxRenderTargets = 1,
			NonPow2Unconditional = false,
			NonPow2Cube = false,
			NonPow2Volume = false,
			ValidTextureFormats = 
			{
				SurfaceFormat.Color,
				SurfaceFormat.Bgr565,
				SurfaceFormat.Bgra5551,
				SurfaceFormat.Bgra4444,
				SurfaceFormat.Dxt1,
				SurfaceFormat.Dxt3,
				SurfaceFormat.Dxt5,
				SurfaceFormat.NormalizedByte2,
				SurfaceFormat.NormalizedByte4
			},
			ValidCubeFormats = 
			{
				SurfaceFormat.Color,
				SurfaceFormat.Bgr565,
				SurfaceFormat.Bgra5551,
				SurfaceFormat.Bgra4444,
				SurfaceFormat.Dxt1,
				SurfaceFormat.Dxt3,
				SurfaceFormat.Dxt5
			},
			ValidDepthFormats = 
			{
				DepthFormat.Depth16,
				DepthFormat.Depth24,
				DepthFormat.Depth24Stencil8
			},
			ValidVertexFormats = 
			{
				VertexElementFormat.Color,
				VertexElementFormat.Single,
				VertexElementFormat.Vector2,
				VertexElementFormat.Vector3,
				VertexElementFormat.Vector4,
				VertexElementFormat.Byte4,
				VertexElementFormat.Short2,
				VertexElementFormat.Short4,
				VertexElementFormat.NormalizedShort2,
				VertexElementFormat.NormalizedShort4
			}
		};

		// Token: 0x04000414 RID: 1044
		internal static readonly ProfileCapabilities HiDef = new ProfileCapabilities
		{
			Profile = GraphicsProfile.HiDef,
			VertexShaderVersion = 768U,
			PixelShaderVersion = 768U,
			OcclusionQuery = true,
			GetBackBufferData = true,
			SeparateAlphaBlend = true,
			DestBlendSrcAlphaSat = true,
			MinMaxSrcDestBlend = false,
			MaxPrimitiveCount = 1048575,
			IndexElementSize32 = true,
			MaxVertexStreams = 16,
			MaxStreamStride = 255,
			MaxVertexBufferSize = 67108863,
			MaxIndexBufferSize = 67108863,
			MaxTextureSize = 4096,
			MaxCubeSize = 4096,
			MaxVolumeExtent = 256,
			MaxTextureAspectRatio = 2048,
			MaxSamplers = 16,
			MaxVertexSamplers = 4,
			MaxRenderTargets = 4,
			NonPow2Unconditional = true,
			NonPow2Cube = true,
			NonPow2Volume = true,
			ValidTextureFormats = 
			{
				SurfaceFormat.Color,
				SurfaceFormat.Bgr565,
				SurfaceFormat.Bgra5551,
				SurfaceFormat.Bgra4444,
				SurfaceFormat.Dxt1,
				SurfaceFormat.Dxt3,
				SurfaceFormat.Dxt5,
				SurfaceFormat.NormalizedByte2,
				SurfaceFormat.NormalizedByte4,
				SurfaceFormat.Rgba1010102,
				SurfaceFormat.Rg32,
				SurfaceFormat.Rgba64,
				SurfaceFormat.Alpha8,
				SurfaceFormat.Single,
				SurfaceFormat.Vector2,
				SurfaceFormat.Vector4,
				SurfaceFormat.HalfSingle,
				SurfaceFormat.HalfVector2,
				SurfaceFormat.HalfVector4,
				SurfaceFormat.HdrBlendable
			},
			ValidCubeFormats = 
			{
				SurfaceFormat.Color,
				SurfaceFormat.Bgr565,
				SurfaceFormat.Bgra5551,
				SurfaceFormat.Bgra4444,
				SurfaceFormat.Dxt1,
				SurfaceFormat.Dxt3,
				SurfaceFormat.Dxt5,
				SurfaceFormat.Rgba1010102,
				SurfaceFormat.Rg32,
				SurfaceFormat.Rgba64,
				SurfaceFormat.Alpha8,
				SurfaceFormat.Single,
				SurfaceFormat.Vector2,
				SurfaceFormat.Vector4,
				SurfaceFormat.HalfSingle,
				SurfaceFormat.HalfVector2,
				SurfaceFormat.HalfVector4,
				SurfaceFormat.HdrBlendable
			},
			ValidVolumeFormats = 
			{
				SurfaceFormat.Color,
				SurfaceFormat.Bgr565,
				SurfaceFormat.Bgra5551,
				SurfaceFormat.Bgra4444,
				SurfaceFormat.Rgba1010102,
				SurfaceFormat.Rg32,
				SurfaceFormat.Rgba64,
				SurfaceFormat.Alpha8,
				SurfaceFormat.Single,
				SurfaceFormat.Vector2,
				SurfaceFormat.Vector4,
				SurfaceFormat.HalfSingle,
				SurfaceFormat.HalfVector2,
				SurfaceFormat.HalfVector4,
				SurfaceFormat.HdrBlendable
			},
			ValidVertexTextureFormats = 
			{
				SurfaceFormat.Single,
				SurfaceFormat.Vector2,
				SurfaceFormat.Vector4,
				SurfaceFormat.HalfSingle,
				SurfaceFormat.HalfVector2,
				SurfaceFormat.HalfVector4,
				SurfaceFormat.HdrBlendable
			},
			InvalidFilterFormats = 
			{
				SurfaceFormat.Single,
				SurfaceFormat.Vector2,
				SurfaceFormat.Vector4,
				SurfaceFormat.HalfSingle,
				SurfaceFormat.HalfVector2,
				SurfaceFormat.HalfVector4,
				SurfaceFormat.HdrBlendable
			},
			InvalidBlendFormats = 
			{
				SurfaceFormat.Single,
				SurfaceFormat.Vector2,
				SurfaceFormat.Vector4,
				SurfaceFormat.HalfSingle,
				SurfaceFormat.HalfVector2,
				SurfaceFormat.HalfVector4
			},
			ValidDepthFormats = 
			{
				DepthFormat.Depth16,
				DepthFormat.Depth24,
				DepthFormat.Depth24Stencil8
			},
			ValidVertexFormats = 
			{
				VertexElementFormat.Color,
				VertexElementFormat.Single,
				VertexElementFormat.Vector2,
				VertexElementFormat.Vector3,
				VertexElementFormat.Vector4,
				VertexElementFormat.Byte4,
				VertexElementFormat.Short2,
				VertexElementFormat.Short4,
				VertexElementFormat.NormalizedShort2,
				VertexElementFormat.NormalizedShort4,
				VertexElementFormat.HalfVector2,
				VertexElementFormat.HalfVector4
			}
		};
	}
}
