using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

namespace Microsoft.Xna.Framework.Content.Pipeline.Tasks
{
	// Token: 0x0200008D RID: 141
	public class GetLastOutputs : Task
	{
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00012770 File Offset: 0x00011B70
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00012784 File Offset: 0x00011B84
		public string ContentProjectGUID
		{
			get
			{
				return this.contentProjectGUID;
			}
			set
			{
				this.contentProjectGUID = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00012798 File Offset: 0x00011B98
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x000127AC File Offset: 0x00011BAC
		[Required]
		public string IntermediateDirectory
		{
			get
			{
				return this.intermediateDirectory;
			}
			set
			{
				this.intermediateDirectory = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x000127C0 File Offset: 0x00011BC0
		[Output]
		public ITaskItem[] OutputContentFiles
		{
			get
			{
				return this.outputContentFiles;
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000127D4 File Offset: 0x00011BD4
		private string ValidateArgumentsAndGetCacheFilename()
		{
			if (string.IsNullOrEmpty(this.IntermediateDirectory))
			{
				base.Log.LogError(Resources.IntermediateDirectoryNullOrEmpty, new object[0]);
			}
			string result = null;
			try
			{
				result = Path.Combine(this.IntermediateDirectory, "ContentPipeline-" + this.contentProjectGUID + ".xml");
			}
			catch (ArgumentException)
			{
				base.Log.LogError(Resources.IntermediateDirectoryInvalid, new object[]
				{
					this.IntermediateDirectory
				});
			}
			return result;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0001286C File Offset: 0x00011C6C
		public override bool Execute()
		{
			string text = this.ValidateArgumentsAndGetCacheFilename();
			if (base.Log.HasLoggedErrors)
			{
				return false;
			}
			List<ITaskItem> list = new List<ITaskItem>();
			if (File.Exists(text))
			{
				try
				{
					XPathDocument xpathDocument = new XPathDocument(text);
					XPathNavigator xpathNavigator = xpathDocument.CreateNavigator();
					if (GetLastOutputs.BuildWasSuccessful(xpathNavigator))
					{
						XPathNodeIterator xpathNodeIterator = xpathNavigator.Select("/XnaContent/Asset/Item[not(contains(Options,'IntermediateFile'))]/Output");
						XPathNodeIterator xpathNodeIterator2 = xpathNavigator.Select("/XnaContent/Asset/Item[not(contains(Options,'IntermediateFile'))]/Extra");
						while (xpathNodeIterator.MoveNext())
						{
							XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
							list.Add(new TaskItem(xpathNavigator2.Value));
						}
						while (xpathNodeIterator2.MoveNext())
						{
							XPathNavigator xpathNavigator3 = xpathNodeIterator2.Current;
							list.Add(new TaskItem(xpathNavigator3.Value));
						}
					}
				}
				catch (XmlException)
				{
				}
			}
			this.outputContentFiles = list.ToArray();
			return !base.Log.HasLoggedErrors;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00012950 File Offset: 0x00011D50
		private static bool BuildWasSuccessful(XPathNavigator navigator)
		{
			bool result = false;
			XPathNodeIterator xpathNodeIterator = navigator.Select("XnaContent/Asset/BuildSuccessful");
			xpathNodeIterator.MoveNext();
			try
			{
				result = xpathNodeIterator.Current.ValueAsBoolean;
			}
			catch (FormatException)
			{
			}
			catch (InvalidCastException)
			{
			}
			return result;
		}

		// Token: 0x040001CA RID: 458
		private string contentProjectGUID;

		// Token: 0x040001CB RID: 459
		private string intermediateDirectory;

		// Token: 0x040001CC RID: 460
		private ITaskItem[] outputContentFiles;
	}
}
