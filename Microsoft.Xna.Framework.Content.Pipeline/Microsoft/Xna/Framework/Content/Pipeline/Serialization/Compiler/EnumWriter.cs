using System;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200012E RID: 302
	internal class EnumWriter<T> : ContentTypeWriter<T> where T : struct, IConvertible
	{
		// Token: 0x0600076C RID: 1900 RVA: 0x00026378 File Offset: 0x00025778
		protected override void Initialize(ContentCompiler compiler)
		{
			this.underlyingTypeWriter = compiler.GetTypeWriter(this.underlyingType);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00026398 File Offset: 0x00025798
		protected internal override void Write(ContentWriter output, T value)
		{
			object value2 = value.ToType(this.underlyingType, CultureInfo.InvariantCulture);
			output.WriteRawObject<object>(value2, this.underlyingTypeWriter);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000263CC File Offset: 0x000257CC
		public override string GetRuntimeReader(TargetPlatform targetPlatform)
		{
			return string.Concat(new object[]
			{
				typeof(ContentTypeReader).Namespace,
				'.',
				"EnumReader`1[[",
				this.GetRuntimeType(targetPlatform),
				"]]"
			});
		}

		// Token: 0x04000388 RID: 904
		private Type underlyingType = Enum.GetUnderlyingType(typeof(T));

		// Token: 0x04000389 RID: 905
		private ContentTypeWriter underlyingTypeWriter;
	}
}
