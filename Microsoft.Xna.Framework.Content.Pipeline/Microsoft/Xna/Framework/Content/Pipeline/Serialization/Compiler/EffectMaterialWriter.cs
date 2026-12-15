using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200012C RID: 300
	[ContentTypeWriter]
	internal class EffectMaterialWriter : BuiltinTypeWriter<EffectMaterialContent>
	{
		// Token: 0x06000764 RID: 1892 RVA: 0x00026174 File Offset: 0x00025574
		protected internal override void Write(ContentWriter output, EffectMaterialContent value)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.CompiledEffect == null)
			{
				throw new InvalidContentException(Resources.NullCompiledEffect);
			}
			output.WriteExternalReference<CompiledEffectContent>(value.CompiledEffect);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (KeyValuePair<string, object> keyValuePair in value.OpaqueData)
			{
				if (!(keyValuePair.Key == "Effect") && !(keyValuePair.Key == "CompiledEffect"))
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			foreach (KeyValuePair<string, ExternalReference<TextureContent>> keyValuePair2 in value.Textures)
			{
				dictionary.Add(keyValuePair2.Key, keyValuePair2.Value);
			}
			output.WriteObject<Dictionary<string, object>>(dictionary);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000262A0 File Offset: 0x000256A0
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(EffectMaterial), targetPlatform);
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x000262C0 File Offset: 0x000256C0
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(Effect).Assembly;
			}
		}
	}
}
