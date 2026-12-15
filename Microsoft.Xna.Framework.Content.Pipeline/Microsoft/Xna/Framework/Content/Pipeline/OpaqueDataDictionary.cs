using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Xml;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000AE RID: 174
	[ContentSerializerCollectionItemName("Data")]
	public sealed class OpaqueDataDictionary : NamedValueDictionary<object>
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x00015CA0 File Offset: 0x000150A0
		public T GetValue<T>(string key, T defaultValue)
		{
			object obj;
			if (base.TryGetValue(key, out obj) && obj is T)
			{
				return (T)((object)obj);
			}
			return defaultValue;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00015CC8 File Offset: 0x000150C8
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public string GetContentAsXml()
		{
			if (this.contentAsXml == null)
			{
				if (base.Count == 0)
				{
					this.contentAsXml = string.Empty;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
					{
						IntermediateSerializer.Serialize<OpaqueDataDictionary>(xmlWriter, this, null);
					}
					this.contentAsXml = stringBuilder.ToString();
				}
			}
			return this.contentAsXml;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00015D44 File Offset: 0x00015144
		protected override void AddItem(string key, object value)
		{
			this.contentAsXml = null;
			base.AddItem(key, value);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00015D60 File Offset: 0x00015160
		protected override void ClearItems()
		{
			this.contentAsXml = null;
			base.ClearItems();
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00015D7C File Offset: 0x0001517C
		protected override bool RemoveItem(string key)
		{
			this.contentAsXml = null;
			return base.RemoveItem(key);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00015D98 File Offset: 0x00015198
		protected override void SetItem(string key, object value)
		{
			this.contentAsXml = null;
			base.SetItem(key, value);
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00015DB4 File Offset: 0x000151B4
		protected internal override Type DefaultSerializerType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x04000240 RID: 576
		private string contentAsXml;
	}
}
