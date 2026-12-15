using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000140 RID: 320
	[ContentTypeWriter]
	internal class ModelWriter : BuiltinTypeWriter<ModelContent>
	{
		// Token: 0x0600079B RID: 1947 RVA: 0x00026B5C File Offset: 0x00025F5C
		protected internal override void Write(ContentWriter output, ModelContent value)
		{
			value.Write(output);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00026B70 File Offset: 0x00025F70
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(Model), targetPlatform);
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00026B90 File Offset: 0x00025F90
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(Model).Assembly;
			}
		}
	}
}
