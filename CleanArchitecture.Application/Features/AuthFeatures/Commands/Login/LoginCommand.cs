using MediatR;

namespace CleanArchitecture.Application.Features.AuthFeatures.Commands.Login
{
    public sealed record LoginCommand(
        string UserNameOrEmail, // username ile de giriş yapabilir email ile de
        string Password
        ) : IRequest<LoginCommandResponse>;

}
