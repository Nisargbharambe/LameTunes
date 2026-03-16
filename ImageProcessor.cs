using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ImageProcessor
{
    class ImageHandler
    {
        private Image<Rgba32> _image {get; set;} = null!;
        private int width {get; set;}
        private int height {get; set;}
        private int[,] _intensities = null!;

        public void LoadImage(string imagePath = $"D:/IFFTTransformer/LameTunes/DP-13139-001.jpg")
        {
            _image = Image.Load<Rgba32>(imagePath);
            width = _image.Width;
            height = _image.Height;
            Console.WriteLine($"Image loaded: {width}x{height}");
        }

        public int[,] BuildIntensityMatrix()
        {
            _intensities = new int[width, height];

            // This creates a 1D buffer in row major order, which we will then convert to a 2D array for easier access.
            Rgba32[] buffer = new Rgba32[width * height];
            Rgba32[,] buffer2D = new Rgba32[width, height];

            _image.CopyPixelDataTo(buffer);

            for(int j = 0; j < height; j+= 1)
            {
                for(int i = 0; i < width; i+= 1)
                {
                    buffer2D[i,j] = buffer[j * width + i];
                }
            }
            
            Rgba32[] outputBuffer = new Rgba32[width * height];
            for(int i = 0; i < width; i++)
            {
                for(int j = 0; j < height; j++)
                {
                    Rgba32 pixel = buffer2D[i, j];
                    int intensity = (int)(0.299 * pixel.R + 0.587 * pixel.G + 0.114 * pixel.B);
                    pixel.R = (byte)intensity;
                    pixel.G = (byte)intensity;
                    pixel.B = (byte)intensity;
                    outputBuffer[j * width + i] = pixel;
                }
            }

            using (var image = Image.LoadPixelData<Rgba32>(outputBuffer, width, height))
            {
                // Work with the image
                image.Save("D:/IFFTTransformer/LameTunes/ouput.jpg");
            }


            // _image.ProcessPixelRows(accessor =>
            // {
            //     for (int y = 0; y < accessor.Height; y++)
            //     {
            //         var pixelRow = accessor.GetRowSpan(y);
            //         for (int x = 0; x < pixelRow.Length; x++)
            //         {
            //             var pixel = pixelRow[x];
            //             // Luminosity formula: converts RGB to grayscale intensity (0-255)
            //             _intensities[x, y] = (int)((0.299 * pixel.R) + (0.587 * pixel.G) + (0.114 * pixel.B));
            //         }
            //     }
            // });

            // using (Image<Rgba32> image = Image.LoadPixelData<Rgba32>(_intensities, width, height))
            // {
            //     // 3. Save as PNG
            //     image.Save("output.png");
            // }
            // SaveMatrixBinary(_intensities, "D:/temp.csv");
            PrintIntensityStatistics();
            // PrintSampleIntensities();
            return _intensities;
        }

        private void PrintIntensityStatistics()
        {
            double min = double.MaxValue;
            double max = double.MinValue;
            double sum = 0;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    double val = _intensities[x, y];
                    min = Math.Min(min, val);
                    max = Math.Max(max, val);
                    sum += val;
                }
            }

            double average = sum / (width * height);
            Console.WriteLine($"Intensity Statistics:");
            Console.WriteLine($"  Min: {min:F2}");
            Console.WriteLine($"  Max: {max:F2}");
            Console.WriteLine($"  Average: {average:F2}");
            Console.WriteLine($"  Range: {max - min:F2}");
        }

        public void PrintSampleIntensities(int startY = 1500, int startX = 2000, int rows = 100, int cols = 100)
        {
            for (int y = startY; y < Math.Min(startY + rows, height); y++)
            {
                for (int x = startX; x < Math.Min(startX + cols, width); x++)
                {
                    Console.Write($"{_intensities[y, x],6:F1} ");
                }
                Console.WriteLine();
            }
        }

        public static void SaveMatrixBinary(int[,] matrix, string path)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            // using BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create));
            using StreamWriter writer = new StreamWriter(path);
            
            writer.Write(rows);
            writer.Write(cols);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    writer.Write(matrix[i, j]);
                    if (j < cols - 1)
                        writer.Write(",");                    
                }
                writer.WriteLine();
            }
        }
    }
}
