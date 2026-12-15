using System;
using System.Xml;

namespace Open.Nat
{
	// Token: 0x02000023 RID: 35
	internal abstract class ResponseMessageBase
	{
		// Token: 0x060000BB RID: 187 RVA: 0x00004365 File Offset: 0x00002565
		protected ResponseMessageBase(XmlDocument response, string serviceType, string typeName)
		{
			this._document = response;
			this.ServiceType = serviceType;
			this._typeName = typeName;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004384 File Offset: 0x00002584
		protected XmlNode GetNode()
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(this._document.NameTable);
			xmlNamespaceManager.AddNamespace("responseNs", this.ServiceType);
			string typeName = this._typeName;
			string str = typeName.Substring(0, typeName.Length - "Message".Length);
			XmlNode xmlNode = this._document.SelectSingleNode("//responseNs:" + str, xmlNamespaceManager);
			if (xmlNode == null)
			{
				throw new InvalidOperationException("The response is invalid: " + str);
			}
			return xmlNode;
		}

		// Token: 0x04000058 RID: 88
		private readonly XmlDocument _document;

		// Token: 0x04000059 RID: 89
		protected string ServiceType;

		// Token: 0x0400005A RID: 90
		private readonly string _typeName;
	}
}
