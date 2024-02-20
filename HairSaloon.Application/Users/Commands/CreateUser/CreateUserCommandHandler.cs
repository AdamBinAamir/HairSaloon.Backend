namespace HairSaloon.Application.Users.Commands.CreateUser;
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = _mapper.Map<User>(request);

        await _unitOfWork.Users.CreateAsync(user);

        var setting = new Setting
        {
            UserId = user.Id,
            Language = "en",
        };

        await _unitOfWork.Settings.CreateAsync(setting);
        await _unitOfWork.CompleteAsync();

        var userData = await _unitOfWork.Users.GetAll()
            .SingleOrDefaultAsync(userData => userData.Id == user.Id);

        return _mapper.Map<UserDto>(userData);
    }
}
