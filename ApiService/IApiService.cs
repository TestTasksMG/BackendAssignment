using System.Threading.Tasks;

namespace Assignment.ApiService;

public interface IApiService<TResource>
{
    Task<GetResponse<TResource>> GetResource(GetRequest request);

    Task<AddOrUpdateResponse> AddOrUpdateResource(AddOrUpdateRequest<TResource> request);
}
