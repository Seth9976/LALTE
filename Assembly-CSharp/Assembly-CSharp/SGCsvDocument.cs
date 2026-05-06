using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

// Token: 0x02000073 RID: 115
[Serializable]
public class SGCsvDocument
{
	// Token: 0x060004FD RID: 1277 RVA: 0x0001FC52 File Offset: 0x0001DE52
	public static bool CreateFromFile(string sCsvPath, out SGCsvDocument hDocument)
	{
		hDocument = new SGCsvDocument();
		if (!hDocument.LoadFromFile(sCsvPath))
		{
			hDocument = null;
		}
		return hDocument != null;
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x0001FC70 File Offset: 0x0001DE70
	public bool LoadFromFile(string sCsvPath)
	{
		this.m_hLines.Clear();
		try
		{
			using (MemoryStream memoryStream = new MemoryStream(SGCsvDocument.MakeCleanLineEndingFile(sCsvPath)))
			{
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					while (!streamReader.EndOfStream)
					{
						SGCsvDocument.Line line = new SGCsvDocument.Line();
						if (line.ReadColumns(streamReader))
						{
							this.m_hLines.Add(line);
						}
					}
				}
			}
		}
		catch (Exception)
		{
			this.m_hLines.Clear();
		}
		return this.m_hLines.Count > 0;
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x0001FD20 File Offset: 0x0001DF20
	public void SaveToFile(string sCsvPath)
	{
		using (StreamWriter streamWriter = new StreamWriter(sCsvPath))
		{
			foreach (SGCsvDocument.Line line in this.m_hLines)
			{
				line.WriteColumns(streamWriter);
			}
		}
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x0001FD90 File Offset: 0x0001DF90
	private static byte[] MakeCleanLineEndingFile(string sLocPath)
	{
		try
		{
			using (FileStream fileStream = new FileStream(sLocPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				using (StreamReader streamReader = new StreamReader(fileStream))
				{
					string text = streamReader.ReadToEnd();
					text = text.Replace("\r\n", "\n");
					text = text.Replace("\r", "\n");
					using (MemoryStream memoryStream = new MemoryStream())
					{
						byte[] array = null;
						using (StreamWriter streamWriter = new StreamWriter(memoryStream))
						{
							streamWriter.Write(text);
							streamWriter.Flush();
							array = memoryStream.ToArray();
						}
						return array;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	// Token: 0x04000690 RID: 1680
	public List<SGCsvDocument.Line> m_hLines = new List<SGCsvDocument.Line>();

	// Token: 0x02000263 RID: 611
	[Serializable]
	public class Line
	{
		// Token: 0x06001BC8 RID: 7112 RVA: 0x000E433C File Offset: 0x000E253C
		private static string FormatForExport(string sString)
		{
			return sString.Replace("\"", "\"\"").Replace("\r", "");
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x000E435D File Offset: 0x000E255D
		private static string FormatOnImport(string sString)
		{
			return sString.Replace("\"\"", "\"").Replace("\"\"", "\"").Trim(' ');
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x000E4388 File Offset: 0x000E2588
		private SGCsvDocument.Line.ReadColumnResult ReadColumn(StreamReader hInput, out string sString)
		{
			sString = "";
			int num = hInput.Read();
			if (num == 44)
			{
				return SGCsvDocument.Line.ReadColumnResult.Normal;
			}
			if (num == -1 || num == 10)
			{
				return SGCsvDocument.Line.ReadColumnResult.EndOfLine;
			}
			SGCsvDocument.Line.l_hTempStringBuilder.Clear();
			SGCsvDocument.Line.ReadColumnResult readColumnResult = SGCsvDocument.Line.ReadColumnResult.Normal;
			bool flag = num == 34;
			int num2 = 0;
			for (;;)
			{
				SGCsvDocument.Line.l_hTempStringBuilder.Append((char)num);
				if (num == 34)
				{
					num2++;
				}
				int num3 = hInput.Peek();
				if (num3 == -1 || (num3 == 10 && num2 % 2 == 0))
				{
					break;
				}
				num = hInput.Read();
				if (num3 == 44 && num2 % 2 == 0)
				{
					goto IL_0080;
				}
			}
			hInput.Read();
			readColumnResult = SGCsvDocument.Line.ReadColumnResult.EndOfLine;
			IL_0080:
			if (flag)
			{
				sString = SGCsvDocument.Line.FormatOnImport(SGCsvDocument.Line.l_hTempStringBuilder.ToString().Substring(1, SGCsvDocument.Line.l_hTempStringBuilder.ToString().Length - 2));
			}
			else
			{
				sString = SGCsvDocument.Line.FormatOnImport(SGCsvDocument.Line.l_hTempStringBuilder.ToString());
			}
			return readColumnResult;
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000E4454 File Offset: 0x000E2654
		public bool ReadColumns(StreamReader hInput)
		{
			while (!hInput.EndOfStream)
			{
				string text;
				int num = (int)this.ReadColumn(hInput, out text);
				this.m_hColumns.Add(text);
				if (num == 1)
				{
					break;
				}
			}
			return true;
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x000E4484 File Offset: 0x000E2684
		public void WriteColumns(StreamWriter hOutput)
		{
			SGCsvDocument.Line.l_hTempStringBuilder.Clear();
			if (this.m_hColumns.Count > 0)
			{
				SGCsvDocument.Line.l_hTempStringBuilder.AppendFormat("{0}", SGCsvDocument.Line.FormatForExport(this.m_hColumns[0]));
				int i = 1;
				int count = this.m_hColumns.Count;
				while (i < count)
				{
					string text = this.m_hColumns[i];
					string text2 = SGCsvDocument.Line.FormatForExport(text);
					if (text.Contains("\"") || text.Contains("\n") || text.Contains(","))
					{
						SGCsvDocument.Line.l_hTempStringBuilder.AppendFormat(",\"{0}\"", text2);
					}
					else
					{
						SGCsvDocument.Line.l_hTempStringBuilder.AppendFormat(",{0}", text2);
					}
					i++;
				}
				hOutput.WriteLine(SGCsvDocument.Line.l_hTempStringBuilder.ToString());
			}
		}

		// Token: 0x040021C4 RID: 8644
		private static StringBuilder l_hTempStringBuilder = new StringBuilder(256);

		// Token: 0x040021C5 RID: 8645
		public List<string> m_hColumns = new List<string>();

		// Token: 0x040021C6 RID: 8646
		private const string EngineQuotation = "\"";

		// Token: 0x040021C7 RID: 8647
		private const string CSVQuotation = "\"\"";

		// Token: 0x020004F6 RID: 1270
		private enum ReadColumnResult
		{
			// Token: 0x04002EB7 RID: 11959
			Normal,
			// Token: 0x04002EB8 RID: 11960
			EndOfLine
		}
	}
}
