using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D0 RID: 208
	public static class VertexChannelNames
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x00019880 File Offset: 0x00018C80
		public static string Normal()
		{
			return VertexChannelNames.Normal(0);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00019894 File Offset: 0x00018C94
		public static string Normal(int usageIndex)
		{
			return VertexChannelNames.EncodeName(VertexElementUsage.Normal, usageIndex);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000198A8 File Offset: 0x00018CA8
		public static string Color(int usageIndex)
		{
			return VertexChannelNames.EncodeName(VertexElementUsage.Color, usageIndex);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000198BC File Offset: 0x00018CBC
		public static string TextureCoordinate(int usageIndex)
		{
			return VertexChannelNames.EncodeName(VertexElementUsage.TextureCoordinate, usageIndex);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000198D0 File Offset: 0x00018CD0
		public static string Tangent(int usageIndex)
		{
			return VertexChannelNames.EncodeName(VertexElementUsage.Tangent, usageIndex);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000198E4 File Offset: 0x00018CE4
		public static string Binormal(int usageIndex)
		{
			return VertexChannelNames.EncodeName(VertexElementUsage.Binormal, usageIndex);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000198F8 File Offset: 0x00018CF8
		public static string Weights()
		{
			return VertexChannelNames.Weights(0);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001990C File Offset: 0x00018D0C
		public static string Weights(int usageIndex)
		{
			return VertexChannelNames.EncodeName("Weights", usageIndex);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00019924 File Offset: 0x00018D24
		public static string EncodeName(string baseName, int usageIndex)
		{
			if (string.IsNullOrEmpty(baseName))
			{
				throw new ArgumentNullException("baseName");
			}
			if (usageIndex < 0)
			{
				throw new ArgumentOutOfRangeException("usageIndex");
			}
			return baseName + usageIndex.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00019968 File Offset: 0x00018D68
		public static string EncodeName(VertexElementUsage vertexElementUsage, int usageIndex)
		{
			return VertexChannelNames.EncodeName(vertexElementUsage.ToString(), usageIndex);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00019988 File Offset: 0x00018D88
		public static string DecodeBaseName(string encodedName)
		{
			if (string.IsNullOrEmpty(encodedName))
			{
				throw new ArgumentNullException("encodedName");
			}
			return encodedName.TrimEnd("0123456789".ToCharArray());
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000199B8 File Offset: 0x00018DB8
		public static int DecodeUsageIndex(string encodedName)
		{
			if (string.IsNullOrEmpty(encodedName))
			{
				throw new ArgumentNullException("encodedName");
			}
			int length = VertexChannelNames.DecodeBaseName(encodedName).Length;
			if (length >= encodedName.Length)
			{
				return 0;
			}
			return int.Parse(encodedName.Substring(length), CultureInfo.InvariantCulture);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00019A00 File Offset: 0x00018E00
		public static bool TryDecodeUsage(string encodedName, out VertexElementUsage usage)
		{
			if (string.IsNullOrEmpty(encodedName))
			{
				throw new ArgumentNullException("encodedName");
			}
			if (VertexChannelNames.nameToUsage == null)
			{
				VertexChannelNames.nameToUsage = new Dictionary<string, VertexElementUsage>();
				foreach (object obj in Enum.GetValues(typeof(VertexElementUsage)))
				{
					VertexElementUsage vertexElementUsage = (VertexElementUsage)obj;
					VertexChannelNames.nameToUsage.Add(Enum.GetName(typeof(VertexElementUsage), vertexElementUsage), vertexElementUsage);
				}
			}
			return VertexChannelNames.nameToUsage.TryGetValue(VertexChannelNames.DecodeBaseName(encodedName), out usage);
		}

		// Token: 0x04000285 RID: 645
		private static Dictionary<string, VertexElementUsage> nameToUsage;
	}
}
