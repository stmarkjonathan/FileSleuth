using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Storage.FileSystem;
using Windows.Win32.UI.Shell;

namespace FileSleuth.FileManager
{
    internal class FileIconHandler
    {
        ConcurrentDictionary<string, BitmapSource> extensionIconSrcs;
        public FileIconHandler()
        {
            extensionIconSrcs = InitalizeDefaultIcons();    


        }

        private ConcurrentDictionary<string, BitmapSource> InitalizeDefaultIcons()
        {
            ConcurrentDictionary<string, BitmapSource> dict = new ConcurrentDictionary<string, BitmapSource>();

            //need non-empty string in filePath to prevent from returning system drive icon
            dict[""] = GetFileIcon("foo", FILE_FLAGS_AND_ATTRIBUTES.FILE_ATTRIBUTE_NORMAL);

            dict["Directory"] = GetFileIcon("foo", FILE_FLAGS_AND_ATTRIBUTES.FILE_ATTRIBUTE_DIRECTORY);
            return dict;
        }

        private BitmapSource GetFileIcon(string filePath, FILE_FLAGS_AND_ATTRIBUTES flags)
        {
            SHFILEINFOW shFileInfo = new SHFILEINFOW();

            nuint success = PInvoke.SHGetFileInfo(filePath,
                flags,
                ref shFileInfo,
                SHGFI_FLAGS.SHGFI_ICON | SHGFI_FLAGS.SHGFI_SMALLICON | SHGFI_FLAGS.SHGFI_USEFILEATTRIBUTES);

            if(success != 0 && shFileInfo.hIcon.IsNull == false)
            {
                BitmapSource iconSrc = Imaging.CreateBitmapSourceFromHIcon(shFileInfo.hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());

                iconSrc.Freeze();

                PInvoke.DestroyIcon(shFileInfo.hIcon);

                return iconSrc;
            }
            else
            {
                return extensionIconSrcs[""];
            }        
        }

        public void TestIcon(FileData file)
        {
            if (file.IsDirectory)
            {
                file.FileIcon = extensionIconSrcs["Directory"];
                return;
            }
                
            string pathExtension = Path.GetExtension(file.FilePath);

            if(pathExtension != ".exe" && extensionIconSrcs.ContainsKey(pathExtension))
            {
                file.FileIcon = extensionIconSrcs[pathExtension];
                return;
            }

            BitmapSource iconSrc = GetFileIcon(file.FilePath, FILE_FLAGS_AND_ATTRIBUTES.FILE_ATTRIBUTE_NORMAL);

            file.FileIcon = iconSrc;
            extensionIconSrcs[pathExtension] = iconSrc;

        }
    }
}


