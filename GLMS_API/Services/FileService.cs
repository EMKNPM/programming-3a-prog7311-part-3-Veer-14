namespace GLMS_API.Services
{
    public class FileService
    {
        public bool IsPdf(string contentType)
        {
            return contentType == "application/pdf";
        }
    }
}