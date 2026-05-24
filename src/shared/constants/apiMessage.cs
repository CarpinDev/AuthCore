using System.Runtime.CompilerServices;

namespace AuthCore.Shared.Constants;

public class ApiMessage
{
    //#ERROR MESSAGES
    public const string _400_NotFoundError = "The requested resource was not found.";
    public const string _500_InternalServerError = "An unexpected error occurred. Please try again later";
    public const string _400_BadRequestError = "The request was invalid. Please check the data and try again.";

    //#ERROR-DTO MESSAGES
    public const string _400_InvalidId = "The provided id is not valid.";
    public const string _400_ResourceNotFound = "The resource with the specified id was not found.";
    public const string _400_EmptyField = "The field '{0}' cannot be empty.";


    //#SUCCESS MESSAGES
    public const string _200_OperationCompletedSuccessfully = "The operation was completed successfully.";
    public const string _201_ResourceCreatedSuccessfully = "The resource was created successfully.";
}