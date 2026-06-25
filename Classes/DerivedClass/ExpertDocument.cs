using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp15.Classes.DerivedClass
{
    public class ExpertDocument : ProDocumentProgram
    {
        public override void SaveDocument() { Console.WriteLine("Document Saved in pdf format"); }
    }
}
