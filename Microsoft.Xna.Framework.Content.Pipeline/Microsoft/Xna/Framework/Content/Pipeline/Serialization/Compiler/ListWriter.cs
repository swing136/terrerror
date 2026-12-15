using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000131 RID: 305
	[ContentTypeWriter]
	internal class ListWriter<T> : BuiltinTypeWriter<List<T>>
	{
		// Token: 0x06000779 RID: 1913 RVA: 0x00026704 File Offset: 0x00025B04
		protected override void Initialize(ContentCompiler compiler)
		{
			this.elementWriter = compiler.GetTypeWriter(typeof(T));
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00026728 File Offset: 0x00025B28
		protected internal override void Write(ContentWriter output, List<T> value)
		{
			output.Write(value.Count);
			foreach (T value2 in value)
			{
				output.WriteObject<T>(value2, this.elementWriter);
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00026794 File Offset: 0x00025B94
		protected internal override bool ShouldCompressContent(TargetPlatform targetPlatform, object value)
		{
			return this.elementWriter.ShouldCompressContent(targetPlatform, null);
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x000267B0 File Offset: 0x00025BB0
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400038B RID: 907
		private ContentTypeWriter elementWriter;
	}
}
