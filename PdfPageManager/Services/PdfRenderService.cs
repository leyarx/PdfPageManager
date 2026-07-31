using Datalogics.PDFL;
using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PdfPageManager.Services
{
    public unsafe class PdfRenderService : IPdfRenderService
    {
        public BitmapSource? RenderThumbnail(Page page)
        {
            try
            {
                using (var image = page.GetImage(page.CropBox, new PageImageParams() { HorizontalResolution = 72, VerticalResolution = 72 }))
                {
#if REVIT2025
                    var bitmap = image.Bitmap;
#else
                    var bitmap = ConvertRawBytesToBitmap(image.Data, image.Width, image.Height);
#endif
                    return Convert(bitmap);
                }
            }
            catch
            {
                return null;
            }
        }

        public static BitmapSource Convert(System.Drawing.Bitmap bitmap)
        {
            var bitmapData = bitmap.LockBits(
                new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height),
                System.Drawing.Imaging.ImageLockMode.ReadOnly, bitmap.PixelFormat);

            var bitmapSource = BitmapSource.Create(
                bitmapData.Width, bitmapData.Height,
                bitmap.HorizontalResolution, bitmap.VerticalResolution,
                PixelFormats.Bgr24, null,
                bitmapData.Scan0, bitmapData.Stride * bitmapData.Height, bitmapData.Stride);

            bitmap.UnlockBits(bitmapData);

            return bitmapSource;
        }

        public static System.Drawing.Bitmap ConvertRawBytesToBitmap(byte[] rawPixels, int width, int height)
        {
            // 1. Create a blank GDI+ Bitmap with the correct pixel format
            var bmp = new System.Drawing.Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            // 2. Lock the standard bitmap's bits in memory to write directly to them
            var bmpData = bmp.LockBits(
                new Rectangle(0, 0, width, height),
                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                bmp.PixelFormat
            );

            try
            {
                int bytesPerPixel = 3; // 24bpp

                // Calculate the absolute width of a row in your source byte array
                int sourceRowWidth = width * bytesPerPixel;

                // Start at the beginning of the GDI+ memory allocation
                IntPtr currentDestinationPointer = bmpData.Scan0;

                // Cast the Scan0 pointer to a byte pointer for direct memory access
                byte* destScan0 = (byte*)bmpData.Scan0;

                for (int y = 0; y < height; y++)
                {
                    int sourceRowOffset = y * sourceRowWidth;

                    // Get the pointer to the exact start of the current row in the destination bitmap
                    byte* destRowPtr = destScan0 + (y * bmpData.Stride);

                    for (int x = 0; x < width; x++)
                    {
                        int pixelOffset = x * bytesPerPixel;
                        int currentSourceIndex = sourceRowOffset + pixelOffset;

                        // Swap channels from Source (RGB) to Destination (BGR)
                        destRowPtr[pixelOffset + 0] = rawPixels[currentSourceIndex + 2]; // Blue = Source Red
                        destRowPtr[pixelOffset + 1] = rawPixels[currentSourceIndex + 1]; // Green = Source Green
                        destRowPtr[pixelOffset + 2] = rawPixels[currentSourceIndex + 0]; // Red = Source Blue
                    }
                }

            }
            finally
            {
                // 4. Always unlock the bits to prevent memory leaks and locks
                bmp.UnlockBits(bmpData);
            }

            return bmp;
        }
    }
}
