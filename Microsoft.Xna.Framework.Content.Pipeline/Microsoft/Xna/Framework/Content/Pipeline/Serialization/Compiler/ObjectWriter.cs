using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000142 RID: 322
	[ContentTypeWriter]
	internal class ObjectWriter : ContentTypeWriter
	{
		// Token: 0x060007A3 RID: 1955 RVA: 0x00026C50 File Offset: 0x00026050
		public ObjectWriter() : base(typeof(object))
		{
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00026C70 File Offset: 0x00026070
		protected internal override void Write(ContentWriter output, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00026C84 File Offset: 0x00026084
		public override string GetRuntimeReader(TargetPlatform targetPlatform)
		{
			throw new NotSupportedException();
		}
	}
}
