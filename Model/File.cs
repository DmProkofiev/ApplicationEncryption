using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationEncryption.Model
{
    public class FileObject
    {
        public string FilePath { get; set; }
        public string FileName => System.IO.Path.GetFileName(FilePath);
        public long FileSize { get; set; }
        public bool IsEncrypted { get; set; }

        public FileObject(string filePath, long fileSize, bool isEncrypted)
        {
            FilePath = filePath;
            FileSize = fileSize;
            IsEncrypted = isEncrypted;
        }
        public FileObject() { }
    }
}
