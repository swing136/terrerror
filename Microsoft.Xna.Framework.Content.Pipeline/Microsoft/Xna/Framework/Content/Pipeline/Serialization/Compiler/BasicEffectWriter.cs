using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000123 RID: 291
	[ContentTypeWriter]
	internal class BasicEffectWriter : BuiltinTypeWriter<BasicMaterialContent>
	{
		// Token: 0x0600073E RID: 1854 RVA: 0x000257A4 File Offset: 0x00024BA4
		protected internal override void Write(ContentWriter output, BasicMaterialContent value)
		{
			output.WriteExternalReference<TextureContent>(value.Texture);
			output.Write(value.DiffuseColor.GetValueOrDefault(Vector3.One));
			output.Write(value.EmissiveColor.GetValueOrDefault(Vector3.Zero));
			output.Write(value.SpecularColor.GetValueOrDefault(Vector3.One));
			output.Write(value.SpecularPower.GetValueOrDefault(16f));
			output.Write(value.Alpha.GetValueOrDefault(1f));
			output.Write(value.VertexColorEnabled.GetValueOrDefault(false));
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00025854 File Offset: 0x00024C54
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(BasicEffect), targetPlatform);
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00025874 File Offset: 0x00024C74
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(BasicEffect).Assembly;
			}
		}
	}
}
