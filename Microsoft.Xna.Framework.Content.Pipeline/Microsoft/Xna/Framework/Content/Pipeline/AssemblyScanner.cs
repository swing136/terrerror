using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001AB RID: 427
	internal class AssemblyScanner : IEnumerable<Assembly>, IEnumerable
	{
		// Token: 0x0600092C RID: 2348 RVA: 0x0002CFE8 File Offset: 0x0002C3E8
		public AssemblyScanner(bool includeAllAssemblies)
		{
			this.includeAllAssemblies = includeAllAssemblies;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0002D004 File Offset: 0x0002C404
		public static void LoadAssembly(string assembly, bool includeInSearch)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			Assembly item;
			if (File.Exists(assembly))
			{
				if (Path.IsPathRooted(assembly) && new Uri(assembly).IsUnc)
				{
					throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.CantLoadPipelineAssemblyOffShare, new object[]
					{
						assembly
					}));
				}
				item = Assembly.LoadFrom(assembly);
			}
			else
			{
				item = Assembly.Load(assembly);
			}
			if (includeInSearch && !AssemblyScanner.loadedAssemblies.Contains(item))
			{
				AssemblyScanner.loadedAssemblies.Add(item);
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0002D088 File Offset: 0x0002C488
		public static IEnumerable<Type> GetSearchAssemblyTypes()
		{
			List<Type> list = new List<Type>();
			foreach (Assembly assembly in AssemblyScanner.loadedAssemblies)
			{
				try
				{
					list.AddRange(assembly.GetTypes());
				}
				catch (ReflectionTypeLoadException ex)
				{
					bool flag = false;
					foreach (Type type in ex.Types)
					{
						if (type != null)
						{
							flag = true;
							list.Add(type);
						}
					}
					if (!flag)
					{
						throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.CantLoadPipelineAssembly, new object[]
						{
							assembly.FullName
						}));
					}
				}
			}
			return list;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0002D178 File Offset: 0x0002C578
		public IEnumerator<Assembly> GetEnumerator()
		{
			Stack<Assembly> pending = new Stack<Assembly>();
			Dictionary<Assembly, bool> seen = new Dictionary<Assembly, bool>();
			IEnumerable<Assembly> searchRoots;
			if (this.includeAllAssemblies)
			{
				searchRoots = AppDomain.CurrentDomain.GetAssemblies();
			}
			else
			{
				searchRoots = AssemblyScanner.loadedAssemblies;
			}
			using (IEnumerator<Assembly> enumerator = searchRoots.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Assembly assembly2 = enumerator.Current;
					if (!this.IsSystemAssembly(assembly2.GetName().Name))
					{
						pending.Push(assembly2);
						seen[assembly2] = true;
					}
				}
				goto IL_15B;
			}
			IL_C4:
			Assembly assembly = pending.Pop();
			yield return assembly;
			foreach (AssemblyName assemblyName in assembly.GetReferencedAssemblies())
			{
				if (!this.IsSystemAssembly(assemblyName.Name))
				{
					try
					{
						Assembly assembly3 = Assembly.Load(assemblyName);
						if (!seen.ContainsKey(assembly3))
						{
							pending.Push(assembly3);
							seen[assembly3] = true;
						}
					}
					catch
					{
					}
				}
			}
			IL_15B:
			if (pending.Count <= 0)
			{
				yield break;
			}
			goto IL_C4;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0002D194 File Offset: 0x0002C594
		private bool IsSystemAssembly(string name)
		{
			return !this.includeAllAssemblies && (name == "mscorlib" || name == "System" || name.StartsWith("System.") || name.StartsWith("Microsoft.Build.") || name == "Microsoft.VisualC" || (name.StartsWith("Microsoft.Xna.Framework") && !name.StartsWith("Microsoft.Xna.Framework.Content.Pipeline")));
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0002D20C File Offset: 0x0002C60C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040003D9 RID: 985
		private bool includeAllAssemblies;

		// Token: 0x040003DA RID: 986
		private static List<Assembly> loadedAssemblies = new List<Assembly>(new Assembly[]
		{
			typeof(AssemblyScanner).Assembly
		});
	}
}
