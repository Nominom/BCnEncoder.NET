using System;
using BCnEncoder.Shared.Colors;
using CommunityToolkit.HighPerformance;

namespace BCnEncoder.Shared
{
	public enum BlockPixelSize
	{
		// No blocks.
		Size1x1x1,
		// 2D Blocks
		Size4x4x1,
		Size5x4x1,
		Size5x5x1,
		Size6x5x1,
		Size6x6x1,
		Size8x5x1,
		Size8x6x1,
		Size8x8x1,
		Size10x5x1,
		Size10x6x1,
		Size10x8x1,
		Size10x10x1,
		Size12x10x1,
		Size12x12x1,
		// 3D Blocks
		Size3x3x3,
		Size4x3x3,
		Size4x4x4,
		Size5x4x4,
		Size5x5x4,
		Size5x5x5,
		Size6x5x5,
		Size6x6x5,
		Size6x6x6
	}

	public static class BlockPixelSizeExtensions
	{
		/// <summary>
		/// Get the x-size (width) of the block.
		/// </summary>
		public static int X(this BlockPixelSize pixelSize) => pixelSize switch
		{
			BlockPixelSize.Size1x1x1  => 1,
			BlockPixelSize.Size4x4x1  => 4,
			BlockPixelSize.Size5x4x1  => 5,
			BlockPixelSize.Size5x5x1  => 5,
			BlockPixelSize.Size6x5x1  => 6,
			BlockPixelSize.Size6x6x1  => 6,
			BlockPixelSize.Size8x5x1  => 8,
			BlockPixelSize.Size8x6x1  => 8,
			BlockPixelSize.Size8x8x1  => 8,
			BlockPixelSize.Size10x5x1 => 10,
			BlockPixelSize.Size10x6x1 => 10,
			BlockPixelSize.Size10x8x1 => 10,
			BlockPixelSize.Size10x10x1 => 10,
			BlockPixelSize.Size12x10x1 => 12,
			BlockPixelSize.Size12x12x1 => 12,
			BlockPixelSize.Size3x3x3  => 3,
			BlockPixelSize.Size4x3x3  => 4,
			BlockPixelSize.Size4x4x4  => 4,
			BlockPixelSize.Size5x4x4  => 5,
			BlockPixelSize.Size5x5x4  => 5,
			BlockPixelSize.Size5x5x5  => 5,
			BlockPixelSize.Size6x5x5  => 6,
			BlockPixelSize.Size6x6x5  => 6,
			BlockPixelSize.Size6x6x6  => 6,
			_ => throw new ArgumentOutOfRangeException(nameof(pixelSize), pixelSize, null)
		};

		/// <summary>
		/// Get the y-size (height) of the block.
		/// </summary>
		public static int Y(this BlockPixelSize pixelSize) => pixelSize switch
		{
			BlockPixelSize.Size1x1x1   => 1,
			BlockPixelSize.Size4x4x1   => 4,
			BlockPixelSize.Size5x4x1   => 4,
			BlockPixelSize.Size5x5x1   => 5,
			BlockPixelSize.Size6x5x1   => 5,
			BlockPixelSize.Size6x6x1   => 6,
			BlockPixelSize.Size8x5x1   => 5,
			BlockPixelSize.Size8x6x1   => 6,
			BlockPixelSize.Size8x8x1   => 8,
			BlockPixelSize.Size10x5x1  => 5,
			BlockPixelSize.Size10x6x1  => 6,
			BlockPixelSize.Size10x8x1  => 8,
			BlockPixelSize.Size10x10x1 => 10,
			BlockPixelSize.Size12x10x1 => 10,
			BlockPixelSize.Size12x12x1 => 12,
			BlockPixelSize.Size3x3x3   => 3,
			BlockPixelSize.Size4x3x3   => 3,
			BlockPixelSize.Size4x4x4   => 4,
			BlockPixelSize.Size5x4x4   => 4,
			BlockPixelSize.Size5x5x4   => 5,
			BlockPixelSize.Size5x5x5   => 5,
			BlockPixelSize.Size6x5x5   => 5,
			BlockPixelSize.Size6x6x5   => 6,
			BlockPixelSize.Size6x6x6   => 6,
			_ => throw new ArgumentOutOfRangeException(nameof(pixelSize), pixelSize, null)
		};

		/// <summary>
		/// Get the z-size (depth) of the block.
		/// </summary>
		public static int Z(this BlockPixelSize pixelSize) => pixelSize switch
		{
			BlockPixelSize.Size1x1x1   => 1,
			BlockPixelSize.Size4x4x1   => 1,
			BlockPixelSize.Size5x4x1   => 1,
			BlockPixelSize.Size5x5x1   => 1,
			BlockPixelSize.Size6x5x1   => 1,
			BlockPixelSize.Size6x6x1   => 1,
			BlockPixelSize.Size8x5x1   => 1,
			BlockPixelSize.Size8x6x1   => 1,
			BlockPixelSize.Size8x8x1   => 1,
			BlockPixelSize.Size10x5x1  => 1,
			BlockPixelSize.Size10x6x1  => 1,
			BlockPixelSize.Size10x8x1  => 1,
			BlockPixelSize.Size10x10x1 => 1,
			BlockPixelSize.Size12x10x1 => 1,
			BlockPixelSize.Size12x12x1 => 1,
			BlockPixelSize.Size3x3x3   => 3,
			BlockPixelSize.Size4x3x3   => 3,
			BlockPixelSize.Size4x4x4   => 4,
			BlockPixelSize.Size5x4x4   => 4,
			BlockPixelSize.Size5x5x4   => 4,
			BlockPixelSize.Size5x5x5   => 5,
			BlockPixelSize.Size6x5x5   => 5,
			BlockPixelSize.Size6x6x5   => 5,
			BlockPixelSize.Size6x6x6   => 6,
			_ => throw new ArgumentOutOfRangeException(nameof(pixelSize), pixelSize, null)
		};
	}

