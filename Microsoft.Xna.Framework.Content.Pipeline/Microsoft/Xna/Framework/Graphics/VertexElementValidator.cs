using System;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020001BE RID: 446
	internal static class VertexElementValidator
	{
		// Token: 0x060009A3 RID: 2467 RVA: 0x0002F3A0 File Offset: 0x0002E7A0
		internal static int GetVertexStride(Collection<VertexElement> elements)
		{
			int num = 0;
			for (int i = 0; i < elements.Count; i++)
			{
				int num2 = elements[i].Offset + VertexElementValidator.GetTypeSize(elements[i].VertexElementFormat);
				if (num < num2)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0002F3F0 File Offset: 0x0002E7F0
		internal static void Validate(int vertexStride, Collection<VertexElement> elements)
		{
			if (vertexStride <= 0)
			{
				throw new ArgumentOutOfRangeException("vertexStride");
			}
			if ((vertexStride & 3) != 0)
			{
				throw new InvalidContentException(Resources.VertexElementOffsetNotMultipleFour);
			}
			int[] array = new int[vertexStride];
			for (int i = 0; i < vertexStride; i++)
			{
				array[i] = -1;
			}
			for (int j = 0; j < elements.Count; j++)
			{
				int offset = elements[j].Offset;
				int typeSize = VertexElementValidator.GetTypeSize(elements[j].VertexElementFormat);
				if (elements[j].VertexElementUsage < VertexElementUsage.Position || elements[j].VertexElementUsage > VertexElementUsage.TessellateFactor)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexElementBadUsage, new object[]
					{
						elements[j].VertexElementUsage,
						string.Empty
					}));
				}
				if (offset < 0 || offset + typeSize > vertexStride)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexElementOutsideStride, new object[]
					{
						elements[j].VertexElementUsage,
						elements[j].UsageIndex
					}));
				}
				if ((offset & 3) != 0)
				{
					throw new InvalidContentException(Resources.VertexElementOffsetNotMultipleFour);
				}
				for (int k = 0; k < j; k++)
				{
					if (elements[j].VertexElementUsage == elements[k].VertexElementUsage && elements[j].UsageIndex == elements[k].UsageIndex)
					{
						throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateVertexElement, new object[]
						{
							elements[j].VertexElementUsage,
							elements[j].UsageIndex
						}));
					}
				}
				for (int l = offset; l < offset + typeSize; l++)
				{
					if (array[l] >= 0)
					{
						throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexElementsOverlap, new object[]
						{
							elements[array[l]].VertexElementUsage,
							elements[array[l]].UsageIndex,
							elements[j].VertexElementUsage,
							elements[j].UsageIndex
						}));
					}
					array[l] = j;
				}
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0002F6A4 File Offset: 0x0002EAA4
		internal static void Validate(int vertexStride, Collection<VertexElement> elements, ProfileCapabilities profile)
		{
			VertexElementValidator.Validate(vertexStride, elements);
			if (vertexStride > profile.MaxStreamStride)
			{
				profile.ThrowNotSupportedException(Resources.ProfileMaxVertexStride, profile.MaxStreamStride);
			}
			if (elements.Count > profile.MaxVertexStreams)
			{
				profile.ThrowNotSupportedException(Resources.ProfileMaxVertexElements, profile.MaxVertexStreams);
			}
			for (int i = 0; i < elements.Count; i++)
			{
				if (!profile.ValidVertexFormats.Contains(elements[i].VertexElementFormat))
				{
					profile.ThrowNotSupportedException(Resources.ProfileFormatNotSupported, typeof(VertexElement).Name, elements[i].VertexElementFormat);
				}
				if (elements[i].UsageIndex < 0 || elements[i].UsageIndex >= profile.MaxVertexStreams)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexElementBadUsage, new object[]
					{
						elements[i].VertexElementUsage,
						elements[i].UsageIndex
					}));
				}
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0002F7D4 File Offset: 0x0002EBD4
		internal static int GetTypeSize(VertexElementFormat format)
		{
			switch (format)
			{
			case VertexElementFormat.Single:
				return 4;
			case VertexElementFormat.Vector2:
				return 8;
			case VertexElementFormat.Vector3:
				return 12;
			case VertexElementFormat.Vector4:
				return 16;
			case VertexElementFormat.Color:
				return 4;
			case VertexElementFormat.Byte4:
				return 4;
			case VertexElementFormat.Short2:
				return 4;
			case VertexElementFormat.Short4:
				return 8;
			case VertexElementFormat.NormalizedShort2:
				return 4;
			case VertexElementFormat.NormalizedShort4:
				return 8;
			case VertexElementFormat.HalfVector2:
				return 4;
			case VertexElementFormat.HalfVector4:
				return 8;
			default:
				return 0;
			}
		}
	}
}
