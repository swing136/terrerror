using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001B0 RID: 432
	internal static class PathUtils
	{
		// Token: 0x06000950 RID: 2384 RVA: 0x0002D86C File Offset: 0x0002CC6C
		public static string GetFullPath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentNullException("path");
			}
			string fullPath;
			try
			{
				fullPath = Path.GetFullPath(path);
			}
			catch (ArgumentException innerException)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					path
				}), innerException);
			}
			catch (NotSupportedException innerException2)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					path
				}), innerException2);
			}
			catch (PathTooLongException innerException3)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.PathTooLong, new object[]
				{
					path
				}), innerException3);
			}
			return fullPath;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0002D958 File Offset: 0x0002CD58
		public static void ThrowIfPathNotAbsolute(string path)
		{
			string fullPath = PathUtils.GetFullPath(path);
			string value = path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
			if (!fullPath.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.FilenameNotAbsolute, new object[]
				{
					path
				}));
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0002D9A8 File Offset: 0x0002CDA8
		public static Uri GetAbsoluteUri(string path)
		{
			string fullPath = PathUtils.GetFullPath(path);
			Uri uri;
			if (!Uri.TryCreate(fullPath, UriKind.Absolute, out uri))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					fullPath
				}));
			}
			if (!uri.IsFile)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					fullPath
				}));
			}
			return uri;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002DA14 File Offset: 0x0002CE14
		public static string GetAbsolutePath(Uri baseUri, string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				throw new ArgumentNullException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					filename
				}));
			}
			Uri uri;
			if (baseUri != null)
			{
				if (!Uri.TryCreate(baseUri, filename, out uri))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
					{
						filename
					}));
				}
			}
			else if (!Uri.TryCreate(filename, UriKind.Absolute, out uri))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					filename
				}));
			}
			if (!uri.IsAbsoluteUri)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.FilenameNotAbsolute, new object[]
				{
					uri
				}));
			}
			if (!uri.IsFile)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					uri
				}));
			}
			return uri.LocalPath;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0002DB0C File Offset: 0x0002CF0C
		public static string GetRelativePath(Uri baseUri, string filename)
		{
			Uri uri;
			if (!Uri.TryCreate(filename, UriKind.Absolute, out uri))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					uri
				}));
			}
			if (!uri.IsFile)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidFilename, new object[]
				{
					uri
				}));
			}
			if (baseUri != null)
			{
				uri = baseUri.MakeRelativeUri(uri);
			}
			string text = Uri.UnescapeDataString(uri.ToString());
			string[] array = new string[]
			{
				"file:///",
				"file:"
			};
			foreach (string text2 in array)
			{
				if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(text2.Length);
					break;
				}
			}
			return text.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002DBF0 File Offset: 0x0002CFF0
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		public static DateTime GetTimestamp(string filename)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(filename);
				if (fileInfo.Exists)
				{
					return fileInfo.LastWriteTime;
				}
			}
			catch
			{
			}
			return DateTime.MinValue;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0002DC40 File Offset: 0x0002D040
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		public static void SafeDeleteFile(string filename)
		{
			try
			{
				File.Delete(filename);
			}
			catch
			{
			}
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0002DC74 File Offset: 0x0002D074
		[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
		public static void SafeDeleteFileAndDirectories(string filename, params string[] rootDirectories)
		{
			try
			{
				File.Delete(filename);
				for (;;)
				{
					filename = Path.GetDirectoryName(filename);
					if (string.IsNullOrEmpty(filename))
					{
						break;
					}
					foreach (string text in rootDirectories)
					{
						if (text.StartsWith(filename, StringComparison.OrdinalIgnoreCase))
						{
							goto Block_3;
						}
					}
					if (Directory.GetFileSystemEntries(filename).Length != 0)
					{
						break;
					}
					Directory.Delete(filename);
				}
				Block_3:;
			}
			catch
			{
			}
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0002DCF0 File Offset: 0x0002D0F0
		public static void CreateDirectory(string directory)
		{
			try
			{
				Directory.CreateDirectory(directory);
			}
			catch (Exception innerException)
			{
				throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.CantCreateDirectory, new object[]
				{
					directory
				}), innerException);
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0002DD48 File Offset: 0x0002D148
		public static string GetFullDirectoryName(string path)
		{
			string fullPath;
			try
			{
				fullPath = PathUtils.GetFullPath(path + Path.DirectorySeparatorChar);
			}
			catch (ArgumentException ex)
			{
				throw new PipelineException(ex.Message);
			}
			return fullPath;
		}
	}
}
