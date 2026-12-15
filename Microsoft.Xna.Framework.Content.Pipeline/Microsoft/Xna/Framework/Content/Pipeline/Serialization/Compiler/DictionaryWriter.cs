using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200012B RID: 299
	[ContentTypeWriter]
	internal class DictionaryWriter<Key, Value> : BuiltinTypeWriter<Dictionary<Key, Value>>
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x0002608C File Offset: 0x0002548C
		protected override void Initialize(ContentCompiler compiler)
		{
			this.keyWriter = compiler.GetTypeWriter(typeof(Key));
			this.valueWriter = compiler.GetTypeWriter(typeof(Value));
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x000260C8 File Offset: 0x000254C8
		protected internal override void Write(ContentWriter output, Dictionary<Key, Value> value)
		{
			output.Write(value.Count);
			foreach (KeyValuePair<Key, Value> keyValuePair in value)
			{
				output.WriteObject<Key>(keyValuePair.Key, this.keyWriter);
				output.WriteObject<Value>(keyValuePair.Value, this.valueWriter);
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00026150 File Offset: 0x00025550
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000386 RID: 902
		private ContentTypeWriter keyWriter;

		// Token: 0x04000387 RID: 903
		private ContentTypeWriter valueWriter;
	}
}
