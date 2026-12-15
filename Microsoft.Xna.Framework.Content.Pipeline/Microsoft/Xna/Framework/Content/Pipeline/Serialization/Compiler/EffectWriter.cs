using System;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200012D RID: 301
	[ContentTypeWriter]
	internal class EffectWriter : BuiltinTypeWriter<CompiledEffectContent>
	{
		// Token: 0x06000768 RID: 1896 RVA: 0x000262F0 File Offset: 0x000256F0
		protected internal override void Write(ContentWriter output, CompiledEffectContent value)
		{
			if (output.TargetPlatform == TargetPlatform.WindowsPhone)
			{
				throw new InvalidContentException(Resources.MobileNoEffects);
			}
			byte[] effectCode = value.GetEffectCode();
			output.Write(effectCode.Length);
			output.Write(effectCode);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00026328 File Offset: 0x00025728
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(Effect), targetPlatform);
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00026348 File Offset: 0x00025748
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(Effect).Assembly;
			}
		}
	}
}
