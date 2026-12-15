using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000121 RID: 289
	internal class ArrayWriter<T> : ContentTypeWriter<T[]>
	{
		// Token: 0x06000735 RID: 1845 RVA: 0x000255A8 File Offset: 0x000249A8
		protected override void Initialize(ContentCompiler compiler)
		{
			this.elementWriter = compiler.GetTypeWriter(typeof(T));
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000255CC File Offset: 0x000249CC
		protected internal override void Write(ContentWriter output, T[] value)
		{
			output.Write(value.Length);
			foreach (T value2 in value)
			{
				output.WriteObject<T>(value2, this.elementWriter);
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00025608 File Offset: 0x00024A08
		public override string GetRuntimeReader(TargetPlatform targetPlatform)
		{
			return string.Concat(new object[]
			{
				typeof(ContentTypeReader).Namespace,
				'.',
				"ArrayReader`1[[",
				this.elementWriter.GetRuntimeType(targetPlatform),
				"]]"
			});
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00025660 File Offset: 0x00024A60
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			string runtimeType = this.elementWriter.GetRuntimeType(targetPlatform);
			int num = 0;
			for (int i = 0; i < runtimeType.Length; i++)
			{
				char c = runtimeType[i];
				if (c != ',')
				{
					switch (c)
					{
					case '[':
						num++;
						break;
					case ']':
						num--;
						break;
					}
				}
				else if (num == 0)
				{
					return runtimeType.Insert(i, "[]");
				}
			}
			return runtimeType + "[]";
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000256D8 File Offset: 0x00024AD8
		protected internal override bool ShouldCompressContent(TargetPlatform targetPlatform, object value)
		{
			return this.elementWriter.ShouldCompressContent(targetPlatform, null);
		}

		// Token: 0x04000384 RID: 900
		private ContentTypeWriter elementWriter;
	}
}
