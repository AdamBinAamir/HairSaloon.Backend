namespace HairSaloon.Application.Users.Queries;

// Handler for handling the GetUserByLoginQuery
public class GetUserByLoginQueryHandler : IRequestHandler<GetUserByLoginQuery, UserDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public GetUserByLoginQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    // Handle method to process the query
    public async Task<UserDto> Handle(GetUserByLoginQuery request, CancellationToken cancellationToken)
    {
        // Retrieve the user from the repository based on email and password
        var user = await _unitOfWork.Users.GetAll().AsNoTracking()
            .Where(x => x.EmailAddress == request.EmailAddress && x.Password == request.Password)
            .SingleOrDefaultAsync();

        // If user is found, map to UserDto and return
        if (user is not null)
        {
            var loggedInUser = _mapper.Map<UserDto>(user);
            return loggedInUser;
        }

        // If user is not found, return null and throw UnauthorizedException
        throw new UnAuthorizedException("Invalid Email or Password.");
    }
}
