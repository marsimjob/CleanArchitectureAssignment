using MediatR;
using Domain.Layer.Models;

namespace Application.Layer.Query.Datachip.GetAll
{
    public class DatachipGetAllQueryHandler : IRequestHandler<DatachipGetAllQuery, List<Datachip>>
    {
        public Task<List<Datachip>> Handle(DatachipGetAllQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
