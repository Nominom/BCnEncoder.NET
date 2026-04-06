using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BCnEncoder.TextureFormats;
using BCnEncTests.Api;
using Xunit;
using Xunit.Abstractions;

namespace BCnEncTests.FileFormats
{
	public class FileFormatTests
	{
		private readonly ITestOutputHelper _output;

		public FileFormatTests(ITestOutputHelper output)
		{
			_output = output;
		}

		private static string FormatKtxHeader(KtxFile ktx)
		{
			var h = ktx.header;
			var sb = new StringBuilder();
			sb.AppendLine($"  GlType:                {h.GlType} (0x{(uint)h.GlType:X})");
			sb.AppendLine($"  GlTypeSize:            {h.GlTypeSize}");
			sb.AppendLine($"  GlFormat:              {h.GlFormat} (0x{(uint)h.GlFormat:X})");
			sb.AppendLine($"  GlInternalFormat:      {h.GlInternalFormat} (0x{(uint)h.GlInternalFormat:X})");
			sb.AppendLine($"  GlBaseInternalFormat:  {h.GlBaseInternalFormat} (0x{(uint)h.GlBaseInternalFormat:X})");
			sb.AppendLine($"  PixelWidth:            {h.PixelWidth}");
			sb.AppendLine($"  PixelHeight:           {h.PixelHeight}");
			sb.AppendLine($"  PixelDepth:            {h.PixelDepth}");
			sb.AppendLine($"  NumberOfArrayElements: {h.NumberOfArrayElements}");
			sb.AppendLine($"  NumberOfFaces:         {h.NumberOfFaces}");
			sb.AppendLine($"  NumberOfMipmapLevels:  {h.NumberOfMipmapLevels}");
			sb.AppendLine($"  BytesOfKeyValueData:   {h.BytesOfKeyValueData}");
			if (ktx.KeyValuePairs.Count > 0)
			{
				sb.AppendLine($"  KeyValuePairs ({ktx.KeyValuePairs.Count}):");
				foreach (var kvp in ktx.KeyValuePairs)
					sb.AppendLine($"    {kvp.Key} = {Encoding.UTF8.GetString(kvp.Value)}");
			}
			return sb.ToString();
		}

		private static string FourCcToString(uint fourCc)
		{
			return new string(new[]
			{
				(char)(fourCc & 0xFF),
				(char)((fourCc >> 8) & 0xFF),
				(char)((fourCc >> 16) & 0xFF),
				(char)((fourCc >> 24) & 0xFF),
			});
		}

		private static string FormatDdsHeader(DdsFile dds)
		{
			var h = dds.header;
			var dx10 = dds.dx10Header;
			var sb = new StringBuilder();
			sb.AppendLine($"  dwSize:              {h.dwSize}");
			sb.AppendLine($"  dwFlags:             {h.dwFlags}");
			sb.AppendLine($"  dwWidth:             {h.dwWidth}");
			sb.AppendLine($"  dwHeight:            {h.dwHeight}");
			sb.AppendLine($"  dwDepth:             {h.dwDepth}");
			sb.AppendLine($"  dwMipMapCount:       {h.dwMipMapCount}");
			sb.AppendLine($"  dwPitchOrLinearSize: {h.dwPitchOrLinearSize}");
			sb.AppendLine($"  dwCaps:              {h.dwCaps}");
			sb.AppendLine($"  dwCaps2:             {h.dwCaps2}");
			sb.AppendLine($"  PixelFormat:");
			sb.AppendLine($"    dwSize:        {h.ddsPixelFormat.dwSize}");
			sb.AppendLine($"    dwFlags:       {h.ddsPixelFormat.dwFlags}");
			sb.AppendLine($"    dwFourCc:      '{FourCcToString(h.ddsPixelFormat.dwFourCc)}' (0x{h.ddsPixelFormat.dwFourCc:X8})");
			sb.AppendLine($"    dwRgbBitCount: {h.ddsPixelFormat.dwRgbBitCount}");
			sb.AppendLine($"    dwRBitMask:    0x{h.ddsPixelFormat.dwRBitMask:X8}");
			sb.AppendLine($"    dwGBitMask:    0x{h.ddsPixelFormat.dwGBitMask:X8}");
			sb.AppendLine($"    dwBBitMask:    0x{h.ddsPixelFormat.dwBBitMask:X8}");
			sb.AppendLine($"    dwABitMask:    0x{h.ddsPixelFormat.dwABitMask:X8}");
			if (h.ddsPixelFormat.IsDxt10Format)
			{
				sb.AppendLine($"  DX10 Header:");
				sb.AppendLine($"    dxgiFormat:        {dx10.dxgiFormat}");
				sb.AppendLine($"    resourceDimension: {dx10.resourceDimension}");
				sb.AppendLine($"    miscFlag:          0x{dx10.miscFlag:X8}");
				sb.AppendLine($"    arraySize:         {dx10.arraySize}");
				sb.AppendLine($"    miscFlags2:        0x{dx10.miscFlags2:X8}");
			}
			return sb.ToString();
		}

