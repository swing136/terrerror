using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace Open.Nat
{
	// Token: 0x02000029 RID: 41
	internal static class StreamExtensions
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00005618 File Offset: 0x00003818
		internal static string ReadAsMany(this StreamReader stream, int bytesToRead)
		{
			char[] array = new char[bytesToRead];
			stream.ReadBlock(array, 0, bytesToRead);
			return new string(array);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000563C File Offset: 0x0000383C
		internal static string GetXmlElementText(this XmlNode node, string elementName)
		{
			XmlElement xmlElement = node[elementName];
			if (xmlElement == null)
			{
				return string.Empty;
			}
			return xmlElement.InnerText;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005660 File Offset: 0x00003860
		internal static bool ContainsIgnoreCase(this string s, string pattern)
		{
			return s.IndexOf(pattern, StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005670 File Offset: 0x00003870
		internal static void LogInfo(this TraceSource source, string format, params object[] args)
		{
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005672 File Offset: 0x00003872
		internal static void LogWarn(this TraceSource source, string format, params object[] args)
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005674 File Offset: 0x00003874
		internal static void LogError(this TraceSource source, string format, params object[] args)
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005678 File Offset: 0x00003878
		public static Task<TResult> TimeoutAfter<TResult>(this Task<TResult> task, TimeSpan timeout)
		{
			CancellationTokenSource timeoutCancellationTokenSource = new CancellationTokenSource();
			return TaskExtension.WhenAny(new Task[]
			{
				task,
				TaskExtension.Delay(timeout, timeoutCancellationTokenSource.Token)
			}).ContinueWith<Task<TResult>>(delegate(Task<Task> t)
			{
				if (t.Result == task)
				{
					timeoutCancellationTokenSource.Cancel();
					return task;
				}
				throw new TimeoutException("The operation has timed out. The network is broken, router has gone or is too busy.");
			}).Unwrap<TResult>();
		}
	}
}
