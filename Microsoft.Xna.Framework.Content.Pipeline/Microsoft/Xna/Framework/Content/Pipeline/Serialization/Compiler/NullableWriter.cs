using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000141 RID: 321
	[ContentTypeWriter]
	internal class NullableWriter<T> : BuiltinTypeWriter<T?> where T : struct
	{
		// Token: 0x0600079F RID: 1951 RVA: 0x00026BC0 File Offset: 0x00025FC0
		protected override void Initialize(ContentCompiler compiler)
		{
			this.underlyingTypeWriter = compiler.GetTypeWriter(typeof(T));
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00026BE4 File Offset: 0x00025FE4
		protected internal override void Write(ContentWriter output, T? value)
		{
			output.Write(value != null);
			if (value != null)
			{
				output.WriteRawObject<T>(value.Value, this.underlyingTypeWriter);
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00026C1C File Offset: 0x0002601C
		protected internal override void Write(ContentWriter output, object value)
		{
			if (value == null)
			{
				output.Write(false);
				return;
			}
			base.Write(output, value);
		}

		// Token: 0x0400038C RID: 908
		private ContentTypeWriter underlyingTypeWriter;
	}
}
