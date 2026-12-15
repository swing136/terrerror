using System;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000155 RID: 341
	[ContentTypeWriter]
	internal class SoundEffectWriter : BuiltinTypeWriter<SoundEffectContent>
	{
		// Token: 0x060007CD RID: 1997 RVA: 0x000270AC File Offset: 0x000264AC
		protected internal override void Write(ContentWriter output, SoundEffectContent value)
		{
			if (output == null)
			{
				throw new ArgumentNullException("ouput");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			output.Write(value.Format.Count);
			byte[] array = new byte[value.Format.Count];
			value.Format.CopyTo(array, 0);
			output.Write(array);
			output.Write(value.Data.Count);
			byte[] array2 = new byte[value.Data.Count];
			value.Data.CopyTo(array2, 0);
			output.Write(array2);
			output.Write(value.LoopStart);
			output.Write(value.LoopLength);
			output.Write(value.Duration);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00027168 File Offset: 0x00026568
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(SoundEffect), targetPlatform);
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00027188 File Offset: 0x00026588
		protected internal override bool ShouldCompressContent(TargetPlatform targetPlatform, object value)
		{
			return false;
		}
	}
}
