using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SlugGenerator;
namespace hospital.Utilities
{
    public class Functions
    {
        public string ConverLink(string Title){
            return SlugGenerator.SlugGenerator.GenerateSlug(Title);
        }
    }
}