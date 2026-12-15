using System;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000122 RID: 290
	internal abstract class BuiltinTypeWriter<T> : ContentTypeWriter<T>
	{
		// Token: 0x0600073B RID: 1851 RVA: 0x00025708 File Offset: 0x00024B08
		public override string GetRuntimeReader(TargetPlatform targetPlatform)
		{
			string @namespace = typeof(ContentTypeReader).Namespace;
			string text = base.GetType().Name.Replace("Writer", "Reader");
			text += base.GetGenericArgumentRuntimeTypes(targetPlatform);
			Assembly runtimeAssembly = this.RuntimeAssembly;
			if (runtimeAssembly != null)
			{
				text = text + ", " + ContentTypeWriter.GetAssemblyFullName(runtimeAssembly, targetPlatform);
			}
			return @namespace + '.' + text;
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x00025780 File Offset: 0x00024B80
		protected virtual Assembly RuntimeAssembly
		{
			get
			{
				return null;
			}
		}
	}
}
