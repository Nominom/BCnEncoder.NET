[![Nuget](https://img.shields.io/nuget/v/BCnEncoder.Net)](https://www.nuget.org/packages/BCnEncoder.Net/)
[![Tests](https://github.com/Nominom/BCnEncoder.NET/actions/workflows/dotnetcore.yml/badge.svg)](https://github.com/Nominom/BCnEncoder.NET/actions/workflows/dotnetcore.yml)

# BCnEncoder.NET
A Cross-platform BCn / DXT encoding libary for .NET

# What is it?
BCnEncoder.NET is a library for compressing rgba images to different block-compressed formats. It has no native dependencies and is .NET Standard 2.1 & 2.0 compatible.

Supported formats are:
 - Raw unsigned byte R, RG, RGB and RGBA formats
 - BC1 (S3TC DXT1)
 - BC2 (S3TC DXT3)
 - BC3 (S3TC DXT5)
 - BC4 (RGTC1)
 - BC5 (RGTC2)
 - BC6 (BPTC_FLOAT)
 - BC7 (BPTC)

# Current state
The current state of this library is in development but quite usable. I'm planning on implementing support for more codecs and 
different algorithms. The current version is capable of encoding and decoding BC1-BC7 images in both KTX or DDS formats.

.NET Standard 2.0 support is experimental, and relies on [PolySharp](https://www.nuget.org/packages/PolySharp) & [Microsoft.Bcl.Numerics](https://www.nuget.org/packages/Microsoft.Bcl.Numerics).

Please note, that the API might change between versions.

# Dependencies
Current dependencies are:
* [CommunityToolkit.HighPerformance](https://www.nuget.org/packages/CommunityToolkit.HighPerformance/) licensed under the [MIT](https://opensource.org/licenses/MIT) license for Span2D and Memory2D types.

Additionally, for .NET Standard 2.0:
* [PolySharp](https://www.nuget.org/packages/PolySharp) licensed under the [MIT](https://opensource.org/licenses/MIT) license.
* [Microsoft.Bcl.Numerics](https://www.nuget.org/packages/Microsoft.Bcl.Numerics) licensed under the [MIT](https://opensource.org/licenses/MIT) license.

# Image library extensions
This library has extension packages available for the following image libraries:

[ImageSharp](https://www.nuget.org/packages/BCnEncoder.Net.ImageSharp/)

**I will not be updating the ImageSharp package for now due to licensing.**

# Upgrading to 2.0

If you're upgrading from 1.X.X to version 2, expect some of your exsting code to be broken. ImageSharp was removed as a core dependency in version 2.0, so the code will no longer work with ImageSharp's Image types by default. You can install the extension package for ImageSharp to continue using this library easily with ImageSharp apis.

# API
The below examples are using the ImageSharp extension package. For more detailed usage examples, you can go look at the unit tests.

Remember add the following usings to the top of the file:
```CSharp
using BCnEncoder.Encoder;
using BCnEncoder.Decoder;
using BCnEncoder.Shared;
using BCnEncoder.ImageSharp;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
```

Here's an example on how to encode a png image to BC1 without alpha, and save it to a file.
```CSharp
using Image<Rgba32> image = Image.Load<Rgba32>("example.png");

BcEncoder encoder = new BcEncoder();

encoder.OutputOptions.GenerateMipMaps = true;
encoder.OutputOptions.Quality = CompressionQuality.Balanced;
encoder.OutputOptions.Format = CompressionFormat.Bc1;
encoder.OutputOptions.FileFormat = OutputFileFormat.Ktx; //Change to Dds for a dds file.

using FileStream fs = File.OpenWrite("example.ktx");
encoder.EncodeToStream(image, fs);
```

And how to decode a compressed image from a KTX file and save it to png format.
```CSharp
using FileStream fs = File.OpenRead("compressed_bc1.ktx");

BcDecoder decoder = new BcDecoder();
using Image<Rgba32> image = decoder.DecodeToImageRgba32(fs);

using FileStream outFs = File.OpenWrite("decoding_test_bc1.png");
image.SaveAsPng(outFs);
```

How to encode an HDR image with BC6H. 
(HdrImage class reads and writes Radiance HDR files. This class is experimental and subject to be removed)
```CSharp
HdrImage image = HdrImage.Read("example.hdr");
			
BcEncoder encoder = new BcEncoder();

encoder.OutputOptions.GenerateMipMaps = true;
encoder.OutputOptions.Quality = CompressionQuality.Balanced;
encoder.OutputOptions.Format = CompressionFormat.Bc6U;
encoder.OutputOptions.FileFormat = OutputFileFormat.Ktx; //Change to Dds for a dds file.

using FileStream fs = File.OpenWrite("example.ktx");
encoder.EncodeToStreamHdr(image.PixelMemory, fs);
```

How to decode a BC6H encoded file.
```CSharp
using FileStream fs = File.OpenRead("compressed_bc6.ktx");

BcDecoder decoder = new BcDecoder();
Memory2D<ColorRgbFloat> pixels = decoder.DecodeHdr2D(fs);

HdrImage image = new HdrImage(pixels.Span);

using FileStream outFs = File.OpenWrite("decoded.hdr");
image.Write(outFs);
```

# TO-DO

- [x] BC1 / DXT1 Encoding Without Alpha
- [x] BC1 / DXT1 Encoding With 1bit of alpha
- [x] BC2 / DXT3 Encoding
- [x] BC3 / DXT5 Encoding
- [x] BC4 Encoding
- [x] BC5 Encoding
- [x] BC7 / BPTC Encoding
- [x] DDS file support
- [x] Implement PCA to remove Accord.Statistics dependency
- [x] BC6H HDR Encoding
- [ ] Performance improvements
- [ ] ETC / ETC2 Encoding?

# Contributing
All contributions are welcome, but I haven't had that much time to review or develop things in this project lately. I will not look at anything that smells like AI slop. Please note, that by submitting a pull request you accept that your code will be dual licensed under MIT and public domain Unlicense.

# AI Usage Disclosure
This project was mostly made during the time when AI assisted code still meant using smart autocomplete to complete lines or small blocks of code I wrote by hand. This means all functional code and API design is approved and mostly written by a human being. Agent-based coding assistants have later touched the project, but only for refactoring and test-coverage purposes. 

I plan to keep writing the functional parts myself, as I enjoy the process, but agents will probably be involved in the process in the future as well in refactoring, reviewing and testing the code.

# License
This library is dual-licensed under the [Unlicense](https://unlicense.org/) and [MIT](https://opensource.org/licenses/MIT) licenses.

You may use this code under the terms of either license.

Please note, that any dependencies of this project are licensed under their own respective licenses.
