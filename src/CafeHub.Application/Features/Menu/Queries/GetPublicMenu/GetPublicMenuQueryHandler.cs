using MediatR;

namespace CafeHub.Application.Features.Menu.Queries.GetPublicMenu;

public sealed class GetPublicMenuQueryHandler(IPublicMenuReader menuReader)
    : IRequestHandler<GetPublicMenuQuery, PublicMenuResponse>
{
    public Task<PublicMenuResponse> Handle(
        GetPublicMenuQuery request,
        CancellationToken cancellationToken) =>
        menuReader.GetMenuAsync(cancellationToken);
}
