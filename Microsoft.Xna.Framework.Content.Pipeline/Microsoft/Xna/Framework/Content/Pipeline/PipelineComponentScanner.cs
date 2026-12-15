using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000097 RID: 151
	public sealed class PipelineComponentScanner
	{
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0001333C File Offset: 0x0001273C
		public IEnumerable<string> ImporterNames
		{
			get
			{
				return this.importerAttributes.Keys;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00013354 File Offset: 0x00012754
		public IDictionary<string, ContentImporterAttribute> ImporterAttributes
		{
			get
			{
				return this.importerAttributes;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00013368 File Offset: 0x00012768
		public IDictionary<string, string> ImporterOutputTypes
		{
			get
			{
				return this.importerOutputTypes;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0001337C File Offset: 0x0001277C
		public IEnumerable<string> ProcessorNames
		{
			get
			{
				return this.processorAttributes.Keys;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00013394 File Offset: 0x00012794
		public IDictionary<string, ContentProcessorAttribute> ProcessorAttributes
		{
			get
			{
				return this.processorAttributes;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000303 RID: 771 RVA: 0x000133A8 File Offset: 0x000127A8
		public IDictionary<string, string> ProcessorInputTypes
		{
			get
			{
				return this.processorInputTypes;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000304 RID: 772 RVA: 0x000133BC File Offset: 0x000127BC
		public IDictionary<string, string> ProcessorOutputTypes
		{
			get
			{
				return this.processorOutputTypes;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000305 RID: 773 RVA: 0x000133D0 File Offset: 0x000127D0
		public IDictionary<string, ProcessorParameterCollection> ProcessorParameters
		{
			get
			{
				return this.processorParameters;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000133E4 File Offset: 0x000127E4
		public IList<string> Errors
		{
			get
			{
				return this.errors;
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000133F8 File Offset: 0x000127F8
		public bool Update(IEnumerable<string> pipelineAssemblies)
		{
			return this.Update(pipelineAssemblies, new string[0]);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00013414 File Offset: 0x00012814
		public bool Update(IEnumerable<string> pipelineAssemblies, IEnumerable<string> pipelineAssemblyDependencies)
		{
			if (pipelineAssemblies == null)
			{
				throw new ArgumentNullException("pipelineAssemblies");
			}
			if (pipelineAssemblyDependencies == null)
			{
				throw new ArgumentNullException("pipelineAssemblyDependencies");
			}
			List<string> list = new List<string>(pipelineAssemblies);
			List<string> list2 = new List<string>(pipelineAssemblyDependencies);
			list.RemoveAll(new Predicate<string>(string.IsNullOrEmpty));
			list2.RemoveAll(new Predicate<string>(string.IsNullOrEmpty));
			if (this.AlreadyUpToDate(list))
			{
				return false;
			}
			this.previousAssemblies = list;
			this.errors.Clear();
			List<string> list3 = list.ConvertAll<string>(new Converter<string, string>(PipelineComponentScanner.GetFullPath));
			this.StoreInitialTimestamps(list3);
			List<string> list4 = this.ScanForComponents(list, list2);
			list4.AddRange(list3);
			this.UpdateTimestamps(list4);
			return true;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000134C0 File Offset: 0x000128C0
		private bool AlreadyUpToDate(List<string> pipelineAssemblies)
		{
			if (this.previousAssemblies == null)
			{
				return false;
			}
			if (pipelineAssemblies.Count != this.previousAssemblies.Count)
			{
				return false;
			}
			for (int i = 0; i < pipelineAssemblies.Count; i++)
			{
				if (pipelineAssemblies[i] != this.previousAssemblies[i])
				{
					return false;
				}
			}
			foreach (KeyValuePair<string, DateTime> keyValuePair in this.assemblyTimestamps)
			{
				if (PathUtils.GetTimestamp(keyValuePair.Key) != keyValuePair.Value)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00013588 File Offset: 0x00012988
		private void StoreInitialTimestamps(List<string> pipelineAssemblies)
		{
			foreach (string text in new List<string>(this.assemblyTimestamps.Keys))
			{
				this.assemblyTimestamps[text] = PathUtils.GetTimestamp(text);
			}
			foreach (string text2 in pipelineAssemblies)
			{
				if (!this.assemblyTimestamps.ContainsKey(text2))
				{
					this.assemblyTimestamps.Add(text2, PathUtils.GetTimestamp(text2));
				}
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00013660 File Offset: 0x00012A60
		private void UpdateTimestamps(List<string> usedAssemblies)
		{
			foreach (string text in new List<string>(this.assemblyTimestamps.Keys))
			{
				if (!usedAssemblies.Contains(text))
				{
					this.assemblyTimestamps.Remove(text);
				}
			}
			foreach (string text2 in usedAssemblies)
			{
				if (!this.assemblyTimestamps.ContainsKey(text2))
				{
					this.assemblyTimestamps.Add(text2, PathUtils.GetTimestamp(text2));
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0001373C File Offset: 0x00012B3C
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		private static string GetFullPath(string assembly)
		{
			string result;
			try
			{
				result = Path.GetFullPath(assembly);
			}
			catch
			{
				result = assembly;
			}
			return result;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00013774 File Offset: 0x00012B74
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		private List<string> ScanForComponents(List<string> pipelineAssemblies, List<string> pipelineAssemblyDependencies)
		{
			List<string> list = new List<string>();
			List<string> result;
			using (WorkerAppDomain workerAppDomain = new WorkerAppDomain())
			{
				try
				{
					workerAppDomain.LoadAssemblies(pipelineAssemblies.ToArray(), pipelineAssemblyDependencies.ToArray());
				}
				catch (Exception ex)
				{
					this.errors.Add(ex.Message);
				}
				try
				{
					PipelineComponentScanner.RemoteProxy remoteProxy = workerAppDomain.Create<PipelineComponentScanner.RemoteProxy>();
					remoteProxy.GetAvailableImporters(out this.importerAttributes, out this.importerOutputTypes);
					remoteProxy.GetAvailableProcessors(out this.processorAttributes, out this.processorInputTypes, out this.processorOutputTypes, out this.processorParameters);
					foreach (string item in remoteProxy.Errors)
					{
						if (!this.errors.Contains(item))
						{
							this.errors.Add(item);
						}
					}
					list = remoteProxy.GetAssemblyLocations();
				}
				catch (Exception ex2)
				{
					this.errors.Add(ex2.Message);
				}
				result = list;
			}
			return result;
		}

		// Token: 0x040001E6 RID: 486
		private Dictionary<string, ContentImporterAttribute> importerAttributes = new Dictionary<string, ContentImporterAttribute>();

		// Token: 0x040001E7 RID: 487
		private Dictionary<string, string> importerOutputTypes = new Dictionary<string, string>();

		// Token: 0x040001E8 RID: 488
		private Dictionary<string, ContentProcessorAttribute> processorAttributes = new Dictionary<string, ContentProcessorAttribute>();

		// Token: 0x040001E9 RID: 489
		private Dictionary<string, string> processorInputTypes = new Dictionary<string, string>();

		// Token: 0x040001EA RID: 490
		private Dictionary<string, string> processorOutputTypes = new Dictionary<string, string>();

		// Token: 0x040001EB RID: 491
		private Dictionary<string, ProcessorParameterCollection> processorParameters = new Dictionary<string, ProcessorParameterCollection>();

		// Token: 0x040001EC RID: 492
		private List<string> errors = new List<string>();

		// Token: 0x040001ED RID: 493
		private List<string> previousAssemblies;

		// Token: 0x040001EE RID: 494
		private Dictionary<string, DateTime> assemblyTimestamps = new Dictionary<string, DateTime>();

		// Token: 0x02000098 RID: 152
		private class RemoteProxy : MarshalByRefObject
		{
			// Token: 0x0600030F RID: 783 RVA: 0x0001393C File Offset: 0x00012D3C
			public void GetAvailableImporters(out Dictionary<string, ContentImporterAttribute> attributes, out Dictionary<string, string> outputTypes)
			{
				ImporterManager importerManager = new ImporterManager(new Action<Exception>(this.RecordError));
				importerManager.GetAvailableImporters(out attributes, out outputTypes);
			}

			// Token: 0x06000310 RID: 784 RVA: 0x00013964 File Offset: 0x00012D64
			public void GetAvailableProcessors(out Dictionary<string, ContentProcessorAttribute> attributes, out Dictionary<string, string> inputTypes, out Dictionary<string, string> outputTypes, out Dictionary<string, ProcessorParameterCollection> parameters)
			{
				ProcessorManager processorManager = new ProcessorManager(new Action<Exception>(this.RecordError), true);
				processorManager.GetAvailableProcessors(out attributes, out inputTypes, out outputTypes, out parameters);
			}

			// Token: 0x06000311 RID: 785 RVA: 0x00013990 File Offset: 0x00012D90
			[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
			public List<string> GetAssemblyLocations()
			{
				AssemblyScanner collection = new AssemblyScanner(false);
				List<Assembly> list = new List<Assembly>(collection);
				return list.ConvertAll<string>(new Converter<Assembly, string>(PipelineComponentScanner.RemoteProxy.GetAssemblyLocation));
			}

			// Token: 0x06000312 RID: 786 RVA: 0x000139C0 File Offset: 0x00012DC0
			private static string GetAssemblyLocation(Assembly assembly)
			{
				return assembly.Location;
			}

			// Token: 0x17000173 RID: 371
			// (get) Token: 0x06000313 RID: 787 RVA: 0x000139D4 File Offset: 0x00012DD4
			public List<string> Errors
			{
				get
				{
					return this.errors;
				}
			}

			// Token: 0x06000314 RID: 788 RVA: 0x000139E8 File Offset: 0x00012DE8
			private void RecordError(Exception exception)
			{
				this.errors.Add(exception.Message);
			}

			// Token: 0x040001EF RID: 495
			private List<string> errors = new List<string>();
		}
	}
}
