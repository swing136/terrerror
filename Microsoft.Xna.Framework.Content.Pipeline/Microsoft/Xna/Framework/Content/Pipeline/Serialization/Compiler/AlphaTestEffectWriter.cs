using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000124 RID: 292
	[ContentTypeWriter]
	internal class AlphaTestEffectWriter : BuiltinTypeWriter<AlphaTestMaterialContent>
	{
		// Token: 0x06000742 RID: 1858 RVA: 0x000258A4 File Offset: 0x00024CA4
		protected internal override void Write(ContentWriter output, AlphaTestMaterialContent value)
		{
			output.WriteExternalReference<TextureContent>(value.Texture);
			output.Write((int)value.AlphaFunction.GetValueOrDefault(CompareFunction.Greater));
			output.Write(value.ReferenceAlpha.GetValueOrDefault(0));
			output.Write(value.DiffuseColor.GetValueOrDefault(Vector3.One));
			output.Write(value.Alpha.GetValueOrDefault(1f));
			output.Write(value.VertexColorEnabled.GetValueOrDefault(false));
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00025930 File Offset: 0x00024D30
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(AlphaTestEffect), targetPlatform);
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00025950 File Offset: 0x00024D50
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(AlphaTestEffect).Assembly;
			}
		}
	}
}
