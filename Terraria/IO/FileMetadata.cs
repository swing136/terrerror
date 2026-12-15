using System;
using System.IO;

namespace Terraria.IO
{
	// Token: 0x0200011E RID: 286
	public class FileMetadata
	{
		// Token: 0x0600195C RID: 6492 RVA: 0x00003B7A File Offset: 0x00001D7A
		private FileMetadata()
		{
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x00500443 File Offset: 0x004FE643
		public void Write(BinaryWriter writer)
		{
			writer.Write(27981915666277746UL | (ulong)this.Type << 56);
			writer.Write(this.Revision);
			writer.Write((ulong)((long)((this.IsFavorite.ToInt() & 1) | 0)));
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x00500481 File Offset: 0x004FE681
		public void IncrementAndWrite(BinaryWriter writer)
		{
			this.Revision += 1U;
			this.Write(writer);
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x00500498 File Offset: 0x004FE698
		public static FileMetadata FromCurrentSettings(FileType type)
		{
			return new FileMetadata
			{
				Type = type,
				Revision = 0U,
				IsFavorite = false
			};
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x005004B4 File Offset: 0x004FE6B4
		public static FileMetadata Read(BinaryReader reader, FileType expectedType)
		{
			FileMetadata fileMetadata = new FileMetadata();
			fileMetadata.Read(reader);
			if (fileMetadata.Type != expectedType)
			{
				throw new FormatException(string.Concat(new string[]
				{
					"Expected type \"",
					Enum.GetName(typeof(FileType), expectedType),
					"\" but found \"",
					Enum.GetName(typeof(FileType), fileMetadata.Type),
					"\"."
				}));
			}
			return fileMetadata;
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x00500538 File Offset: 0x004FE738
		private void Read(BinaryReader reader)
		{
			ulong num = reader.ReadUInt64();
			if ((num & 72057594037927935UL) != 27981915666277746UL)
			{
				throw new FormatException("Expected Re-Logic file format.");
			}
			byte b = (byte)(num >> 56 & 255UL);
			FileType fileType = FileType.None;
			FileType[] array = (FileType[])Enum.GetValues(typeof(FileType));
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == (FileType)b)
				{
					fileType = array[i];
					break;
				}
			}
			if (fileType == FileType.None)
			{
				throw new FormatException("Found invalid file type.");
			}
			this.Type = fileType;
			this.Revision = reader.ReadUInt32();
			ulong num2 = reader.ReadUInt64();
			this.IsFavorite = ((num2 & 1UL) == 1UL);
		}

		// Token: 0x04001557 RID: 5463
		public const ulong MAGIC_NUMBER = 27981915666277746UL;

		// Token: 0x04001558 RID: 5464
		public const int SIZE = 20;

		// Token: 0x04001559 RID: 5465
		public FileType Type;

		// Token: 0x0400155A RID: 5466
		public uint Revision;

		// Token: 0x0400155B RID: 5467
		public bool IsFavorite;
	}
}
