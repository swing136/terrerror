using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000127 RID: 295
	[ContentTypeWriter]
	internal class SkinnedEffectWriter : BuiltinTypeWriter<SkinnedMaterialContent>
	{
		// Token: 0x0600074E RID: 1870 RVA: 0x00025B4C File Offset: 0x00024F4C
		protected internal override void Write(ContentWriter output, SkinnedMaterialContent value)
		{
			output.WriteExternalReference<TextureContent>(value.Texture);
			output.Write(value.WeightsPerVertex.GetValueOrDefault(4));
			output.Write(value.DiffuseColor.GetValueOrDefault(Vector3.One));
			output.Write(value.EmissiveColor.GetValueOrDefault(Vector3.Zero));
			output.Write(value.SpecularColor.GetValueOrDefault(Vector3.One));
			output.Write(value.SpecularPower.GetValueOrDefault(16f));
			output.Write(value.Alpha.GetValueOrDefault(1f));
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00025BFC File Offset: 0x00024FFC
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(SkinnedEffect), targetPlatform);
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00025C1C File Offset: 0x0002501C
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(SkinnedEffect).Assembly;
			}
		}
	}
}
