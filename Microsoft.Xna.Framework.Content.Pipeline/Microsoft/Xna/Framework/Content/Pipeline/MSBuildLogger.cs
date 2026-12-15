using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000094 RID: 148
	internal class MSBuildLogger : ContentBuildLogger
	{
		// Token: 0x060002E9 RID: 745 RVA: 0x00012BE0 File Offset: 0x00011FE0
		public MSBuildLogger(TaskLoggingHelper msbuildLog)
		{
			this.msbuildLog = msbuildLog;
			string name = string.Format(CultureInfo.InvariantCulture, "Local\\Microsoft.Xna.GameStudio.ContentPipeline.CancelBuildEvent+{0}", new object[]
			{
				Process.GetCurrentProcess().Id
			});
			try
			{
				this.cancelBuildEvent = EventWaitHandle.OpenExisting(name);
			}
			catch (WaitHandleCannotBeOpenedException)
			{
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00012C54 File Offset: 0x00012054
		private void ThrowIfCancelled()
		{
			if (this.cancelBuildEvent != null && this.cancelBuildEvent.WaitOne(0, false))
			{
				this.msbuildLog.LogMessage(MessageImportance.High, Resources.BuildCancelled, new object[0]);
				throw new CancelBuildException();
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00012C98 File Offset: 0x00012098
		public override void LogMessage(string message, params object[] messageArgs)
		{
			this.ThrowIfCancelled();
			this.msbuildLog.LogMessage(MessageImportance.Normal, "{0}", new object[]
			{
				string.Format(CultureInfo.CurrentCulture, message, messageArgs)
			});
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00012CD4 File Offset: 0x000120D4
		public override void LogImportantMessage(string message, params object[] messageArgs)
		{
			this.ThrowIfCancelled();
			this.msbuildLog.LogMessage(MessageImportance.High, "{0}", new object[]
			{
				string.Format(CultureInfo.CurrentCulture, message, messageArgs)
			});
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00012D10 File Offset: 0x00012110
		public override void LogWarning(string helpLink, ContentIdentity contentIdentity, string message, params object[] messageArgs)
		{
			string text = string.Format(CultureInfo.CurrentCulture, message, messageArgs);
			int lineNumber = 0;
			int columnNumber = 0;
			MSBuildLogger.ParseFragmentIdentifier(contentIdentity, ref text, ref lineNumber, ref columnNumber);
			this.msbuildLog.LogWarning(null, null, helpLink, base.GetCurrentFilename(contentIdentity), lineNumber, columnNumber, 0, 0, "{0}", new object[]
			{
				text
			});
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00012D68 File Offset: 0x00012168
		public void LogError(Exception exception)
		{
			int lineNumber = 0;
			int columnNumber = 0;
			ContentIdentity contentIdentity = null;
			InvalidContentException ex = exception as InvalidContentException;
			string text;
			if (ex != null)
			{
				text = ex.Message;
				contentIdentity = ex.ContentIdentity;
				MSBuildLogger.ParseFragmentIdentifier(contentIdentity, ref text, ref lineNumber, ref columnNumber);
			}
			else if (exception is PipelineException)
			{
				text = exception.Message;
			}
			else
			{
				text = MSBuildLogger.ErrorStringFromException(exception);
			}
			this.msbuildLog.LogError(null, null, exception.HelpLink, base.GetCurrentFilename(contentIdentity), lineNumber, columnNumber, 0, 0, "{0}", new object[]
			{
				text
			});
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00012DEC File Offset: 0x000121EC
		private static string ErrorStringFromException(Exception exception)
		{
			Exception ex = exception;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			while (ex != null)
			{
				string text = stringBuilder.ToString();
				string format;
				if (ex == exception)
				{
					format = Resources.ContentPipelineException;
				}
				else
				{
					format = Resources.ContentPipelineInnerException;
					stringBuilder2.Append(Environment.NewLine);
				}
				stringBuilder2.Append(text);
				stringBuilder2.Append(string.Format(CultureInfo.CurrentCulture, format, new object[]
				{
					ex.GetType().Name,
					ex.Message
				}));
				if (ex.StackTrace != null)
				{
					string str = ex.StackTrace.Replace(Environment.NewLine, Environment.NewLine + text);
					stringBuilder2.Append(Environment.NewLine + text + str);
				}
				ex = ex.InnerException;
				stringBuilder.Append('\t');
			}
			return stringBuilder2.ToString();
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00012EC8 File Offset: 0x000122C8
		private static void ParseFragmentIdentifier(ContentIdentity contentIdentity, ref string message, ref int lineNumber, ref int columnNumber)
		{
			if (contentIdentity == null)
			{
				return;
			}
			string fragmentIdentifier = contentIdentity.FragmentIdentifier;
			if (string.IsNullOrEmpty(fragmentIdentifier))
			{
				return;
			}
			Match match = MSBuildLogger.parseFragmentIdentifier.Match(fragmentIdentifier);
			if (!match.Success)
			{
				message = message + Environment.NewLine + string.Format(CultureInfo.CurrentCulture, Resources.FragmentIdentifier, new object[]
				{
					contentIdentity.FragmentIdentifier
				});
				return;
			}
			string value = match.Groups[1].Value;
			string value2 = match.Groups[2].Value;
			lineNumber = int.Parse(value, CultureInfo.InvariantCulture);
			if (string.IsNullOrEmpty(value2))
			{
				columnNumber = 1;
				return;
			}
			columnNumber = int.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x040001D3 RID: 467
		public const string DefaultFormatString = "{0}";

		// Token: 0x040001D4 RID: 468
		private TaskLoggingHelper msbuildLog;

		// Token: 0x040001D5 RID: 469
		private EventWaitHandle cancelBuildEvent;

		// Token: 0x040001D6 RID: 470
		private static Regex parseFragmentIdentifier = new Regex("^\\s*(\\d+)(?:\\s*,\\s*(\\d+))?\\s*$");
	}
}
