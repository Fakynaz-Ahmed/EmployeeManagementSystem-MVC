using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {

        #region Upload File
        List<string> AllowedExtensions = new List<string>() { ".PNG", "..JPG", ".JPEG" };
        const int MaxSize = 2_097_152;
        //return fileName to save it in database 
        public string? Upload(IFormFile file, string FolderName)
        {
            //check Extension
            var extension=Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(extension)) return null;

            //check Size 
            if(file.Length> MaxSize || file.Length==0) return null;

            //GetLocatedFolderPath

            var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), FolderName);

            //make Attachment Name Unique -- GUID 
            string fileName= $"{Guid.NewGuid()}_{file.FileName}";

            //Get File Path 
            string FilePath= Path.Combine(FolderPath, fileName);

            //create File Stream To Copy File [unmanaged]

            using FileStream fs = new FileStream(FilePath, FileMode.Create);

            //use Stream To Copy File
            file.CopyTo(fs);

            //return FileName To Store it in Database
            return fileName;

        } 

        #endregion

        public bool Delete(string filePath)
        {
            if (!File.Exists(filePath)) return false;
            else{
                File.Delete(filePath);
            }
            return true;          
        }

    }
}