	internal static class ImageToBlocks
	{
		internal static void ColorsFromRawBlocks(RawBlock4X4RgbaFloat[] blocks, Span<ColorRgbaFloat> output, int pixelWidth, int pixelHeight)
		{
			var blocksWidth = ((pixelWidth + 3) & ~3) >> 2;

			for (var y = 0; y < pixelHeight; y++)
			{
				for (var x = 0; x < pixelWidth; x++)
				{
					var blockIndexX = x >> 2;
					var blockIndexY = y >> 2;
					var blockInternalIndexX = x & 3;
					var blockInternalIndexY = y & 3;

					var blockIndex = blockIndexX + blockIndexY * blocksWidth;

					output[x + y * pixelWidth] = blocks[blockIndex][blockInternalIndexX, blockInternalIndexY];
				}
			}
		}

		internal static RawBlock4X4RgbaFloat[] ImageTo4X4(ReadOnlyMemory<ColorRgbaFloat> image, int width, int height, out int blocksWidth, out int blocksHeight)
		{
			blocksWidth = ((width + 3) & ~3) >> 2;
			blocksHeight = ((height + 3) & ~3) >> 2;

			var output = new RawBlock4X4RgbaFloat[blocksWidth * blocksHeight];

			var span = image.Span;

			for (var y = 0; y < height; y++)
			{
				for (var x = 0; x < width; x++)
				{
					var color = span[y * width + x];

					var blockIndexX = x >> 2;
					var blockIndexY = y >> 2;
					var blockInternalIndexX = x & 3;
					var blockInternalIndexY = y & 3;

					output[blockIndexX + blockIndexY * blocksWidth][blockInternalIndexX, blockInternalIndexY] = color;
				}
			}

			// Fill in block y with edge color
			if ((height & 3) != 0)
			{
				var yPaddingStart = height & 3;
				for (var i = 0; i < blocksWidth; i++)
				{
					var lastBlock = output[i + blocksWidth * (blocksHeight - 1)];
					for (var y = yPaddingStart; y < 4; y++)
					{
						for (var x = 0; x < 4; x++)
						{
							lastBlock[x, y] = lastBlock[x, y - 1];
						}
					}
					output[i + blocksWidth * (blocksHeight - 1)] = lastBlock;
				}
			}

			// Fill in block x with edge color
			if ((width & 3) != 0)
			{
				var xPaddingStart = width & 3;
				for (var i = 0; i < blocksHeight; i++)
				{
					var lastBlock = output[blocksWidth - 1 + i * blocksWidth];
					for (var x = xPaddingStart; x < 4; x++)
					{
						for (var y = 0; y < 4; y++)
						{
							lastBlock[x, y] = lastBlock[x - 1, y];
						}
					}
					output[blocksWidth - 1 + i * blocksWidth] = lastBlock;
				}
			}

			return output;
		}

		public static int CalculateNumOfBlocks(CompressionFormat blockFormat, int pixelWidth, int pixelHeight, int pixelDepth = 1)
		{
			CalculateNumOfBlocks(blockFormat, pixelWidth, pixelHeight, pixelDepth, out var blocksWidth, out var blocksHeight, out var blocksDepth);
			return blocksWidth * blocksHeight * blocksDepth;
		}
		public static void CalculateNumOfBlocks(CompressionFormat blockFormat, int pixelWidth, int pixelHeight, int pixelDepth, out int blocksWidth, out int blocksHeight, out int blocksDepth)
		{
			BlockPixelSize blockSize = blockFormat.GetBlockPixelSize();

			// Default case
			if (blockSize == BlockPixelSize.Size4x4x1)
			{
				blocksWidth = ((pixelWidth + 3) & ~3) >> 2;
				blocksHeight = ((pixelHeight + 3) & ~3) >> 2;
				blocksDepth = pixelDepth;
			}
			else if (blockSize == BlockPixelSize.Size1x1x1)
			{
				blocksWidth = pixelWidth;
				blocksHeight = pixelHeight;
				blocksDepth = pixelDepth;
			}
			else
			{
				var blockSizeX = blockSize.X();
				var blockSizeY = blockSize.Y();
				var blockSizeZ = blockSize.Z();

				blocksWidth = (pixelWidth + blockSizeX - 1) / blockSizeX;
				blocksHeight = (pixelHeight + blockSizeY - 1)  / blockSizeY;
				blocksDepth = (pixelDepth + blockSizeZ - 1) / blockSizeZ;
			}
		}
	}
}
