using CloudinaryDotNet.Actions;
using CloudinaryDotNet;
using backend_asp_template.Helpers.Constants;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Helpers.Utils;

namespace backend_asp_template.Services
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IConfiguration config, IWebHostEnvironment env)
        {
            string cloudName, apiKey, apiSecret;

            if (env.IsProduction())
            {
                cloudName = config[CoreConstant.ENV_CLOUDINARY_CLOUD_NAME]!;
                apiKey = config[CoreConstant.ENV_CLOUDINARY_API_KEY]!;
                apiSecret = config[CoreConstant.ENV_CLOUDINARY_API_SECRET]!;
            }
            else
            {
                DotNetEnv.Env.Load();

                cloudName = Environment.GetEnvironmentVariable(CoreConstant.ENV_CLOUDINARY_CLOUD_NAME)!;
                apiKey = Environment.GetEnvironmentVariable(CoreConstant.ENV_CLOUDINARY_API_KEY)!;
                apiSecret = Environment.GetEnvironmentVariable(CoreConstant.ENV_CLOUDINARY_API_SECRET)!;
            }

            var account = new Account(cloudName, apiKey, apiSecret);
            _cloudinary = new Cloudinary(account);
        }

        public async Task<ServiceReturn<object>> UploadImageAsync(IFormFile file)
        {
            await using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "HMS"
            };
            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            if (uploadResult.StatusCode.ToString() != "OK")
            {
                return new ServiceReturn<object>
                {
                    Success = false,
                    Message = "Upload Failed",
                    Data = null!
                };
            }
            return new ServiceReturn<object>
            {
                Success = true,
                Message = "Successfully upload image",
                Data = new { Url = uploadResult?.SecureUrl }
            };
        }

        public async Task<ServiceReturn<object>> UploadFileAsync(IFormFile file)
        {
            await using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "HMS"
            };
            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            if (uploadResult.StatusCode.ToString() != "OK")
            {
                return new ServiceReturn<object>
                {
                    Success = false,
                    Message = "Upload Failed!",
                    Data = null!
                };
            }
            return new ServiceReturn<object>
            {
                Success = true,
                Message = "Successfully upload file",
                Data = new { Url = uploadResult?.SecureUrl }
            };
        }

        public async Task<ServiceReturn<object>> ListFilesOfFolderAsync(string folder)
        {
            var result = await _cloudinary.ListResourcesAsync(new ListResourcesByPrefixParams
            {
                Type = "upload",
                Prefix = folder + "/",
                MaxResults = 100
            });

            var files = result.Resources.Select(file => new
            {
                PublicId = file.PublicId,
                Url = file.SecureUrl.ToString()
            }).ToList();

            if (files.Count == 0)
            {
                return new ServiceReturn<object>
                {
                    Success = false,
                    Message = "No files found",
                    Data = null!
                };
            }
            return new ServiceReturn<object>
            {
                Success = true,
                Message = "Successfully found files",
                Data = files
            };
        }

        public async Task<ServiceReturn<object>> DeleteFileAsync(string publicId)
        {
            var deleteParams = new DeletionParams(publicId);
            var deleteResult = await _cloudinary.DestroyAsync(deleteParams);
            if (deleteResult.Result == "ok")
            {
                return new ServiceReturn<object>
                {
                    Success = true,
                    Message = "Delete Successfully",
                    Data = new { Id = publicId }
                };
            }
            return new ServiceReturn<object>
            {
                Success = false,
                Message = "Delete Failed",
                Data = null!
            };
        }
    }
}
