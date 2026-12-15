using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000130 RID: 304
	[ContentTypeWriter]
	internal class IndexBufferWriter : BuiltinTypeWriter<IndexCollection>
	{
		// Token: 0x06000775 RID: 1909 RVA: 0x000264D4 File Offset: 0x000258D4
		protected internal override void Write(ContentWriter output, IndexCollection value)
		{
			if (value.Count == 0)
			{
				throw new InvalidContentException(Resources.ZeroSizeIndexBuffer);
			}
			bool flag = true;
			foreach (int num in value)
			{
				if (num > 65534)
				{
					flag = false;
					break;
				}
			}
			int num2 = value.Count * (flag ? 2 : 4);
			ProfileCapabilities instance = ProfileCapabilities.GetInstance(output.TargetProfile);
			if (!flag && !instance.IndexElementSize32)
			{
				instance.ThrowNotSupportedException(Resources.ProfileNoIndexElementSize32);
			}
			if (num2 > instance.MaxIndexBufferSize)
			{
				instance.ThrowNotSupportedException(Resources.ProfileTooBig, typeof(IndexBuffer).Name, instance.MaxIndexBufferSize, num2);
			}
			output.Write(flag);
			output.Write(num2);
			foreach (int num3 in value)
			{
				switch (output.TargetPlatform)
				{
				case TargetPlatform.Windows:
				case TargetPlatform.WindowsPhone:
					output.Write((byte)(num3 & 255));
					output.Write((byte)(num3 >> 8 & 255));
					if (!flag)
					{
						output.Write((byte)(num3 >> 16 & 255));
						output.Write((byte)(num3 >> 24 & 255));
					}
					break;
				case TargetPlatform.Xbox360:
					if (!flag)
					{
						output.Write((byte)(num3 >> 24 & 255));
						output.Write((byte)(num3 >> 16 & 255));
					}
					output.Write((byte)(num3 >> 8 & 255));
					output.Write((byte)(num3 & 255));
					break;
				default:
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000266B4 File Offset: 0x00025AB4
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(IndexBuffer), targetPlatform);
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x000266D4 File Offset: 0x00025AD4
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(IndexBuffer).Assembly;
			}
		}
	}
}
