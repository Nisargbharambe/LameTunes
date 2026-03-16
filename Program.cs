using ImageProcessor;

Main();

void Main()
{
    Console.WriteLine("Hello, Wosrld2!");

    ImageHandler imageHandler = new ImageHandler();
    imageHandler.LoadImage();
    imageHandler.BuildIntensityMatrix();

}