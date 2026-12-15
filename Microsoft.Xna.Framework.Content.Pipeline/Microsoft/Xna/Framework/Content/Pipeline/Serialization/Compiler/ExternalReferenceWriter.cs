using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200012F RID: 303
	[ContentTypeWriter]
	internal class ExternalReferenceWriter<T> : ContentTypeWriter<ExternalReference<T>>
	{
		// Token: 0x06000770 RID: 1904 RVA: 0x00026444 File Offset: 0x00025844
		protected override void Initialize(ContentCompiler compiler)
		{
			this.targetWriter = compiler.GetTypeWriter(typeof(T));
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00026468 File Offset: 0x00025868
		protected internal override void Write(ContentWriter output, ExternalReference<T> value)
		{
			output.WriteExternalReference<T>(value);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0002647C File Offset: 0x0002587C
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return this.targetWriter.GetRuntimeType(targetPlatform);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00026498 File Offset: 0x00025898
		public override string GetRuntimeReader(TargetPlatform targetPlatform)
		{
			return typeof(ContentTypeReader).Namespace + ".ExternalReferenceReader";
		}

		// Token: 0x0400038A RID: 906
		private ContentTypeWriter targetWriter;
	}
}
