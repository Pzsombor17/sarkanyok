using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sarkany
{
    internal class FileManager
    {
        public static List<sarkanyok> Readfile(string fileName)
        {
            List<sarkanyok> sorok = new List<sarkanyok>();
            try
            {
                foreach (string sor in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
                {
                    string[] temp = sor.Split(";");

                    sorok.Add(new sarkanyok(temp));

                }
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }
            return sorok;
        }
    }
}
