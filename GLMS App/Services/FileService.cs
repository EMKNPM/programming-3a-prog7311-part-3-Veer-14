namespace GLMS_App.Services
{
    public class FileService
    {
        public bool IsPdf(string contentType)
        {
            return contentType == "application/pdf";
        }
    }
}