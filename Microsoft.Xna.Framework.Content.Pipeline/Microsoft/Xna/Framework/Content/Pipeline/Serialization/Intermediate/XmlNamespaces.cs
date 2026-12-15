using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000166 RID: 358
	internal class XmlNamespaces
	{
		// Token: 0x06000846 RID: 2118 RVA: 0x00028F1C File Offset: 0x0002831C
		public XmlNamespaces(IntermediateWriter writer)
		{
			this.writer = writer;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00028F5C File Offset: 0x0002835C
		public void WriteNamespaces(object value)
		{
			this.ScanObject(null, value);
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			foreach (string text in this.namespaces)
			{
				int num = text.LastIndexOf('.');
				string text2 = text.Substring(num + 1);
				if (!(text2 == text) && !dictionary.ContainsKey(text2))
				{
					this.writer.Xml.WriteAttributeString("xmlns", text2, null, text);
					dictionary.Add(text2, true);
				}
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00029008 File Offset: 0x00028408
		private void ScanObject(ContentTypeSerializer typeSerializer, object value)
		{
			if (value == null)
			{
				return;
			}
			Type type = value.GetType();
			if (!type.IsValueType)
			{
				if (this.seenObjects.ContainsKey(value))
				{
					return;
				}
				this.seenObjects.Add(value, true);
			}
			if (typeSerializer == null || type != typeSerializer.BoxedTargetType)
			{
				this.RecordType(type);
				typeSerializer = this.writer.Serializer.GetTypeSerializer(type);
			}
			typeSerializer.ScanChildren(this.writer.Serializer, new ContentTypeSerializer.ChildCallback(this.ScanObject), value);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00029090 File Offset: 0x00028490
		private void RecordType(Type type)
		{
			if (type.IsArray)
			{
				type = type.GetElementType();
			}
			string @namespace = type.Namespace;
			if (string.IsNullOrEmpty(@namespace))
			{
				return;
			}
			if (!this.seenNamespaces.ContainsKey(@namespace))
			{
				this.seenNamespaces.Add(@namespace, true);
				this.namespaces.Add(@namespace);
			}
			if (type.IsGenericType)
			{
				foreach (Type type2 in type.GetGenericArguments())
				{
					this.RecordType(type2);
				}
			}
		}

		// Token: 0x040003A9 RID: 937
		private IntermediateWriter writer;

		// Token: 0x040003AA RID: 938
		private Dictionary<object, bool> seenObjects = new Dictionary<object, bool>(new ReferenceEqualityComparer<object>());

		// Token: 0x040003AB RID: 939
		private Dictionary<string, bool> seenNamespaces = new Dictionary<string, bool>();

		// Token: 0x040003AC RID: 940
		private List<string> namespaces = new List<string>();
	}
}
