using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp15.Classes.DerivedClass
{
    public class ProDocumentProgram : DocumentProgram
    {
        public override sealed void EditDocument() { Console.WriteLine("Document Edited"); }
        public override void SaveDocument() { Console.WriteLine("Document Saved in doc format, for pdf format buy Expert packet"); }
    }
}
