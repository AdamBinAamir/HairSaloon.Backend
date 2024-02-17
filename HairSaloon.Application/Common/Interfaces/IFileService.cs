namespace HairSaloon.Application.Common.Interfaces;
public interface IFileService
{
    Task<string> UploadAsync(string folderName, IFormFile blob);
    Task<BlobDto> Download(string filePath);

}
