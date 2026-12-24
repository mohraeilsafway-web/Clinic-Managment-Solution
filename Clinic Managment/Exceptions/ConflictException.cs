namespace Clinic_Managment.Exceptions
{
    public class ConflictException : AppException
    {
        public ConflictException(string message) : base(StatusCodes.Status409Conflict, message)
        {

        }
    }
}
