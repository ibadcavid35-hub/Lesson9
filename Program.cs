using ConsoleApp15.Classes;
using ConsoleApp15.Classes.DerivedClass;

namespace ConsoleApp15
{
    public delegate void MyDel();
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool isRun = true;
            int select = 0;
            while (isRun)
            {
                Console.Clear();
                Console.WriteLine("Seçiminizi edin: ");
                string[] secimler = { "base", "pro", "expert", "exit" };
                for (int i = 0; i < secimler.Length; i++)
                {
                    if (i == select)
                    {
                        Console.BackgroundColor = ConsoleColor.White; Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($">>  {secimler[i]}"); Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"    {secimler[i]}");
                    }
                }
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.UpArrow && select > 0) { select--; }
                if (key.Key == ConsoleKey.DownArrow && select < secimler.Length) { select++; }
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.Clear();
                    if (select == 0)
                    {
                        DocumentProgram DocProgram = new DocumentProgram();
                        MyDel myDelDoc = DocProgram.OpenDocument;
                        myDelDoc += DocProgram.EditDocument;
                        myDelDoc += DocProgram.SaveDocument;
                        myDelDoc.Invoke();
                        Console.ReadKey(true);
                    }
                    else if (select == 1)
                    {
                        DocumentProgram proDocProgram = new ProDocumentProgram();
                        MyDel myDelPro = proDocProgram.OpenDocument;
                        myDelPro += proDocProgram.EditDocument;
                        myDelPro += proDocProgram.SaveDocument;
                        myDelPro.Invoke();
                        Console.ReadKey(true);
                    }
                    else if (select == 2)
                    {
                        DocumentProgram expertProgram = new ExpertDocument();
                        MyDel myDelExp = expertProgram.OpenDocument;
                        myDelExp += expertProgram.EditDocument;
                        myDelExp += expertProgram.SaveDocument;
                        myDelExp.Invoke();
                        Console.ReadKey(true);
                    }
                    else if (select == 3) { Console.WriteLine("Çıxış etdiniz."); isRun = false; break; }
                }
            }
        }
    }
}