		private static string DiffHeaders(string original, string updated)
		{
			var oldLines = original.Split('\n');
			var newLines = updated.Split('\n');
			var sb = new StringBuilder();
			var maxLen = Math.Max(oldLines.Length, newLines.Length);
			var hasDiff = false;
			for (var i = 0; i < maxLen; i++)
			{
				var oldLine = i < oldLines.Length ? oldLines[i].TrimEnd() : "<missing>";
				var newLine = i < newLines.Length ? newLines[i].TrimEnd() : "<missing>";
				if (oldLine != newLine)
				{
					sb.AppendLine($"- {oldLine}");
					sb.AppendLine($"+ {newLine}");
					hasDiff = true;
				}
			}
			return hasDiff ? sb.ToString() : "  (no differences)";
		}

		public static IEnumerable<object[]> GetTestFiles(string path, string extension)
		{
			var decodingTestFiles = DecodingTests.GetTestFiles(path, extension);
			foreach (var testFile in decodingTestFiles)
			{
				yield return [testFile[0], testFile[2]];
			}
		}

		[SkippableTheory]
		[MemberData(nameof(GetTestFiles), "testktx", ".ktx")]
		public void TestReadWriteKtxBitExact(string testImage, string path)
		{
			DecodingTests.CheckSkip(testImage);

			var originalStream = new MemoryStream();
			using var ofs = File.OpenRead(Path.Combine(path, testImage));
			ofs.CopyTo(originalStream);

			originalStream.Seek(0, SeekOrigin.Begin);
			var ktx1 = KtxFile.Load(originalStream);

			var ktx2 = ktx1.ToTextureData().AsTexture<KtxFile>();

			using var newStream = new MemoryStream();
			ktx2.WriteToStream(newStream);

			newStream.Seek(0, SeekOrigin.Begin);
			originalStream.Seek(0, SeekOrigin.Begin);

			var ktx1Header = FormatKtxHeader(ktx1);
			var ktx2Header = FormatKtxHeader(ktx2);
			_output.WriteLine("=== ORIGINAL KTX HEADER ===");
			_output.WriteLine(ktx1Header);
			_output.WriteLine("=== NEW KTX HEADER ===");
			_output.WriteLine(ktx2Header);
			_output.WriteLine("=== KTX HEADER DIFF ===");
			_output.WriteLine(DiffHeaders(ktx1Header, ktx2Header));

			Assert.Equal(newStream.Length, originalStream.Length);
			Assert.Equal(newStream.ToArray(), originalStream.ToArray());
		}

		[SkippableTheory]
		[MemberData(nameof(GetTestFiles), "testdds", ".dds")]
		public void TestReadWriteDdsBitExact(string testImage, string path)
		{
			DecodingTests.CheckSkip(testImage);

			var originalStream = new MemoryStream();
			using var ofs = File.OpenRead(Path.Combine(path, testImage));
			ofs.CopyTo(originalStream);

			originalStream.Seek(0, SeekOrigin.Begin);
			var dds1 = DdsFile.Load(originalStream);

			if (testImage.Contains("dx10"))
			{
				DdsFile.PreferredMinApiLevel = DdsFile.DxApiLevel.Dx12;
			}
			else
			{
				DdsFile.PreferredMinApiLevel = DdsFile.DxApiLevel.Dx9;
			}

			var dds2 = new DdsFile();
			dds2.FromTextureData(dds1.ToTextureData());

			using var newStream = new MemoryStream();
			dds2.WriteToStream(newStream);

			newStream.Seek(0, SeekOrigin.Begin);
			originalStream.Seek(0, SeekOrigin.Begin);

			var dds1Header = FormatDdsHeader(dds1);
			var dds2Header = FormatDdsHeader(dds2);
			_output.WriteLine("=== ORIGINAL DDS HEADER ===");
			_output.WriteLine(dds1Header);
			_output.WriteLine("=== NEW DDS HEADER ===");
			_output.WriteLine(dds2Header);
			_output.WriteLine("=== DDS HEADER DIFF ===");
			_output.WriteLine(DiffHeaders(dds1Header, dds2Header));

			Assert.Equal(newStream.Length, originalStream.Length);
			Assert.Equal(newStream.ToArray(), originalStream.ToArray());
		}
	}
}
