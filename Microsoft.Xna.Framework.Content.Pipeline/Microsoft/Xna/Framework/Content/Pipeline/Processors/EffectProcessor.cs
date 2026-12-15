using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Interop;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x020000F5 RID: 245
	[LocalizedContentProcessor("EffectProcessorDisplayName")]
	public class EffectProcessor : ContentProcessor<EffectContent, CompiledEffectContent>
	{
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0001D7A8 File Offset: 0x0001CBA8
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0001D7BC File Offset: 0x0001CBBC
		[LocalizedDisplayName("EffectProcessorParameterDebugMode")]
		[DefaultValue(EffectProcessorDebugMode.Auto)]
		[LocalizedDescription("EffectProcessorParameterDebugModeDescription")]
		public virtual EffectProcessorDebugMode DebugMode
		{
			get
			{
				return this.debugMode;
			}
			set
			{
				this.debugMode = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0001D7D0 File Offset: 0x0001CBD0
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x0001D7E4 File Offset: 0x0001CBE4
		[LocalizedDescription("EffectProcessorParameterDefinePropertyDescription")]
		[DefaultValue(null)]
		[LocalizedDisplayName("EffectProcessorParameterDefineProperty")]
		public virtual string Defines
		{
			get
			{
				return this.defines;
			}
			set
			{
				this.defines = value;
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001D7F8 File Offset: 0x0001CBF8
		public override CompiledEffectContent Process(EffectContent input, ContentProcessorContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			CompilerIncludeHandler includeHandler = new EffectProcessor.IncludeHandler(context, input.Identity, this.DebugMode);
			List<CompilerMacro> list = EffectProcessor.ParseDefineList(this.Defines);
			if (context.TargetPlatform == TargetPlatform.Xbox360)
			{
				list.Add(new CompilerMacro
				{
					Name = "XBOX"
				});
				list.Add(new CompilerMacro
				{
					Name = "XBOX360"
				});
			}
			else if (context.TargetPlatform == TargetPlatform.Windows)
			{
				list.Add(new CompilerMacro
				{
					Name = "WINDOWS"
				});
			}
			else if (context.TargetPlatform == TargetPlatform.WindowsPhone)
			{
				list.Add(new CompilerMacro
				{
					Name = "WINDOWS_PHONE"
				});
			}
			CompilerMacro[] preprocessorDefines = list.ToArray();
			CompilerOptions compilerOptions = CompilerOptions.None;
			string effectCode = input.EffectCode;
			bool flag = EffectProcessor.EnableEffectDebugging(context, this.DebugMode);
			if (flag)
			{
				compilerOptions = (CompilerOptions.SkipOptimization | CompilerOptions.Debug);
				if (input.Identity != null && !string.IsNullOrEmpty(input.Identity.SourceFilename))
				{
					effectCode = EffectProcessor.AddSourceFileDirective(effectCode, input.Identity.SourceFilename);
				}
			}
			byte[] compiledCode = null;
			byte[] effectCode2 = null;
			string text = string.Empty;
			bool flag2 = EffectProcessor.CompileEffect(effectCode, preprocessorDefines, includeHandler, compilerOptions, context.TargetPlatform, out compiledCode, out text);
			if (!flag2 && flag)
			{
				compilerOptions = CompilerOptions.Debug;
				flag2 = EffectProcessor.CompileEffect(effectCode, preprocessorDefines, includeHandler, compilerOptions, context.TargetPlatform, out compiledCode, out text);
			}
			if (flag2)
			{
				string text2;
				flag2 = EffectProcessor.PostProcessEffect(compiledCode, context, out effectCode2, out text2, input.Identity);
				if (!string.IsNullOrEmpty(text2))
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += "\n";
					}
					text += text2;
				}
			}
			EffectProcessor.DoSomethingAwesomeWithErrorsAndWarnings(flag2, text, input, context);
			return new CompiledEffectContent(effectCode2)
			{
				Identity = input.Identity
			};
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001D9C4 File Offset: 0x0001CDC4
		private static bool CompileEffect(string effectCode, CompilerMacro[] preprocessorDefines, CompilerIncludeHandler includeHandler, CompilerOptions compilerOptions, TargetPlatform targetPlatform, out byte[] compiledCode, out string errorsAndWarnings)
		{
			switch (targetPlatform)
			{
			case TargetPlatform.Windows:
				return CompilerHelper.CompileEffectFromSourceForWindows(effectCode, preprocessorDefines, includeHandler, compilerOptions, out compiledCode, out errorsAndWarnings);
			case TargetPlatform.Xbox360:
				return CompilerHelper.CompileEffectFromSourceForXBox(effectCode, preprocessorDefines, includeHandler, compilerOptions, out compiledCode, out errorsAndWarnings);
			case TargetPlatform.WindowsPhone:
				throw new InvalidContentException(Resources.MobileNoEffects);
			default:
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.InvalidTargetPlatform, new object[]
				{
					targetPlatform,
					TargetPlatform.Windows.ToString() + ", " + TargetPlatform.Xbox360
				});
				throw new ArgumentOutOfRangeException("context", targetPlatform, message);
			}
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001DA64 File Offset: 0x0001CE64
		private static bool PostProcessEffect(byte[] compiledCode, ContentProcessorContext context, out byte[] postProcessedCode, out string postProcessedErrorsAndWarnings, ContentIdentity identity)
		{
			EffectPostProcessor effectPostProcessor;
			switch (context.TargetPlatform)
			{
			case TargetPlatform.Windows:
				effectPostProcessor = new EffectPostProcessor(compiledCode, false);
				break;
			case TargetPlatform.Xbox360:
				effectPostProcessor = new EffectPostProcessor(compiledCode, true);
				break;
			case TargetPlatform.WindowsPhone:
				throw new InvalidContentException(Resources.MobileNoEffects, identity);
			default:
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.InvalidTargetPlatform, new object[]
				{
					context.TargetPlatform,
					TargetPlatform.Windows.ToString() + ", " + TargetPlatform.Xbox360
				});
				throw new ArgumentOutOfRangeException("context", context.TargetPlatform, message);
			}
			}
			if (!effectPostProcessor.GetPostProcessedCode(out postProcessedCode, out postProcessedErrorsAndWarnings))
			{
				return false;
			}
			ProfileCapabilities instance = ProfileCapabilities.GetInstance(context.TargetProfile);
			if (effectPostProcessor.VertexShaderVersion > instance.VertexShaderVersion)
			{
				instance.ThrowNotSupportedException(Resources.ProfileVertexShaderModel, EffectProcessor.FormatShaderModel(effectPostProcessor.VertexShaderVersion));
			}
			if (effectPostProcessor.PixelShaderVersion > instance.PixelShaderVersion)
			{
				instance.ThrowNotSupportedException(Resources.ProfilePixelShaderModel, EffectProcessor.FormatShaderModel(effectPostProcessor.PixelShaderVersion));
			}
			if (effectPostProcessor.SeparateAlphaBlend && !instance.SeparateAlphaBlend)
			{
				instance.ThrowNotSupportedException(Resources.ProfileNoSeparateAlphaBlend);
			}
			return true;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001DB88 File Offset: 0x0001CF88
		private static string FormatShaderModel(uint shaderModel)
		{
			if (shaderModel == 513U)
			{
				return "2.x";
			}
			return string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[]
			{
				shaderModel >> 8,
				shaderModel & 255U
			});
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001DBD4 File Offset: 0x0001CFD4
		private static bool EnableEffectDebugging(ContentProcessorContext context, EffectProcessorDebugMode debugOptions)
		{
			switch (debugOptions)
			{
			case EffectProcessorDebugMode.Debug:
				return true;
			case EffectProcessorDebugMode.Optimize:
				return false;
			default:
				return context.BuildConfiguration == "Debug" && context.TargetPlatform == TargetPlatform.Windows;
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001DC18 File Offset: 0x0001D018
		private static string AddSourceFileDirective(string effectCode, string sourceFilename)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("#line 1 \"");
			stringBuilder.Append(sourceFilename);
			stringBuilder.Append('"');
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append(effectCode);
			return stringBuilder.ToString();
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001DC64 File Offset: 0x0001D064
		private static List<CompilerMacro> ParseDefineList(string defineString)
		{
			if (string.IsNullOrEmpty(defineString))
			{
				return new List<CompilerMacro>();
			}
			string[] array = defineString.Split(new char[]
			{
				';'
			});
			List<CompilerMacro> list = new List<CompilerMacro>();
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				string text2 = null;
				if (text.Contains("="))
				{
					string[] array2 = text.Split(new char[]
					{
						'='
					});
					text = array2[0].Trim();
					text2 = array2[1].Trim();
				}
				if (!string.IsNullOrEmpty(text))
				{
					CompilerMacro item = default(CompilerMacro);
					item.Name = text;
					if (!string.IsNullOrEmpty(text2))
					{
						item.Definition = text2;
					}
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001DD28 File Offset: 0x0001D128
		private static ContentIdentity CreateContentIdentityFromErrorString(ref string errorString, ContentIdentity oldContentId)
		{
			Regex regex = new Regex("(.*)\\(([\\d,]*)\\)\\s*: ?(.*)");
			MatchCollection matchCollection = regex.Matches(errorString);
			if (matchCollection.Count == 0 || !matchCollection[0].Success || matchCollection[0].Groups.Count != 4)
			{
				return oldContentId;
			}
			ContentIdentity contentIdentity = new ContentIdentity();
			if (oldContentId != null)
			{
				contentIdentity.SourceTool = oldContentId.SourceTool;
			}
			string value = matchCollection[0].Groups[1].Value;
			if (oldContentId != null && string.IsNullOrEmpty(value))
			{
				contentIdentity.SourceFilename = oldContentId.SourceFilename;
			}
			else
			{
				contentIdentity.SourceFilename = value;
			}
			string value2 = matchCollection[0].Groups[2].Value;
			if (!string.IsNullOrEmpty(value2))
			{
				contentIdentity.FragmentIdentifier = value2;
			}
			errorString = matchCollection[0].Groups[3].Value;
			return contentIdentity;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001DE08 File Offset: 0x0001D208
		private static void DoSomethingAwesomeWithErrorsAndWarnings(bool success, string errorsAndWarnings, EffectContent input, ContentProcessorContext context)
		{
			if (success && string.IsNullOrEmpty(errorsAndWarnings))
			{
				return;
			}
			EffectProcessor.RemoveUnwantedErrorText(ref errorsAndWarnings, Path.Combine(Directory.GetCurrentDirectory(), "memory"));
			EffectProcessor.RemoveUnwantedErrorText(ref errorsAndWarnings, "; use /Gec in fxc to automatically upgrade to ps_2_0\nerror X3539: Alternately, fxc's /LD option allows use of the old compiler DLL\n");
			errorsAndWarnings = errorsAndWarnings.Replace("\r", string.Empty).Replace("\n", Environment.NewLine);
			if (success)
			{
				string[] array = errorsAndWarnings.Split(new string[]
				{
					"\n",
					"\r",
					Environment.NewLine
				}, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					ContentIdentity identity = input.Identity;
					string text = array[i];
					ContentIdentity contentIdentity = EffectProcessor.CreateContentIdentityFromErrorString(ref text, identity);
					string message = string.Format(CultureInfo.CurrentCulture, Resources.EffectProcessorWarningCompilingEffect, new object[]
					{
						(identity == null) ? string.Empty : identity.SourceFilename,
						text
					});
					context.Logger.LogWarning("EffectProcessor_WarningsOrErrorsWhenCompilingEffect", contentIdentity, message, new object[0]);
				}
				return;
			}
			string text2 = errorsAndWarnings;
			ContentIdentity contentIdentity2 = EffectProcessor.CreateContentIdentityFromErrorString(ref text2, input.Identity);
			errorsAndWarnings = errorsAndWarnings.Trim();
			ContentIdentity identity2 = input.Identity;
			string message2 = string.Format(CultureInfo.CurrentCulture, Resources.EffectProcessorErrorCompilingEffect, new object[]
			{
				(identity2 == null) ? string.Empty : identity2.SourceFilename,
				Environment.NewLine,
				errorsAndWarnings
			});
			throw new InvalidContentException(message2, contentIdentity2)
			{
				HelpLink = "EffectProcessor_WarningsOrErrorsWhenCompilingEffect"
			};
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001DF80 File Offset: 0x0001D380
		private static void RemoveUnwantedErrorText(ref string errorsAndWarnings, string bogusness)
		{
			int startIndex;
			while ((startIndex = errorsAndWarnings.IndexOf(bogusness, StringComparison.OrdinalIgnoreCase)) >= 0)
			{
				errorsAndWarnings = errorsAndWarnings.Remove(startIndex, bogusness.Length);
			}
		}

		// Token: 0x040002DA RID: 730
		private EffectProcessorDebugMode debugMode;

		// Token: 0x040002DB RID: 731
		private string defines;

		// Token: 0x020000F6 RID: 246
		private class IncludeHandler : CompilerIncludeHandler
		{
			// Token: 0x060005BF RID: 1471 RVA: 0x0001DFC4 File Offset: 0x0001D3C4
			public IncludeHandler(ContentProcessorContext context, ContentIdentity contentIdentity, EffectProcessorDebugMode debugMode)
			{
				this.context = context;
				this.contentIdentity = contentIdentity;
				this.debugMode = debugMode;
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x0001DFEC File Offset: 0x0001D3EC
			public override Stream Open(string filename)
			{
				if (string.IsNullOrEmpty(filename))
				{
					throw new ArgumentNullException("filename");
				}
				filename = filename.Trim();
				string text = Path.Combine(new FileInfo(this.contentIdentity.SourceFilename).DirectoryName, filename);
				text = Path.GetFullPath(text);
				this.context.AddDependency(text);
				string text2 = File.ReadAllText(text);
				if (EffectProcessor.EnableEffectDebugging(this.context, this.debugMode))
				{
					text2 = EffectProcessor.AddSourceFileDirective(text2, text);
				}
				MemoryStream memoryStream = new MemoryStream();
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				streamWriter.Write(text2);
				streamWriter.Flush();
				memoryStream.Position = 0L;
				return memoryStream;
			}

			// Token: 0x040002DC RID: 732
			private ContentProcessorContext context;

			// Token: 0x040002DD RID: 733
			private ContentIdentity contentIdentity;

			// Token: 0x040002DE RID: 734
			private EffectProcessorDebugMode debugMode;
		}
	}
}
