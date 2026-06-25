using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp15.Classes
{
    public class DocumentProgram
    {
        public void OpenDocument() { Console.WriteLine("Document Opened"); }
        public virtual void EditDocument() { Console.WriteLine("Can Edit in Pro and Expert versions"); }
        public virtual void SaveDocument() { Console.WriteLine("Can Save in Pro and Expert versions"); }
    }
}
