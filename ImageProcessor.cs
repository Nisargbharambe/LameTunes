using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace ImageProcessor
{
    class ImageHandler
    {
        private Image _image {get; set;} = null!;
        void LoadImage(string imagePath = "DP-13139-001.jpg")
        {
            using Image _image = Image.Load(imagePath);
            _image.Mutate(x => x
                 .Resize(300, 150)
                 .Grayscale());
            Console.WriteLine(_image);
        }
    }
}