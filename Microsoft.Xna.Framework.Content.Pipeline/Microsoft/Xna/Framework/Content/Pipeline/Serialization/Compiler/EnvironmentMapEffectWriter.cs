using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000126 RID: 294
	[ContentTypeWriter]
	internal class EnvironmentMapEffectWriter : BuiltinTypeWriter<EnvironmentMapMaterialContent>
	{
		// Token: 0x0600074A RID: 1866 RVA: 0x00025A3C File Offset: 0x00024E3C
		protected internal override void Write(ContentWriter output, EnvironmentMapMaterialContent value)
		{
			output.WriteExternalReference<TextureContent>(value.Texture);
			output.WriteExternalReference<TextureContent>(value.EnvironmentMap);
			output.Write(value.EnvironmentMapAmount.GetValueOrDefault(1f));
			output.Write(value.EnvironmentMapSpecular.GetValueOrDefault(Vector3.Zero));
			output.Write(value.FresnelFactor.GetValueOrDefault(1f));
			output.Write(value.DiffuseColor.GetValueOrDefault(Vector3.One));
			output.Write(value.EmissiveColor.GetValueOrDefault(Vector3.Zero));
			output.Write(value.Alpha.GetValueOrDefault(1f));
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00025AFC File Offset: 0x00024EFC
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(EnvironmentMapEffect), targetPlatform);
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x00025B1C File Offset: 0x00024F1C
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(EnvironmentMapEffect).Assembly;
			}
		}
	}
}
