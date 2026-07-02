using Domain.DTO_s.Prescriptions;
using Domain.Ports.Services.EServices;
using MediatR;

namespace Application.UseCases.PrescriptionUseCase.Queries;

public sealed class GETPrescriptionsQuery : IRequest<IEnumerable<PrescriptionDto>>
{
}

public sealed class GETPrescriptionsQueryHandler : IRequestHandler<GETPrescriptionsQuery, IEnumerable<PrescriptionDto>>
{
    private readonly IPrescriptionService _prescriptionService;

    public GETPrescriptionsQueryHandler(IPrescriptionService prescriptionService)
    {
        _prescriptionService = prescriptionService;
    }

    public async Task<IEnumerable<PrescriptionDto>> Handle(GETPrescriptionsQuery query, CancellationToken ct)
    {
        return await _prescriptionService.GetAllAsync(ct);
    }
}
