using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Open.Nat
{
	// Token: 0x02000024 RID: 36
	internal class SoapClient
	{
		// Token: 0x060000BD RID: 189 RVA: 0x000043FE File Offset: 0x000025FE
		public SoapClient(Uri url, string serviceType)
		{
			this._url = url;
			this._serviceType = serviceType;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004414 File Offset: 0x00002614
		public Task<XmlDocument> InvokeAsync(string operationName, IDictionary<string, object> args)
		{
			byte[] messageBody = this.BuildMessageBody(operationName, args);
			HttpWebRequest request = this.BuildHttpWebRequest(operationName, messageBody);
			Task<WebResponse> task2;
			if (messageBody.Length != 0)
			{
				Stream requestStream = null;
				task2 = Task.Factory.FromAsync<Stream>(new Func<AsyncCallback, object, IAsyncResult>(request.BeginGetRequestStream), new Func<IAsyncResult, Stream>(request.EndGetRequestStream), null).ContinueWith<Task>(delegate(Task<Stream> requestSteamTask)
				{
					requestStream = requestSteamTask.Result;
					return Task.Factory.FromAsync<byte[], int, int>(new Func<byte[], int, int, AsyncCallback, object, IAsyncResult>(requestStream.BeginWrite), new Action<IAsyncResult>(requestStream.EndWrite), messageBody, 0, messageBody.Length, null);
				}).Unwrap().ContinueWith<Task<WebResponse>>(delegate(Task streamWriteTask)
				{
					requestStream.Close();
					return SoapClient.GetWebResponse(request);
				}).Unwrap<WebResponse>();
			}
			else
			{
				task2 = SoapClient.GetWebResponse(request);
			}
			return task2.ContinueWith<XmlDocument>(delegate(Task<WebResponse> task)
			{
				XmlDocument xmlDocument;
				using (WebResponse result = task.Result)
				{
					Stream responseStream = result.GetResponseStream();
					long contentLength = result.ContentLength;
					StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8);
					string text = (contentLength != -1L) ? streamReader.ReadAsMany((int)contentLength) : streamReader.ReadToEnd();
					xmlDocument = this.GetXmlDocument(text.Trim());
				}
				return xmlDocument;
			});
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000044F4 File Offset: 0x000026F4
		private static Task<WebResponse> GetWebResponse(WebRequest request)
		{
			return Task.Factory.FromAsync<WebResponse>(new Func<AsyncCallback, object, IAsyncResult>(request.BeginGetResponse), new Func<IAsyncResult, WebResponse>(request.EndGetResponse), null).ContinueWith<WebResponse>(delegate(Task<WebResponse> task)
			{
				WebResponse webResponse;
				if (!task.IsFaulted)
				{
					webResponse = task.Result;
				}
				else
				{
					WebException ex = task.Exception.InnerException as WebException;
					if (ex == null)
					{
						throw task.Exception;
					}
					webResponse = (ex.Response as HttpWebResponse);
					if (webResponse == null)
					{
						throw task.Exception;
					}
				}
				return webResponse;
			});
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000454C File Offset: 0x0000274C
		private HttpWebRequest BuildHttpWebRequest(string operationName, byte[] messageBody)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this._url);
			httpWebRequest.KeepAlive = false;
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "text/xml; charset=\"utf-8\"";
			httpWebRequest.Headers.Add("SOAPACTION", string.Concat(new string[]
			{
				"\"",
				this._serviceType,
				"#",
				operationName,
				"\""
			}));
			httpWebRequest.ContentLength = (long)messageBody.Length;
			return httpWebRequest;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000045D4 File Offset: 0x000027D4
		private byte[] BuildMessageBody(string operationName, IEnumerable<KeyValuePair<string, object>> args)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<s:Envelope ");
			stringBuilder.AppendLine("   xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\" ");
			stringBuilder.AppendLine("   s:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\">");
			stringBuilder.AppendLine("   <s:Body>");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"\t  <u:",
				operationName,
				" xmlns:u=\"",
				this._serviceType,
				"\">"
			}));
			foreach (KeyValuePair<string, object> keyValuePair in args)
			{
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"\t\t <",
					keyValuePair.Key,
					">",
					Convert.ToString(keyValuePair.Value, CultureInfo.InvariantCulture),
					"</",
					keyValuePair.Key,
					">"
				}));
			}
			stringBuilder.AppendLine("\t  </u:" + operationName + ">");
			stringBuilder.AppendLine("   </s:Body>");
			stringBuilder.Append("</s:Envelope>\r\n\r\n");
			string s = stringBuilder.ToString();
			return Encoding.UTF8.GetBytes(s);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004720 File Offset: 0x00002920
		private XmlDocument GetXmlDocument(string response)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(response);
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("errorNs", "urn:schemas-upnp-org:control-1-0");
			XmlNode node;
			if ((node = xmlDocument.SelectSingleNode("//errorNs:UPnPError", xmlNamespaceManager)) != null)
			{
				int num = Convert.ToInt32(node.GetXmlElementText("errorCode"), CultureInfo.InvariantCulture);
				string xmlElementText = node.GetXmlElementText("errorDescription");
				NatDiscoverer.TraceSource.LogWarn("Server failed with error: {0} - {1}", new object[]
				{
					num,
					xmlElementText
				});
				throw new MappingException(num, xmlElementText);
			}
			return xmlDocument;
		}

		// Token: 0x0400005B RID: 91
		private readonly string _serviceType;

		// Token: 0x0400005C RID: 92
		private readonly Uri _url;
	}
}
