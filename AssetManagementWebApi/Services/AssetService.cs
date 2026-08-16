using AssetManagementSystem.Enums;
using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Models;

namespace AssetManagementWebApi.Services
{
    public class AssetService : IAssetService
    {
        private readonly UnitOfWork _unitOfWork;
        public AssetService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // 1. Get all assets
        public async Task<IEnumerable<AssetResponseDto>> GetAllAssetsAsync()
        {
            var assets = await _unitOfWork.Assets.GetAllAsync();

            return assets.Select(MapToDto);
        }


        // 2. Get all available assets
        public async Task<IEnumerable<AssetResponseDto>> GetAvailableAssetsAsync()
        {
            var assets = await _unitOfWork.Assets.GetAvailableAsync();
            return assets.Select(MapToDto);
        }


        // 3. Get asset by ID
        public async Task<AssetResponseDto?> GetAssetByIdAsync(int id)
        {
            var asset = await _unitOfWork.Assets.GetByIdAsync(id);
            if (asset == null)
                return null;
            return MapToDto(asset);
        }


        // 4. Search asset
        public async Task<IEnumerable<AssetResponseDto>> SearchAssetAsync(string search)
        {
            var assets = await _unitOfWork.Assets.SearchAsync(search);
            return assets.Select(MapToDto);
        }


        // 5. Create asset
        public async Task<Asset> CreateAssetAsync(CreateAssetDto dto)
        {
            Asset asset;
            if (dto.AssetType == AssetType.Book)
            {
                asset = new Book
                {
                    SerialNumber = dto.SerialNumber,
                    Name = dto.Name,
                    AssetType = dto.AssetType,
                    Status = AssetStatus.Available,
                    Author = dto.Author!,
                    DateOfPublish = dto.DateOfPublish!.Value
                };
            }
            else if (dto.AssetType == AssetType.Hardware)
            {
                asset = new Hardware
                {
                    SerialNumber = dto.SerialNumber,
                    Name = dto.Name,
                    AssetType = dto.AssetType,
                    Status = AssetStatus.Available,
                    Manufacturer = dto.Manufacturer!,
                    Model = dto.Model!,
                    PurchaseDate = dto.PurchaseDate!.Value
                };
            }
            else if (dto.AssetType == AssetType.SoftwareLicense)
            {
                asset = new SoftwareLicense
                {
                    SerialNumber = dto.SerialNumber,
                    Name = dto.Name,
                    AssetType = dto.AssetType,
                    Status = AssetStatus.Available,
                    LicenseKey = dto.LicenseKey!,
                    ExpiryDate = dto.ExpiryDate!.Value
                };
            }
            else
            {
                throw new ArgumentException("Invalid asset type.");
            }

            await _unitOfWork.Assets.AddAsync(asset);
            await _unitOfWork.SaveChangesAsync();
            return asset;
        }


        // 6. Update asset
        public async Task<bool> UpdateAssetAsync(int id, UpdateAssetDto dto)
        {
            var asset = await _unitOfWork.Assets.GetByIdAsync(id);
            if (asset == null)
                return false;

            asset.Name = dto.Name;
            asset.SerialNumber = dto.SerialNumber;
            asset.AssetType = dto.AssetType;

            if (asset is Book book)
            {
                book.Author = dto.Author!;
                book.DateOfPublish = dto.DateOfPublish!.Value;
            }
            else if (asset is Hardware hardware)
            {
                hardware.Manufacturer = dto.Manufacturer!;
                hardware.Model = dto.Model!;
                hardware.PurchaseDate = dto.PurchaseDate!.Value;
            }
            else if (asset is SoftwareLicense software)
            {
                software.LicenseKey = dto.LicenseKey!;
                software.ExpiryDate = dto.ExpiryDate!.Value;
            }

            _unitOfWork.Assets.Update(asset);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }


        // 7. Delete asset
        public async Task<string> DeleteAssetAsync(int id)
        {
            var asset = await _unitOfWork.Assets.GetByIdAsync(id);

            if (asset == null)
                return "NotFound";

            if (asset.AssignedToId != null)
                return "Assigned";

            _unitOfWork.Assets.Delete(asset);
            await _unitOfWork.SaveChangesAsync();
            return "Deleted";
        }


        // Mapping method
        private AssetResponseDto MapToDto(Asset asset)
        {
            return new AssetResponseDto
            {
                Id = asset.Id,
                SerialNumber = asset.SerialNumber,
                Name = asset.Name,
                AssetType = asset.AssetType,
                Status = asset.Status,

                AssignedTo = asset.AssignedTo == null
                    ? null
                    : new UserResponseDto
                    {
                        Id = asset.AssignedTo.Id,
                        Name = asset.AssignedTo.Name,
                        Email = asset.AssignedTo.Email
                    }
            };
        }
    }
}