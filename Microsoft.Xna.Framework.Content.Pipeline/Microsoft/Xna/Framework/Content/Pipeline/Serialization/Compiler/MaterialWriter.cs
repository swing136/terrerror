using System;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200015E RID: 350
	[ContentTypeWriter]
	internal class MaterialWriter : ContentTypeWriter<MaterialContent>
	{
		// Token: 0x060007F5 RID: 2037 RVA: 0x00027B44 File Offset: 0x00026F44
		protected internal override void Write(ContentWriter output, MaterialContent value)
		{
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00027B54 File Offset: 0x00026F54
		public override string GetRuntimeReader(TargetPlatform targetPlatform)
		{
			return typeof(ContentTypeReader).Namespace + ".EffectReader, " + ContentTypeWriter.GetAssemblyFullName(typeof(Effect).Assembly, targetPlatform);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00027B90 File Offset: 0x00026F90
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(Effect), targetPlatform);
		}
	}
}
