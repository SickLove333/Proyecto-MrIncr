
using SVServices.Recursos.Cloudinary;

using System.Collections.Specialized;

namespace SVServices.Interfaces
{
    public interface ICloudinaryService
    {
        Task<CloudinaryResponse> SubirImagen(string nombreImagen, Stream formatoImagen);
        Task<bool> EliminarImagen(string publicid);
    }
}
