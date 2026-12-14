using MediatR;

namespace BuildingBlocks.Abstractions.CQRS.Commands;


public interface ICommandHandler<in TCommand>
    : IRequestHandler<TCommand,Unit> 
    where TCommand : ICommand
{
    
}


public interface ICommandHandler<in TCommand, TResponse>
    : IRequestHandler<TCommand,TResponse> 
    where TCommand : ICommand<TResponse>
{
    
}