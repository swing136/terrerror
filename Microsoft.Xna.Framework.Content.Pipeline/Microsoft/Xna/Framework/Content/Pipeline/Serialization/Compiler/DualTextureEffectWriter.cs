using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000125 RID: 293
	[ContentTypeWriter]
	internal class DualTextureEffectWriter : BuiltinTypeWriter<DualTextureMaterialContent>
	{
		// Token: 0x06000746 RID: 1862 RVA: 0x00025980 File Offset: 0x00024D80
		protected internal override void Write(ContentWriter output, DualTextureMaterialContent value)
		{
			output.WriteExternalReference<TextureContent>(value.Texture);
			output.WriteExternalReference<TextureContent>(value.Texture2);
			output.Write(value.DiffuseColor.GetValueOrDefault(Vector3.One));
			output.Write(value.Alpha.GetValueOrDefault(1f));
			output.Write(value.VertexColorEnabled.GetValueOrDefault(false));
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000259EC File Offset: 0x00024DEC
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(DualTextureEffect), targetPlatform);
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00025A0C File Offset: 0x00024E0C
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(DualTextureEffect).Assembly;
			}
		}
	}
}
