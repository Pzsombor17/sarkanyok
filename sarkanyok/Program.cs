namespace sarkany
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<sarkanyok> sarkanyLista = FileManager.Readfile("dragons.csv");
            foreach(sarkanyok item in sarkanyLista)
            {
                Console.WriteLine(item);
            }
        }
    }
}
