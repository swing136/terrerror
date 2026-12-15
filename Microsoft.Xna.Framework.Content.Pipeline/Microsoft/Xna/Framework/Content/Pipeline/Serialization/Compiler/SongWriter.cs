using System;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Media;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000153 RID: 339
	[ContentTypeWriter]
	internal class SongWriter : BuiltinTypeWriter<SongContent>
	{
		// Token: 0x060007C6 RID: 1990 RVA: 0x00026F60 File Offset: 0x00026360
		protected internal override void Write(ContentWriter output, SongContent value)
		{
			if (output == null)
			{
				throw new ArgumentNullException("ouput");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			output.Write(value.FileName);
			output.WriteObject<int>(value.Duration);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00026FA4 File Offset: 0x000263A4
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(Song), targetPlatform);
		}
	}
}
