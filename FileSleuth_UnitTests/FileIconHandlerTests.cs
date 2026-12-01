using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using FileSleuth.FileManager;

namespace FileSleuth_UnitTests
{
    [TestClass]
    public class FileIconHandlerTests
    {

        [TestMethod]
        public void FileIconHandler_RetrieveIcon()
        {
            FileIconHandler iconHandler = new FileIconHandler();

            FileData testFile = new FileData(); 

            string testFilePath = "FileSleuth_UnitTests.FileIconHandler_TestFiles.test.txt";

            testFile.FilePath = testFilePath;

            BitmapSource testIconSrc = iconHandler.RetrieveIcon(testFile);

            Assert.IsTrue(testIconSrc.PixelWidth > 0 && testIconSrc.PixelHeight > 0);
        }
    }    
}