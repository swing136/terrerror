using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000156 RID: 342
	[ContentTypeWriter]
	internal class SpriteFontWriter : BuiltinTypeWriter<SpriteFontContent>
	{
		// Token: 0x060007D1 RID: 2001 RVA: 0x000271AC File Offset: 0x000265AC
		protected internal override void Write(ContentWriter output, SpriteFontContent value)
		{
			output.WriteObject<Texture2DContent>(value.Texture);
			output.WriteObject<List<Rectangle>>(value.Glyphs);
			output.WriteObject<List<Rectangle>>(value.Cropping);
			output.WriteObject<List<char>>(value.CharacterMap);
			output.Write(value.LineSpacing);
			output.Write(value.Spacing);
			output.WriteObject<List<Vector3>>(value.Kerning);
			output.Write(value.DefaultCharacter != null);
			if (value.DefaultCharacter != null)
			{
				output.Write(value.DefaultCharacter.Value);
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00027248 File Offset: 0x00026648
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(SpriteFont), targetPlatform);
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00027268 File Offset: 0x00026668
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(SpriteFont).Assembly;
			}
		}
	}
}
