namespace HairSaloon.Application.Users.Commands.CreateUser;

// Handler for handling the CreateUserCommand
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public CreateUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Handle method to process the command
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Map the CreateUserCommand to a User entity
        var user = _mapper.Map<User>(request);

        // Create the user in the repository
        await _unitOfWork.Users.CreateAsync(user);
        await _unitOfWork.CompleteAsync();

        // Retrieve the user data from the repository based on the user's ID
        var userData = await _unitOfWork.Users.GetAll()
            .SingleOrDefaultAsync(userData => userData.Id == user.Id);

        // Map the retrieved user data to a UserDto and return
        return _mapper.Map<UserDto>(userData);
    }
}
