using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting.Lifetime;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001BA RID: 442
	internal class WorkerAppDomain : IDisposable
	{
		// Token: 0x06000982 RID: 2434 RVA: 0x0002E418 File Offset: 0x0002D818
		public WorkerAppDomain()
		{
			Assembly assembly = typeof(WorkerAppDomain.RemoteProxy).Assembly;
			AppDomainSetup appDomainSetup = new AppDomainSetup();
			appDomainSetup.ApplicationBase = Path.GetDirectoryName(assembly.Location);
			this.appDomain = AppDomain.CreateDomain(assembly.GetName().Name, null, appDomainSetup);
			try
			{
				this.remoteProxy = this.Create<WorkerAppDomain.RemoteProxy>();
			}
			catch
			{
				this.Dispose();
				throw;
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0002E4A0 File Offset: 0x0002D8A0
		public void Dispose()
		{
			if (this.remoteProxy != null)
			{
				this.remoteProxy.Unregister();
				this.remoteProxy = null;
			}
			if (this.appDomain != null)
			{
				AppDomain.Unload(this.appDomain);
				this.appDomain = null;
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0002E4E4 File Offset: 0x0002D8E4
		public T Create<T>()
		{
			return (T)((object)this.appDomain.CreateInstanceAndUnwrap(typeof(T).Assembly.FullName, typeof(T).FullName));
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0002E524 File Offset: 0x0002D924
		public void LoadAssemblies(string[] searchAssemblies, string[] dependencies)
		{
			this.remoteProxy.LoadAssemblies(searchAssemblies, dependencies);
		}

		// Token: 0x040003E6 RID: 998
		private AppDomain appDomain;

		// Token: 0x040003E7 RID: 999
		private WorkerAppDomain.RemoteProxy remoteProxy;

		// Token: 0x040003E8 RID: 1000
		public static bool InsideWorkerDomain;

		// Token: 0x020001BB RID: 443
		private class RemoteProxy : MarshalByRefObject
		{
			// Token: 0x06000986 RID: 2438 RVA: 0x0002E540 File Offset: 0x0002D940
			public RemoteProxy()
			{
				WorkerAppDomain.InsideWorkerDomain = true;
			}

			// Token: 0x06000987 RID: 2439 RVA: 0x0002E55C File Offset: 0x0002D95C
			public override object InitializeLifetimeService()
			{
				if (this.lease != null)
				{
					return this.lease;
				}
				this.lease = (ILease)base.InitializeLifetimeService();
				this.clientSponsor = new ClientSponsor();
				this.lease.Register(this.clientSponsor);
				return this.lease;
			}

			// Token: 0x06000988 RID: 2440 RVA: 0x0002E5AC File Offset: 0x0002D9AC
			public void Unregister()
			{
				if (this.lease != null)
				{
					this.lease.Unregister(this.clientSponsor);
					this.lease = null;
				}
			}

			// Token: 0x06000989 RID: 2441 RVA: 0x0002E5DC File Offset: 0x0002D9DC
			[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
			public void LoadAssemblies(string[] searchAssemblies, string[] dependencies)
			{
				WorkerAppDomain.RemoteProxy.LoadAssemblies(dependencies, false);
				WorkerAppDomain.RemoteProxy.LoadAssemblies(searchAssemblies, true);
				try
				{
					AssemblyScanner.GetSearchAssemblyTypes();
				}
				catch (TypeLoadException ex)
				{
					throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.CantLoadPipelineAssembly, new object[]
					{
						ex.TypeName
					}));
				}
				this.VerifyVersionOfReferenceAssemblies();
			}

			// Token: 0x0600098A RID: 2442 RVA: 0x0002E64C File Offset: 0x0002DA4C
			private void VerifyVersionOfReferenceAssemblies()
			{
				Version version = base.GetType().Assembly.GetName().Version;
				foreach (Assembly assembly in new AssemblyScanner(false))
				{
					string name = assembly.GetName().Name;
					foreach (AssemblyName assemblyName in assembly.GetReferencedAssemblies())
					{
						string name2 = assemblyName.Name;
						if (this.StringMatchesXnaAssembly(name2))
						{
							Version version2 = assemblyName.Version;
							if (version2 != version)
							{
								throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.AssemblyReferenceWrongVersion, new object[]
								{
									name,
									name2,
									version2.ToString(),
									version.ToString()
								}));
							}
						}
					}
				}
			}

			// Token: 0x0600098B RID: 2443 RVA: 0x0002E748 File Offset: 0x0002DB48
			private bool StringMatchesXnaAssembly(string assemblyName)
			{
				switch (assemblyName)
				{
				case "Microsoft.Xna.Framework":
				case "Microsoft.Xna.Framework.Game":
				case "Microsoft.Xna.Framework.GamerServices":
				case "Microsoft.Xna.Framework.Graphics":
				case "Microsoft.Xna.Framework.Xact":
				case "Microsoft.Xna.Framework.Net":
				case "Microsoft.Xna.Framework.Storage":
				case "Microsoft.Xna.Framework.Input.Touch":
				case "Microsoft.Xna.Framework.Video":
				case "Microsoft.Xna.Framework.Avatar":
				case "Microsoft.Xna.Content.Pipeline":
					return true;
				}
				return false;
			}

			// Token: 0x0600098C RID: 2444 RVA: 0x0002E848 File Offset: 0x0002DC48
			private static void LoadAssemblies(string[] assemblies, bool includeInSearch)
			{
				if (assemblies != null)
				{
					foreach (string text in assemblies)
					{
						try
						{
							AssemblyScanner.LoadAssembly(text, includeInSearch);
						}
						catch (PipelineException)
						{
							throw;
						}
						catch (Exception)
						{
							throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.CantLoadPipelineAssembly, new object[]
							{
								text
							}));
						}
					}
				}
			}

			// Token: 0x040003E9 RID: 1001
			private ISponsor clientSponsor;

			// Token: 0x040003EA RID: 1002
			private ILease lease;
		}
	}
}
