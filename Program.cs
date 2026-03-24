namespace _3._24._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager cheak = new Manager();
            Console.WriteLine(cheak.GetStartup());
           // cheak.Startup= DateTime.UtcNow;
            Console.WriteLine(cheak.GetStartup());
        }
    }
}
