using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200015B RID: 347
	[ContentTypeWriter]
	internal class TextureWriter : BuiltinTypeWriter<TextureContent>
	{
		// Token: 0x060007E5 RID: 2021 RVA: 0x00027704 File Offset: 0x00026B04
		protected internal override void Write(ContentWriter output, TextureContent value)
		{
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00027714 File Offset: 0x00026B14
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(Texture), targetPlatform);
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x00027734 File Offset: 0x00026B34
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(Texture).Assembly;
			}
		}
	}
}
