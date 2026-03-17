using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ImageProcessor
{
    class ImageHandler
    {
        private Rgba32[,] _imageBuffer {get; set;} = null!;
        private int[,] _grayscaleIntensities {get; set; } = null!;
        private int _width {get; set;}
        private int _height {get; set;}

        public void LoadImage(string imagePath = $"D:/IFFTTransformer/LameTunes/DP-13139-001.jpg")
        {
            using Image<Rgba32> image = Image.Load<Rgba32>(imagePath);
            _width = image.Width;
            _height = image.Height;

            Rgba32[] buffer1D = new Rgba32[_width * _height];
            image.CopyPixelDataTo(buffer1D);
            _imageBuffer = OneToTwoDimesion(buffer1D);

            Console.WriteLine($"Image loaded: {_width}x{_height}");
        }
        public Rgba32[,] OneToTwoDimesion(Rgba32[] buffer)
        {
            Rgba32[,] buffer2D = new Rgba32[_width, _height];

            for(int j = 0; j < _height; j+= 1)
            {
                for(int i = 0; i < _width; i+= 1)
                {
                    buffer2D[i,j] = buffer[j * _width + i];
                }
            }
            return buffer2D;
        }
        public Rgba32[] TwoToOneDimension(Rgba32[,] buffer2D)
        {
            Rgba32[] buffer = new Rgba32[_width * _height];
            for(int i = 0; i < _width; i++)
            {
                for(int j = 0; j < _height; j++)
                {
                    Rgba32 pixel = buffer2D[i, j];
                    buffer[j * _width + i] = pixel;
                }
            }
            return buffer;
        }
        public void SaveImageFrom2DBuffer(Rgba32[,] buffer2D, string imagePath = "D:/IFFTTransformer/LameTunes/ouput.jpg")
        {
            Rgba32[] buffer = TwoToOneDimension(buffer2D);
            using (var image = Image.LoadPixelData<Rgba32>(buffer, _width, _height))
            {
                image.Save(imagePath);
            }

            Console.WriteLine($"Image saved to: {imagePath}");
        }
        public Rgba32[,] GrayscaleTransformer(Rgba32[,] buffer2D)
        {
            Rgba32[,] output2DBuffer = new Rgba32[_width, _height];
            for(int i = 0; i < _width; i++)
            {
                for(int j = 0; j < _height; j++)
                {
                    Rgba32 pixel = buffer2D[i, j];
                    int intensity = (int)(0.299 * pixel.R + 0.587 * pixel.G + 0.114 * pixel.B);
                    pixel.R = (byte)intensity;
                    pixel.G = (byte)intensity;
                    pixel.B = (byte)intensity;

                    output2DBuffer[i,j] = pixel;
                }
            }
            return output2DBuffer;
        }

        #region Statistical Observation: Use this method to visual the image in verbose mode.
        private void PrintIntensityStatistics()
        {
            double min = double.MaxValue;
            double max = double.MinValue;
            double sum = 0;

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    double val = _grayscaleIntensities[x, y];
                    min = Math.Min(min, val);
                    max = Math.Max(max, val);
                    sum += val;
                }
            }

            double average = sum / (_width * _height);
            Console.WriteLine($"Intensity Statistics:");
            Console.WriteLine($"  Min: {min:F2}");
            Console.WriteLine($"  Max: {max:F2}");
            Console.WriteLine($"  Average: {average:F2}");
            Console.WriteLine($"  Range: {max - min:F2}");
        }
        public void PrintSampleIntensities(int startY = 1500, int startX = 2000, int rows = 100, int cols = 100)
        {
            for (int y = startY; y < Math.Min(startY + rows, _height); y++)
            {
                for (int x = startX; x < Math.Min(startX + cols, _width); x++)
                {
                    Console.Write($"{_grayscaleIntensities[y, x],6:F1} ");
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
        #endregion
    }
}
