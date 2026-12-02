using System;
using System.Collections.Generic;
using System.Text;

namespace FCSCP.Infrastructure.EES.Interfaces
{
    public interface IFileHelper
    {
        string GetFilePath(string fileName);
        IEnumerable<T> ReadCSV<T>();
        IEnumerable<T> ReadCSV<T>(string fileName);
    }
}
